
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;
using RecallFrame.Core.Interfaces;
using RecallFrame.DataAccess.Repositories;
using RecallFrame.WinForms.Controls;

namespace RecallFrame.WinForms.Forms.Platform;

public partial class ProcessingStatusForm : Form
{
    private readonly ProcessingStatusReadRepository? _reader;
    private readonly IProcessingQueueService? _queue;
    private readonly Action<int>? _openScreenshot;
    private readonly Action? _backToHome;
    private readonly CancellationTokenSource _lifetime = new();
    private readonly SourceRepository _sources = new();
    // Two adjacent, genuinely rounded scope tabs (not native rectangular buttons).
    private readonly Panel _scopeBar = new()
    {
        Name = "processingScopeBar",
        Height = 40,
        BackColor = Color.Transparent
    };
    private readonly ScopePill _allFoldersButton = new("All Folders");
    private readonly ScopePill _currentFolderButton = new("Current Folder");

    private sealed class ScopePill : Control
    {
        private bool _selected;

        public ScopePill(string caption)
        {
            Text = caption;
            Font = new Font("Segoe UI", 9F);
            Cursor = Cursors.Hand;
            TabStop = true;
            // Enable transparent backgrounds before assigning Color.Transparent.
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public bool Selected
        {
            get => _selected;
            set { if (_selected != value) { _selected = value; Invalidate(); } }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var area = new Rectangle(1, 1, Math.Max(1, Width - 3), Math.Max(1, Height - 3));
            int radius = Math.Min(area.Height / 2, area.Width / 2);
            using var shape = new GraphicsPath();
            int d = radius * 2;
            shape.AddArc(area.Left, area.Top, d, d, 180, 90);
            shape.AddArc(area.Right - d, area.Top, d, d, 270, 90);
            shape.AddArc(area.Right - d, area.Bottom - d, d, d, 0, 90);
            shape.AddArc(area.Left, area.Bottom - d, d, d, 90, 90);
            shape.CloseFigure();

            bool dark = FindForm()?.BackColor.GetBrightness() < 0.4f;
            Color fill = Selected ? (dark ? RecallPalette.NightAccent : RecallPalette.Accent)
                : dark ? RecallPalette.NightInput : RecallPalette.Sidebar;
            Color ink = Selected ? Color.White
                : dark ? RecallPalette.NightText : RecallPalette.Body;
            using var brush = new SolidBrush(fill);
            e.Graphics.FillPath(brush, shape);
            TextRenderer.DrawText(e.Graphics, Text, Font, area, ink,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            if (Focused && ShowFocusCues)
            {
                var focus = Rectangle.Inflate(area, -7, -7);
                ControlPaint.DrawFocusRectangle(e.Graphics, focus, ink, fill);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode is Keys.Enter or Keys.Space)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            base.OnKeyDown(e);
        }
    }
    private bool _filterCurrentFolder;
    private readonly RecallFrame.WinForms.Navigation.LibraryFolderScope? _folderScope;
    private int _scopeVersion;

    private readonly System.Windows.Forms.Timer _autoRefreshTimer = new()
    {
        Interval = 2000
    };
    private ProcessingStatusSnapshot? _lastSnapshot;
    private bool _refreshing;
    private bool _uiLoaded;
    private bool _autoRefreshHadError;

    private bool _busy;
    private bool _closing;
    private bool _fitting;

    // Constructor used by WinForms Designer.
    public ProcessingStatusForm()
    {
        InitializeComponent();

        refreshButton.Click += async (_, _) => await RefreshAsync();

        // Refresh the display only; never enqueue OCR work.
        _autoRefreshTimer.Tick += async (_, _) =>
        {
            if (_uiLoaded && Visible && !_closing && !_busy)
                await RefreshAsync(automatic: true);
        };

        // The navigation service keeps MDI pages alive while hidden.
        // Catch up as soon as this page becomes visible again.
        VisibleChanged += async (_, _) =>
        {
            if (_uiLoaded && Visible && !_closing && !_busy)
                await RefreshAsync(automatic: true);
        };
        jobsGrid.CellContentClick += JobsGrid_CellContentClick;

        viewportPanel.ClientSizeChanged += (_, _) => FitContentWidth();

        FormClosing += (_, _) =>
        {
            _closing = true;
            _autoRefreshTimer.Stop();
            _lifetime.Cancel();
        };

        FormClosed += (_, _) =>
        {
            _autoRefreshTimer.Dispose();
            _lifetime.Dispose();
        };

        Load += ProcessingStatusForm_Load;

        FitContentWidth();
    }

    public ProcessingStatusForm(
        ProcessingStatusReadRepository reader,
        IProcessingQueueService queue,
        Action<int> openScreenshot,
        Action? backToHome = null,
        RecallFrame.WinForms.Navigation.LibraryFolderScope? folderScope = null) : this()
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
        _queue = queue ?? throw new ArgumentNullException(nameof(queue));
        _openScreenshot = openScreenshot ??
            throw new ArgumentNullException(nameof(openScreenshot));
        _backToHome = backToHome;
        _folderScope = folderScope;
        _filterCurrentFolder = folderScope?.CurrentFolderOnly ?? false;
    }

    private void ProcessingStatusForm_Load(object? sender, EventArgs e)
    {
        if (DesignMode ||
            LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            return;

        ImproveAppearance();
        AddBackToHomeButton();
        AddFolderScopeFilter();
        AdjustTableHeight(0);

        _uiLoaded = true;
        _autoRefreshTimer.Start();
        BeginInvoke(new Action(async () => await RefreshAsync()));
    }

    // One table below two side-by-side rounded tabs; the data and counters share a scope.
    private void AddFolderScopeFilter()
    {
        // Keep the counters in their original position. Place the tabs directly
        // above the one existing jobs table, without introducing a second table.
        gridFrame.Top = countersLayout.Bottom + 50;
        infoLabel.Top = gridFrame.Bottom + 14;
        footerLabel.Top = infoLabel.Bottom + 8;
        contentPanel.Height = footerLabel.Bottom + 26;

        _scopeBar.Controls.Add(_currentFolderButton);
        _scopeBar.Controls.Add(_allFoldersButton);
        contentPanel.Controls.Add(_scopeBar);
        _scopeBar.BringToFront();

        void FitScopeTabs()
        {
            if (_scopeBar.IsDisposed) return;
            const int spacing = 8;
            _scopeBar.SetBounds(gridFrame.Left, gridFrame.Top - 44,
                gridFrame.Width, 40);
            int leftWidth = Math.Max(1, (_scopeBar.Width - spacing) / 2);
            _allFoldersButton.SetBounds(0, 0, leftWidth, 40);
            _currentFolderButton.SetBounds(leftWidth + spacing, 0,
                Math.Max(1, _scopeBar.Width - leftWidth - spacing), 40);
        }

        FitScopeTabs();
        contentPanel.SizeChanged += (_, _) => FitScopeTabs();
        gridFrame.SizeChanged += (_, _) => FitScopeTabs();
        contentPanel.BackColorChanged += (_, _) => _scopeBar.Invalidate(true);
        BackColorChanged += (_, _) => _scopeBar.Invalidate(true);
        _autoRefreshTimer.Tick += (_, _) => _scopeBar.Invalidate(true);

        async void SelectScope(bool current)
        {
            if (_filterCurrentFolder == current && _uiLoaded) return;
            _filterCurrentFolder = current;
            if (_folderScope is not null)
                _folderScope.CurrentFolderOnly = current;
            _scopeVersion++;
            _lastSnapshot = null;
            UpdateScopeButtons();
            if (_uiLoaded && !_closing && !_refreshing)
                await RefreshAsync();
            // If a read is still in progress, the existing two-second refresh
            // picks up the new scope; stale reads are already version-guarded.
        }

        _allFoldersButton.Click += (_, _) => SelectScope(false);
        _currentFolderButton.Click += (_, _) => SelectScope(true);
        UpdateScopeButtons();
    }

    private void UpdateScopeButtons()
    {
        _allFoldersButton.Selected = !_filterCurrentFolder;
        _currentFolderButton.Selected = _filterCurrentFolder;
        _scopeBar.Invalidate(true);
    }

    // Add a back arrow beside the title without changing the Designer file.
    // The original title's right edge is preserved so it still resizes well.
    private void AddBackToHomeButton()
    {
        if (_backToHome is null)
            return;

        int arrowWidth = LogicalToDeviceUnits(40);
        int gap = LogicalToDeviceUnits(12);
        int shift = arrowWidth + gap;
        int arrowHeight = LogicalToDeviceUnits(40);

        Point titlePosition = titleLabel.Location;
        int titleWidth = titleLabel.Width;

        var backButton = new Button
        {
            Name = "backToHomeButton",
            AccessibleName = "Back to Home",
            Size = new Size(arrowWidth, arrowHeight),
            Location = new Point(
                titlePosition.X,
                titlePosition.Y + (titleLabel.Height - arrowHeight) / 2),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(247, 249, 248),
            ForeColor = Color.FromArgb(45, 103, 176),
            Font = new Font("Segoe UI", 15F),
            Cursor = Cursors.Hand,
            TabIndex = 0,
            UseVisualStyleBackColor = false
        };

        backButton.FlatAppearance.BorderSize = 0;
        backButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 239, 252);
        backButton.Click += (_, _) => _backToHome();

        // Keep the heading and its right anchor from colliding with the arrow.
        titleLabel.SetBounds(
            titlePosition.X + shift,
            titlePosition.Y,
            Math.Max(1, titleWidth - shift),
            titleLabel.Height);

        contentPanel.Controls.Add(backButton);
        backButton.BringToFront();

    }

    // Visual improvements based on the RecallFrame design.
    private void ImproveAppearance()
    {
        // Soft borders around the counter cards.
        foreach (Panel card in new[]
        {
            pendingPanel,
            completedPanel,
            failedPanel
        })
        {
            card.BorderStyle = BorderStyle.None;

            card.Paint += (_, e) =>
            {
                if (card.ClientSize.Width < 2 ||
                    card.ClientSize.Height < 2)
                    return;

                using var pen = new Pen(
                    Color.FromArgb(218, 226, 233));

                e.Graphics.DrawRectangle(
                    pen,
                    0,
                    0,
                    card.ClientSize.Width - 1,
                    card.ClientSize.Height - 1);
            };
        }

        // Rounded outline for the existing table container; the grid and all
        // its handlers remain unchanged. Use a region so actual corners clip.
        gridFrame.BorderStyle = BorderStyle.None;
        gridFrame.Padding = new Padding(2);
        ApplyRoundedTableCorners();
        gridFrame.SizeChanged += (_, _) => ApplyRoundedTableCorners();
        gridFrame.BackColorChanged += (_, _) => gridFrame.Invalidate();
        gridFrame.Paint += (_, e) =>
        {
            if (gridFrame.Width < 24 || gridFrame.Height < 24)
                return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            bool dark = FindForm()?.BackColor.GetBrightness() < 0.4f;
            using var borderPen = new Pen(dark
                ? Color.FromArgb(76, 96, 122)
                : Color.FromArgb(218, 226, 233), 1.5f);
            using GraphicsPath border = CreateRoundedTablePath(
                new Rectangle(1, 1, gridFrame.Width - 3, gridFrame.Height - 3), 12);
            e.Graphics.DrawPath(borderPen, border);
        };

        // Action header for the Open / Retry area.
        openColumn.HeaderText = "Action";

        // Modern and readable table.
        jobsGrid.RowTemplate.Height = 56;
        jobsGrid.ColumnHeadersHeight = 44;

        jobsGrid.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(247, 249, 251);

        jobsGrid.GridColor =
            Color.FromArgb(231, 237, 243);

        jobsGrid.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(242, 247, 253);

        jobsGrid.DefaultCellStyle.SelectionForeColor =
            Color.FromArgb(35, 51, 69);

        screenshotColumn.DefaultCellStyle.Padding =
            new Padding(10, 0, 4, 0);

        statusColumn.DefaultCellStyle.Padding =
            new Padding(8, 0, 0, 0);

        openColumn.DefaultCellStyle.ForeColor =
            Color.FromArgb(40, 98, 169);

        retryColumn.DefaultCellStyle.ForeColor =
            Color.FromArgb(40, 98, 169);

        openColumn.DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter;

        retryColumn.DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter;

        // Colored status labels.
        jobsGrid.CellPainting += JobsGrid_CellPainting;
    }

    private static GraphicsPath CreateRoundedTablePath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        int d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
        if (d < 2)
        {
            path.AddRectangle(rect);
            return path;
        }
        path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private void ApplyRoundedTableCorners()
    {
        if (gridFrame.IsDisposed || gridFrame.Width < 24 || gridFrame.Height < 24)
            return;
        using GraphicsPath shape = CreateRoundedTablePath(
            new Rectangle(0, 0, gridFrame.Width - 1, gridFrame.Height - 1), 12);
        Region? old = gridFrame.Region;
        gridFrame.Region = new Region(shape);
        old?.Dispose();
        gridFrame.Invalidate();
    }

    private void JobsGrid_CellPainting(
        object? sender,
        DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 ||
            e.ColumnIndex != statusColumn.Index)
            return;

        string status = Convert.ToString(
            e.FormattedValue,
            CultureInfo.InvariantCulture) ?? string.Empty;

        if (status.Length == 0)
            return;

        (Color background, Color foreground) = status switch
        {
            "Pending" => (
                Color.FromArgb(255, 246, 226),
                Color.FromArgb(150, 100, 23)
            ),

            "Completed" => (
                Color.FromArgb(231, 247, 239),
                Color.FromArgb(36, 123, 83)
            ),

            "Failed" => (
                Color.FromArgb(255, 237, 237),
                Color.FromArgb(178, 58, 65)
            ),

            _ => (
                Color.FromArgb(233, 243, 254),
                Color.FromArgb(43, 102, 176)
            )
        };

        e.Paint(
            e.CellBounds,
            DataGridViewPaintParts.Background |
            DataGridViewPaintParts.Border);

        int width = Math.Min(
            116,
            Math.Max(40, e.CellBounds.Width - 18));

        const int height = 27;

        var rect = new Rectangle(
            e.CellBounds.Left + 9,
            e.CellBounds.Top +
                (e.CellBounds.Height - height) / 2,
            width,
            height);

        using (var path = new GraphicsPath())
        {
            const int radius = 7;

            path.AddArc(
                rect.Left,
                rect.Top,
                radius * 2,
                radius * 2,
                180, 90);

            path.AddArc(
                rect.Right - radius * 2,
                rect.Top,
                radius * 2,
                radius * 2,
                270, 90);

            path.AddArc(
                rect.Right - radius * 2,
                rect.Bottom - radius * 2,
                radius * 2,
                radius * 2,
                0, 90);


            path.AddArc(
                rect.Left,
                rect.Bottom - radius * 2,
                radius * 2,
                radius * 2,
                90, 90);


            path.CloseFigure();

            using var brush = new SolidBrush(background);

            e.Graphics!.SmoothingMode =
                SmoothingMode.AntiAlias;

            e.Graphics.FillPath(brush, path);
        }

        TextRenderer.DrawText(
            e.Graphics,
            status,
            jobsGrid.Font,
            rect,
            foreground,
            TextFormatFlags.HorizontalCenter |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine |
            TextFormatFlags.NoPrefix);

        e.Handled = true;
    }

    // Keep the table compact when there are few jobs.
    private void AdjustTableHeight(int jobCount)
    {
        int visibleRows = Math.Clamp(jobCount, 2, 6);

        gridFrame.Height =
            jobsGrid.ColumnHeadersHeight +
            visibleRows * jobsGrid.RowTemplate.Height + 3;

        infoLabel.Top = gridFrame.Bottom + 14;
        footerLabel.Top = infoLabel.Bottom + 8;
        contentPanel.Height = footerLabel.Bottom + 26;

        FitContentWidth();
    }

    private void FitContentWidth()
    {
        if (_fitting || _closing || IsDisposed || Disposing)
            return;

        _fitting = true;

        try
        {
            float scale = DeviceDpi / 96f;

            int gutter = (int)Math.Round(44 * scale);
            int minWidth = (int)Math.Round(640 * scale);
            int maxWidth = (int)Math.Round(1100 * scale);

            int usable = Math.Max(
                0,
                viewportPanel.ClientSize.Width - gutter * 2);

            int width = Math.Max(
                minWidth,
                Math.Min(maxWidth, usable));

            if (contentPanel.Width != width)
                contentPanel.Width = width;

            Size scrollArea = new(
                gutter * 2 + width,
                contentPanel.Bottom + gutter);

            if (viewportPanel.AutoScrollMinSize != scrollArea)
                viewportPanel.AutoScrollMinSize = scrollArea;
        }
        finally
        {
            _fitting = false;
        }
    }

    // Poll the existing SQL read repository. This never schedules/restarts OCR.
    // Automatic polling is silent and never interrupts the user with dialogs.
    private async Task RefreshAsync(bool automatic = false)
    {
        if (_reader is null ||
            _refreshing ||
            _busy ||
            _closing ||
            IsDisposed)
            return;

        _refreshing = true;
        int scopeVersion = _scopeVersion;
        bool currentOnly = _filterCurrentFolder;

        if (!automatic)
        {
            SetBusy(true);
            if (_lastSnapshot is null)
            {
                SetInfo(
                    "Loading processing jobs...",
                    Color.FromArgb(99, 112, 126));
            }
        }

        try
        {
            ProcessingStatusSnapshot snapshot;
            if (currentOnly)
            {
                var source = await _sources.GetCurrentAsync();
                if (source is null || string.IsNullOrWhiteSpace(source.FolderPath))
                {
                    // An unlinked source must never fall back to All Folders.
                    snapshot = new ProcessingStatusSnapshot(0, 0, 0, 0,
                        Array.Empty<ProcessingStatusItem>());
                }
                else
                {
                    snapshot = await _reader.GetSnapshotAsync(
                        folderPath: source.FolderPath,
                        includeSubfolders: source.IncludeSubfolders,
                        cancellationToken: _lifetime.Token);
                }
            }
            else
            {
                snapshot = await _reader.GetSnapshotAsync(
                    cancellationToken: _lifetime.Token);
            }

            if (_closing || IsDisposed || scopeVersion != _scopeVersion)
                return;

            // Don't flicker, reset scroll positions or rebuild rows when the
            // SQL state is unchanged. Record equality also detects status edits.
            bool changed = _lastSnapshot is null ||
                _lastSnapshot.PendingCount != snapshot.PendingCount ||
                _lastSnapshot.ProcessingCount != snapshot.ProcessingCount ||
                _lastSnapshot.CompletedCount != snapshot.CompletedCount ||
                _lastSnapshot.FailedCount != snapshot.FailedCount ||
                !_lastSnapshot.Items.SequenceEqual(snapshot.Items);

            if (changed)
            {
                pendingCountLabel.Text =
                    snapshot.PendingCount.ToString(
                        "N0", CultureInfo.InvariantCulture);

                completedCountLabel.Text =
                    snapshot.CompletedCount.ToString(
                        "N0", CultureInfo.InvariantCulture);

                failedCountLabel.Text =
                    snapshot.FailedCount.ToString(
                        "N0", CultureInfo.InvariantCulture);

                int firstVisibleRow = -1;
                if (jobsGrid.Rows.Count > 0)
                    firstVisibleRow = jobsGrid.FirstDisplayedScrollingRowIndex;

                Point previousScrollPosition = viewportPanel.AutoScrollPosition;

                RenderRows(snapshot.Items);

                if (firstVisibleRow >= 0 &&
                    firstVisibleRow < jobsGrid.Rows.Count &&
                    jobsGrid.Rows[firstVisibleRow].Visible)
                {
                    jobsGrid.FirstDisplayedScrollingRowIndex = firstVisibleRow;
                }

                // AutoScrollPosition returns negative coordinates when scrolled.
                viewportPanel.AutoScrollPosition = new Point(
                    -previousScrollPosition.X,
                    -previousScrollPosition.Y);

                _lastSnapshot = snapshot;
            }

            if (changed || _autoRefreshHadError || !automatic)
            {
                SetInfo(
                    $"{(currentOnly ? "Current Folder" : "All Folders")}: " +
                    $"Showing {snapshot.Items.Count} screenshots" +
                    $"  |  Currently processing: {snapshot.ProcessingCount}" +
                    "  |  Auto-refresh every 2 seconds",
                    Color.FromArgb(99, 112, 126));
            }

            _autoRefreshHadError = false;
        }
        catch (OperationCanceledException) when (_closing)
        {
        }
        catch (Exception ex)
        {
            if (_closing || IsDisposed)
                return;

            if (automatic)
            {
                // A temporary SQL outage must not cause repeated popup dialogs.
                if (!_autoRefreshHadError)
                {
                    SetInfo(
                        "Auto-refresh temporarily unavailable; retrying...",
                        Color.FromArgb(166, 60, 60));
                }

                _autoRefreshHadError = true;
            }
            else
            {
                SetInfo(
                    "Could not load processing jobs",
                    Color.FromArgb(166, 60, 60));

                MessageBox.Show(
                    this,
                    "Could not read processing jobs from SQL Server.\n\n"
                        + ex.Message,
                    "RecallFrame - Processing Status",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        finally
        {
            _refreshing = false;

            if (!automatic && !_closing && !IsDisposed)
                SetBusy(false);
        }
    }

    private void RenderRows(
        IReadOnlyList<ProcessingStatusItem> items)
    {
        jobsGrid.Rows.Clear();

        foreach (ProcessingStatusItem item in items)
        {
            int rowIndex = jobsGrid.Rows.Add(
                item.FileName,
                item.Status,

                item.AddedAt.ToString(
                    "yyyy-MM-dd HH:mm",
                    CultureInfo.InvariantCulture),

                "Open",

                item.JobId.HasValue && item.Status.Equals(
                    "Failed",
                    StringComparison.OrdinalIgnoreCase)
                    ? "Retry"
                    : "");

            DataGridViewRow row =
                jobsGrid.Rows[rowIndex];

            row.Tag = item;

            row.Cells[0].ToolTipText = item.FilePath;

            row.Cells[1].ToolTipText =
                item.ErrorMessage ??
                $"Attempt count: {item.AttemptCount}";

            bool canRetry = item.JobId.HasValue && item.Status.Equals(
                "Failed",
                StringComparison.OrdinalIgnoreCase);

            if (canRetry)
            {
                // Failed jobs retain the real Retry button.
                row.Cells[retryColumn.Index].ToolTipText =
                    "Put this failed job back in the Pending queue";
            }
            else
            {
                // Pending / Completed:
                // Replace the empty button cell with a
                // normal non-interactive text cell.

                var emptyRetryCell = new DataGridViewTextBoxCell
                {
                    Value = string.Empty,
                    ToolTipText = string.Empty
                };

                Color background = rowIndex % 2 == 0
                    ? Color.White
                    : Color.FromArgb(251, 252, 253);

                emptyRetryCell.Style.BackColor = background;
                emptyRetryCell.Style.SelectionBackColor = background;
                emptyRetryCell.Style.ForeColor = background;
                emptyRetryCell.Style.SelectionForeColor = background;

                row.Cells[retryColumn.Index] = emptyRetryCell;
            }
        }

        emptyLabel.Visible = items.Count == 0;
        emptyLabel.BringToFront();

        AdjustTableHeight(items.Count);
        retryColumn.Visible = items.Any(item =>
    item.JobId.HasValue && item.Status.Equals(
        "Failed",
        StringComparison.OrdinalIgnoreCase));
        jobsGrid.ClearSelection();
    }

    // Open screenshot details or retry a failed job.
    private async void JobsGrid_CellContentClick(
        object? sender,
        DataGridViewCellEventArgs e)
    {
        if (_busy ||
            e.RowIndex < 0 ||
            e.ColumnIndex < 0 ||
            e.RowIndex >= jobsGrid.Rows.Count)
            return;

        if (jobsGrid.Rows[e.RowIndex].Tag
            is not ProcessingStatusItem item)
            return;

        if (e.ColumnIndex == openColumn.Index)
        {
            _openScreenshot?.Invoke(item.ScreenshotId);
            return;
        }

        if (e.ColumnIndex != retryColumn.Index || item.JobId is not int jobId ||
            !item.Status.Equals(
                "Failed",
                StringComparison.OrdinalIgnoreCase) ||
            _queue is null)
            return;

        DialogResult choice = MessageBox.Show(
            this,
            $"Retry the failed job for {item.FileName}?\n\n" +
            "It will return to Pending and OCR will retry automatically.",
            "RecallFrame - Retry Job",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (choice != DialogResult.Yes)
            return;

        SetBusy(true);

        try
        {
            await _queue.RetryAsync(jobId);

            if (_closing || IsDisposed)
                return;

            SetBusy(false);
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            if (_closing || IsDisposed)
                return;

            SetInfo(
                "Retry failed",
                Color.FromArgb(166, 60, 60));

            MessageBox.Show(
                this,
                "Could not retry this job.\n\n" + ex.Message,
                "RecallFrame - Retry Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (!_closing && !IsDisposed)
                SetBusy(false);
        }
    }

    private void SetBusy(bool value)
    {
        _busy = value;
        refreshButton.Enabled = !value && _reader is not null;
        jobsGrid.Enabled = !value;
    }

    private void SetInfo(string text, Color color)
    {
        infoLabel.Text = text;
        infoLabel.ForeColor = color;
    }
}

