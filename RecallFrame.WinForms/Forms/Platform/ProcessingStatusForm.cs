
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;
using RecallFrame.Core.Interfaces;
using RecallFrame.DataAccess.Repositories;

namespace RecallFrame.WinForms.Forms.Platform;

public partial class ProcessingStatusForm : Form
{
    private readonly ProcessingStatusReadRepository? _reader;
    private readonly IProcessingQueueService? _queue;
    private readonly Action<int>? _openScreenshot;
    private readonly CancellationTokenSource _lifetime = new();

    private bool _busy;
    private bool _closing;
    private bool _fitting;

    // Constructor used by WinForms Designer.
    public ProcessingStatusForm()
    {
        InitializeComponent();

        refreshButton.Click += async (_, _) => await RefreshAsync();
        jobsGrid.CellContentClick += JobsGrid_CellContentClick;

        viewportPanel.ClientSizeChanged += (_, _) => FitContentWidth();

        FormClosing += (_, _) =>
        {
            _closing = true;
            _lifetime.Cancel();
        };

        FormClosed += (_, _) => _lifetime.Dispose();

        Load += ProcessingStatusForm_Load;

        FitContentWidth();
    }

    public ProcessingStatusForm(
        ProcessingStatusReadRepository reader,
        IProcessingQueueService queue,
        Action<int> openScreenshot) : this()
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
        _queue = queue ?? throw new ArgumentNullException(nameof(queue));
        _openScreenshot = openScreenshot ??
            throw new ArgumentNullException(nameof(openScreenshot));
    }

    private void ProcessingStatusForm_Load(object? sender, EventArgs e)
    {
        if (DesignMode ||
            LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            return;

        ImproveAppearance();
        AdjustTableHeight(0);

        BeginInvoke(new Action(async () => await RefreshAsync()));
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

            e.Graphics.SmoothingMode =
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

    // Load real processing data from SQL Server.
    private async Task RefreshAsync()
    {
        if (_reader is null ||
            _busy ||
            _closing ||
            IsDisposed)
            return;

        SetBusy(true);

        SetInfo(
            "Loading processing jobs...",
            Color.FromArgb(99, 112, 126));

        try
        {
            ProcessingStatusSnapshot snapshot =
                await _reader.GetSnapshotAsync(
                    cancellationToken: _lifetime.Token);

            if (_closing || IsDisposed)
                return;

            pendingCountLabel.Text =
                snapshot.PendingCount.ToString(
                    "N0", CultureInfo.InvariantCulture);

            completedCountLabel.Text =
                snapshot.CompletedCount.ToString(
                    "N0", CultureInfo.InvariantCulture);

            failedCountLabel.Text =
                snapshot.FailedCount.ToString(
                    "N0", CultureInfo.InvariantCulture);

            RenderRows(snapshot.Items);

            SetInfo(
                $"Showing {snapshot.Items.Count} recent jobs" +
                $"  |  Currently processing: {snapshot.ProcessingCount}" +
                "  |  Refresh to update",
                Color.FromArgb(99, 112, 126));
        }
        catch (OperationCanceledException) when (_closing)
        {
        }
        catch (Exception ex)
        {
            if (_closing || IsDisposed)
                return;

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
        finally
        {
            if (!_closing && !IsDisposed)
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

                item.CreatedAt.ToString(
                    "yyyy-MM-dd HH:mm",
                    CultureInfo.InvariantCulture),

                "Open",

                item.Status.Equals(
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

            bool canRetry = item.Status.Equals(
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
    item.Status.Equals(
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

        if (e.ColumnIndex != retryColumn.Index ||
            !item.Status.Equals(
                "Failed",
                StringComparison.OrdinalIgnoreCase) ||
            _queue is null)
            return;

        DialogResult choice = MessageBox.Show(
            this,
            $"Retry the failed job for {item.FileName}?\n\n" +
            "It will return to Pending. OCR will run only " +
            "when the processing worker is connected.",
            "RecallFrame - Retry Job",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (choice != DialogResult.Yes)
            return;

        SetBusy(true);

        try
        {
            await _queue.RetryAsync(item.JobId);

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

