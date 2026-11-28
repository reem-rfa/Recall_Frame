using System.Drawing.Drawing2D;
using System.Globalization;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.DTOs;
using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Repositories;
using RecallFrame.WinForms.Navigation;
using RecallFrame.WinForms.Controls;

namespace RecallFrame.WinForms.Forms.Platform;

// Home content only. MainForm owns the sidebar and MDI layout.
public sealed class HomeForm : Form
{
    private readonly IScreenshotRepository repository;
    private readonly LibraryFolderScope folderScope;
    private int? activeSourceId;
    private readonly Func<Task> scanNow;
    private readonly Action openSources;
    private readonly Action openProcessing;
    private readonly Action<int> openDetails;
    private readonly Action<SearchCriteria>? openSearchResults;

    private readonly Panel viewport = new()
    {
        Dock = DockStyle.Fill,
        AutoScroll = true
    };

    private readonly Panel content = new()
    {
        BackColor = Color.Transparent
    };

    private readonly Label heading =
        MakeLabel("Home", 23, true);

    private readonly Label description =
        MakeLabel(
            "Your recent screenshots, searchable in seconds.",
            10);

    private readonly Label banner =
        MakeLabel(
            "Loading your local screenshot library...",
            10);

    private readonly Label recentHeading =
        MakeLabel("Recent screenshots", 14, true);

    private readonly Label recentInfo =
        MakeLabel("Added from your monitored folders", 9);

    // Typing filters the gallery; Enter searches the selected library scope.
    private readonly Panel searchBar = new()
    {
        BackColor = Color.White,
        Cursor = Cursors.IBeam,
        Name = "HomeQuickSearchBar"
    };

    private readonly TextBox filter = new()
    {
        BorderStyle = BorderStyle.None,
        PlaceholderText = "Search your screenshots...",
        Name = "HomeQuickSearchInput"
    };

    private readonly Label searchEnterHint = new()
    {
        AutoSize = false,
        Text = "Enter ↵",
        TextAlign = ContentAlignment.MiddleCenter,
        BackColor = Color.Transparent,
        ForeColor = Color.FromArgb(108, 122, 140),
        Font = new Font("Segoe UI", 9F),
        Cursor = Cursors.IBeam
    };

    private readonly Button syncButton =
        MakeButton("Sync now", false);

    private readonly Button sourcesButton =
        MakeButton("Screenshot sources", true);

    private readonly Button processingButton =
        MakeButton("View processing", false);

    // Date range filter (CapturedAt): icon opens DateFilterDialog.
    private readonly FilterIconButton dateFilterButton = new()
    {
        Name = "HomeDateFilterButton"
    };

    // Null = no limit on that side. Both null = no date filter.
    private DateTime? appliedFrom;
    private DateTime? appliedTo;
    private bool DateFilterActive => appliedFrom.HasValue || appliedTo.HasValue;

    private readonly List<Panel> cards = new();

    private IReadOnlyList<ScreenshotItem> recentItems =
        Array.Empty<ScreenshotItem>();

    private bool busy;
    private bool hasLoadedRecentItems;
    private bool arrangingHome;

    // Refresh the Home gallery from SQL without rescanning or modifying sources.
    // Windows Forms Timer runs on the UI thread; only redraw when rows change.
    private readonly System.Windows.Forms.Timer galleryRefreshTimer = new()
    {
        Interval = 4000
    };

    public HomeForm(
        IScreenshotRepository repository,
        Func<Task> scanNow,
        Action openSources,
        Action openProcessing,
        Action<int> openDetails,
        Action<SearchCriteria>? openSearchResults = null,
        SourceRepository? sourceRepository = null,
        LibraryFolderScope? folderScope = null)
    {
        this.repository = repository;
        this.folderScope = folderScope ?? new LibraryFolderScope(sourceRepository ?? new SourceRepository())
        {
            CurrentFolderOnly = true
        };
        this.scanNow = scanNow;
        this.openSources = openSources;
        this.openProcessing = openProcessing;
        this.openDetails = openDetails;
        this.openSearchResults = openSearchResults;

        Text = "Home";
        BackColor = Color.FromArgb(247, 249, 248);
        AutoScaleMode = AutoScaleMode.Dpi;

        Controls.Add(viewport);
        viewport.Controls.Add(content);

        foreach (Control control in new Control[]
        {
            heading,
            description,
            banner,
            recentHeading,
            recentInfo,
            searchBar,
            syncButton,
            sourcesButton,
            processingButton,
            dateFilterButton
        })
        {
            content.Controls.Add(control);
        }

        heading.ForeColor = Color.FromArgb(26, 44, 39);

        description.ForeColor =
            recentInfo.ForeColor =
                Color.FromArgb(98, 112, 122);

        banner.BackColor = Color.FromArgb(233, 247, 240);
        banner.ForeColor = Color.FromArgb(36, 111, 77);
        banner.AutoEllipsis = true;

        recentHeading.ForeColor =
            Color.FromArgb(29, 43, 58);

        filter.Font = new Font("Segoe UI", 11F);
        searchBar.Controls.Add(filter);
        searchBar.Controls.Add(searchEnterHint);
        searchBar.Click += (_, _) => filter.Focus();
        searchEnterHint.Click += (_, _) => filter.Focus();
        searchBar.Paint += DrawQuickSearchChrome;
        searchBar.BackColorChanged += (_, _) => searchBar.Invalidate();
        filter.ForeColorChanged += (_, _) => searchBar.Invalidate();

        syncButton.Click += async (_, _) =>
            await SyncAsync();

        sourcesButton.Click += (_, _) =>
            openSources();

        processingButton.Click += (_, _) =>
            openProcessing();

        dateFilterButton.Click += (_, _) => OpenDateFilterDialog();

        filter.TextChanged += (_, _) =>
            DrawCards();

        // Enter searches the same folder scope as the gallery.
        filter.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            SearchLibrary();
        };

        viewport.ClientSizeChanged += (_, _) =>
            ArrangeContent();
        banner.TextChanged += (_, _) =>
            ArrangeContent();

        // New images registered by FolderMonitorService become visible automatically.
        // Poll only while Home is the active page (no extra folder scan).
        galleryRefreshTimer.Tick += async (_, _) =>
        {
            if (IsDisposed || Disposing || !Visible)
                return;

            if (MdiParent is not null &&
                MdiParent.ActiveMdiChild is Form activePage &&
                !ReferenceEquals(activePage, this))
                return;

            await RefreshAsync();
        };

        Shown += async (_, _) =>
        {
            galleryRefreshTimer.Start();
            await RefreshAsync();
        };

        // When coming back from Search, Collections or Details, update immediately.
        Activated += async (_, _) => await RefreshAsync();

        Disposed += (_, _) =>
        {
            galleryRefreshTimer.Stop();
            galleryRefreshTimer.Dispose();
        };

        ArrangeContent();
    }

    private void DrawQuickSearchChrome(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        bool dark = searchBar.BackColor.GetBrightness() < .4f;
        Color border = dark ? RecallPalette.NightLine : RecallPalette.Line;
        Color symbol = dark ? RecallPalette.NightAccentText : RecallPalette.AccentText;

        using (Pen frame = new(border, 1f))
            e.Graphics.DrawRectangle(frame, 0, 0,
                Math.Max(0, searchBar.ClientSize.Width - 1),
                Math.Max(0, searchBar.ClientSize.Height - 1));

        // Draw the magnifying glass instead of relying on an installed icon font.
        using Pen glass = new(symbol, Px(2))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };
        int cy = searchBar.ClientSize.Height / 2;
        e.Graphics.DrawEllipse(glass, Px(12), cy - Px(8), Px(12), Px(12));
        e.Graphics.DrawLine(glass, Px(22), cy + Px(2), Px(28), cy + Px(8));
    }

    private void SearchLibrary()
    {
        string query = filter.Text.Trim();
        if (string.IsNullOrWhiteSpace(query))
        {
            filter.Focus();
            return;
        }
        openSearchResults?.Invoke(new SearchCriteria
        {
            Query = query,
            SourceId = folderScope.CurrentFolderOnly ? activeSourceId ?? 0 : null
        });
    }

    private static Label MakeLabel(
        string text,
        float size,
        bool bold = false)
    {
        return new Label
        {
            Text = text,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font(
                "Segoe UI",
                size,
                bold ? FontStyle.Bold : FontStyle.Regular)
        };
    }

    private static Button MakeButton(
        string text,
        bool primary)
    {
        Button button = new()
        {
            Text = text,
            Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,

            BackColor = primary
                ? Color.FromArgb(34, 105, 192)
                : Color.White,

            ForeColor = primary
                ? Color.White
                : Color.FromArgb(35, 82, 142)
        };

        button.FlatAppearance.BorderColor =
            Color.FromArgb(206, 220, 233);

        button.FlatAppearance.BorderSize =
            primary ? 0 : 1;

        return button;
    }

    // Whole days on CapturedAt: From 00:00:00 up to (but excluding) the day after To.
    private bool InDateRange(ScreenshotItem item)
    {
        if (appliedFrom is DateTime from && item.CapturedAt < from)
            return false;
        if (appliedTo is DateTime to && item.CapturedAt >= to.AddDays(1))
            return false;
        return true;
    }

    private void OpenDateFilterDialog()
    {
        using var dialog = new DateFilterDialog(appliedFrom, appliedTo);
        if (dialog.ShowDialog(FindForm()?.MdiParent ?? FindForm()) != DialogResult.OK)
            return; // Cancel keeps the current filter.

        appliedFrom = dialog.DateFrom;
        appliedTo = dialog.DateTo;
        UpdateDateFilterButton();
        DrawCards();
    }

    private void UpdateDateFilterButton()
    {
        const string format = "yyyy-MM-dd";
        string F(DateTime d) => d.ToString(format, CultureInfo.InvariantCulture);
        dateFilterButton.Active = DateFilterActive;
        dateFilterButton.ToolTipText = !DateFilterActive ? "Filter by date"
            : appliedFrom is DateTime f && appliedTo is DateTime t ? $"Captured {F(f)} → {F(t)}"
            : appliedFrom is DateTime onlyFrom ? $"Captured from {F(onlyFrom)}"
            : $"Captured until {F(appliedTo!.Value)}";
    }

    private async Task RefreshAsync()
    {
        if (busy || IsDisposed || Disposing)
            return;

        busy = true;

        try
        {
            LibraryFolderSelection selection = await folderScope.GetSelectionAsync();
            int? nextSourceId = selection.SourceId;
            IReadOnlyList<ScreenshotItem> latest = await repository.GetLibraryImagesAsync(nextSourceId);

            if (IsDisposed || Disposing || selection.CurrentOnly != folderScope.CurrentFolderOnly)
                return;

            bool changed = !hasLoadedRecentItems || activeSourceId != nextSourceId
                || !SameGalleryItems(recentItems, latest);
            activeSourceId = nextSourceId;
            recentItems = latest;
            hasLoadedRecentItems = true;

            recentHeading.Text = "Screenshots";
            banner.Text = nextSourceId == 0
                ? "No active screenshot folder. Choose a source folder to begin."
                : recentItems.Count == 0
                ? $"{selection.Caption}  •  No screenshots indexed yet."
                : $"{selection.Caption}  •  Showing {recentItems.Count} screenshots";

            // Avoid flashing thumbnails or resetting the scroll every four seconds.
            if (changed)
                DrawCards();
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
            {
                banner.Text =
                    "Could not load screenshots: " + ex.Message;

                banner.BackColor =
                    Color.FromArgb(255, 238, 238);

                banner.ForeColor =
                    Color.FromArgb(170, 60, 60);
            }
        }
        finally
        {
            busy = false;
        }
    }

    private static bool SameGalleryItems(
        IReadOnlyList<ScreenshotItem> previous,
        IReadOnlyList<ScreenshotItem> latest)
    {
        if (previous.Count != latest.Count)
            return false;

        for (int i = 0; i < latest.Count; i++)
        {
            ScreenshotItem before = previous[i];
            ScreenshotItem after = latest[i];

            if (before.ScreenshotId != after.ScreenshotId ||
                before.Title != after.Title ||
                before.FileName != after.FileName ||
                before.FilePath != after.FilePath ||
                before.AddedAt != after.AddedAt ||
                before.CapturedAt != after.CapturedAt)
                return false;
        }

        return true;
    }

    // Allow the top menu to reuse the same Home synchronization workflow.
    public Task SyncFromMenuAsync() => SyncAsync();

    private async Task SyncAsync()
    {
        if (busy)
            return;

        busy = true;
        syncButton.Enabled = false;

        try
        {
            // Uses the existing folder monitor and processing queue.
            await scanNow();

            busy = false;
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Screenshot sync",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        finally
        {
            busy = false;

            if (!IsDisposed)
                syncButton.Enabled = true;
        }
    }

    private void DrawCards()
    {
        // Dispose old thumbnail images before rebuilding the grid.
        foreach (Panel card in cards)
        {
            foreach (PictureBox picture
                     in card.Controls.OfType<PictureBox>())
            {
                Image? image = picture.Image;
                picture.Image = null;
                image?.Dispose();
            }

            content.Controls.Remove(card);
            card.Dispose();
        }

        cards.Clear();

        string query = filter.Text.Trim();

        var visible = recentItems
            .Where(InDateRange)
            .Where(item =>
                string.IsNullOrEmpty(query) ||
                item.FileName.Contains(
                    query,
                    StringComparison.OrdinalIgnoreCase) ||
                item.Title.Contains(
                    query,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();

        recentInfo.Text = visible.Count == 0
            ? DateFilterActive
                ? "0 screenshots captured in the selected dates"
                : "No matching screenshots"
            : DateFilterActive
                ? $"{visible.Count} screenshot(s) captured in the selected dates"
                : $"{visible.Count} screenshot(s)";

        foreach (ScreenshotItem item in visible)
        {
            Panel card = new()
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            PictureBox picture = new()
            {
                BackColor = Color.FromArgb(235, 240, 245),
                SizeMode = PictureBoxSizeMode.Zoom,
                Cursor = Cursors.Hand
            };

            if (File.Exists(item.FilePath))
            {
                try
                {
                    picture.Image = MakeThumbnail(
                        item.FilePath);
                }
                catch (Exception)
                {
                    // Show an empty placeholder for invalid
                    // or unavailable image files.
                }
            }

            Label name = MakeLabel(
                string.IsNullOrWhiteSpace(item.Title)
                    ? item.FileName
                    : item.Title,
                10F,
                true);

            name.ForeColor =
                Color.FromArgb(31, 49, 64);

            name.AutoEllipsis = true;

            // Show the same date the filter uses (CapturedAt), not the import time.
            Label date = MakeLabel(
                "Captured " + item.CapturedAt.ToString(
                    "yyyy-MM-dd HH:mm",
                    CultureInfo.InvariantCulture),
                9F);

            date.ForeColor =
                Color.FromArgb(105, 120, 137);

            card.Controls.Add(picture);
            card.Controls.Add(name);
            card.Controls.Add(date);

            // Open the selected screenshot's details.
            Action onClick = () =>
                openDetails(item.ScreenshotId);

            card.Click += (_, _) => onClick();
            picture.Click += (_, _) => onClick();
            name.Click += (_, _) => onClick();
            date.Click += (_, _) => onClick();

            cards.Add(card);
            content.Controls.Add(card);
        }

        ArrangeContent();
    }

    private static Image MakeThumbnail(string path)
    {
        const int width = 360;
        const int height = 175;

        using Image original = Image.FromFile(path);

        Bitmap result = new(width, height);

        using (Graphics g = Graphics.FromImage(result))
        {
            g.Clear(Color.FromArgb(238, 242, 246));

            g.InterpolationMode =
                InterpolationMode.HighQualityBicubic;

            float scale = Math.Min(
                (float)width / original.Width,
                (float)height / original.Height);

            int w = Math.Max(
                1,
                (int)(original.Width * scale));

            int h = Math.Max(
                1,
                (int)(original.Height * scale));

            g.DrawImage(
                original,
                (width - w) / 2,
                (height - h) / 2,
                w,
                h);
        }

        return result;
    }

    private int Px(int value) => LogicalToDeviceUnits(value);

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        ArrangeContent();
    }

    private void ArrangeContent()
    {
        if (IsDisposed || Disposing || arrangingHome || viewport.ClientSize.Width == 0)
            return;

        arrangingHome = true;
        try
        {
            int clientWidth = viewport.ClientSize.Width;
            LayoutContent(clientWidth);
            // Showing or hiding the vertical scrollbar can change the usable width.
            if (viewport.ClientSize.Width != clientWidth)
                LayoutContent(viewport.ClientSize.Width);
        }
        finally
        {
            arrangingHome = false;
        }
    }

    private void LayoutContent(int clientWidth)
    {
        int sideMargin = Math.Min(Px(24), clientWidth / 4);
        int width = Math.Max(1, Math.Min(Px(1120), clientWidth - sideMargin * 2));
        int gap = Px(10);

        content.SuspendLayout();
        viewport.SuspendLayout();
        try
        {
            int headingHeight = Math.Max(Px(46), heading.Font.Height + Px(8));
            heading.SetBounds(0, 0, width, headingHeight);
            int subtitleHeight = Math.Max(Px(22), description.Font.Height + Px(4));
            description.SetBounds(0, heading.Bottom, width, subtitleHeight);

            int actionsTop = description.Bottom + Px(12);
            int actionHeight = Math.Max(Px(38), filter.PreferredHeight + Px(10));
            int syncWidth = TextRenderer.MeasureText(syncButton.Text, syncButton.Font).Width + Px(24);
            int sourcesWidth = TextRenderer.MeasureText(sourcesButton.Text, sourcesButton.Font).Width + Px(24);
            int searchWidth = width - syncWidth - sourcesWidth - gap * 2;

            if (searchWidth >= Px(240))
            {
                searchBar.SetBounds(0, actionsTop, searchWidth, actionHeight);
                syncButton.SetBounds(searchBar.Right + gap, actionsTop, syncWidth, actionHeight);
                sourcesButton.SetBounds(syncButton.Right + gap, actionsTop, sourcesWidth, actionHeight);
            }
            else
            {
                searchBar.SetBounds(0, actionsTop, width, actionHeight);
                syncButton.SetBounds(0, searchBar.Bottom + gap, Math.Min(syncWidth, width), actionHeight);
                bool buttonsFit = syncWidth + gap + sourcesWidth <= width;
                sourcesButton.SetBounds(buttonsFit ? syncButton.Right + gap : 0,
                    buttonsFit ? syncButton.Top : syncButton.Bottom + gap,
                    Math.Min(sourcesWidth, width), actionHeight);
            }

            int hintWidth = Px(64);
            bool showHint = searchBar.Width >= Px(220);
            searchEnterHint.Visible = showHint;
            int textRight = searchBar.Width - Px(8);
            if (showHint)
            {
                textRight -= hintWidth + Px(6);
                searchEnterHint.SetBounds(textRight + Px(6), 0, hintWidth, searchBar.Height);
            }
            int textLeft = Math.Min(Px(38), width / 2);
            filter.SetBounds(textLeft, (searchBar.Height - filter.PreferredHeight) / 2,
                Math.Max(1, textRight - textLeft), filter.PreferredHeight);
            searchBar.Invalidate();

            int bannerTop = sourcesButton.Bottom + Px(12);
            int bannerInset = Px(12);
            int linkWidth = Math.Min(width,
                TextRenderer.MeasureText(processingButton.Text, processingButton.Font).Width + Px(16));
            int linkHeight = Math.Max(Px(30), processingButton.Font.Height + Px(8));
            bool linkFitsInline = width >= linkWidth + Px(260);
            int rightPadding = linkFitsInline ? linkWidth + bannerInset : bannerInset;
            int textWidth = Math.Max(1, width - bannerInset - rightPadding);
            int bannerTextHeight = TextRenderer.MeasureText(banner.Text, banner.Font,
                new Size(textWidth, int.MaxValue), TextFormatFlags.WordBreak).Height;
            int messageHeight = Math.Max(Px(46), Math.Min(bannerTextHeight, banner.Font.Height * 2) + Px(12));
            int linkRowHeight = linkFitsInline ? 0 : linkHeight + Px(6);
            banner.SetBounds(0, bannerTop, width, messageHeight + linkRowHeight);
            banner.Padding = new Padding(bannerInset, 0, rightPadding, linkRowHeight);
            processingButton.SetBounds(Math.Max(0, width - linkWidth - Px(6)),
                linkFitsInline ? bannerTop + (messageHeight - linkHeight) / 2 : bannerTop + messageHeight,
                linkWidth, linkHeight);
            processingButton.BringToFront();

            int recentHeight = Math.Max(Px(30), recentHeading.Font.Height + Px(6));
            int infoHeight = Math.Max(Px(22), recentInfo.Font.Height + Px(4));
            int headerTop = banner.Bottom + Px(16);

            // Filter icon: far right of the "Screenshots" header, centred on title + subtitle.
            int iconSize = Px(32);
            dateFilterButton.SetBounds(width - iconSize,
                headerTop + (recentHeight + infoHeight - iconSize) / 2, iconSize, iconSize);

            int headerTextWidth = Math.Max(1, dateFilterButton.Left - Px(12));
            recentHeading.SetBounds(0, headerTop, headerTextWidth, recentHeight);
            recentInfo.SetBounds(0, recentHeading.Bottom, headerTextWidth, infoHeight);
            int galleryTop = recentInfo.Bottom + Px(12);

            int cardGap = Px(16);
            int columns = Math.Clamp((width + cardGap) / (Px(240) + cardGap), 1, 4);
            int cardWidth = Math.Min(Px(320), (width - (columns - 1) * cardGap) / columns);
            if (cards.Count == 1)
                cardWidth = Math.Min(width, (int)Math.Round(cardWidth * 1.4));

            int imageHeight = (int)Math.Round(cardWidth * 0.51);
            int cardBottom = galleryTop;

            for (int i = 0; i < cards.Count; i++)
            {
                Panel card = cards[i];
                PictureBox picture = (PictureBox)card.Controls[0];
                Label title = (Label)card.Controls[1];
                Label date = (Label)card.Controls[2];
                int titleHeight = title.Font.Height + Px(5);
                int dateHeight = date.Font.Height + Px(4);
                int cardHeight = imageHeight + titleHeight + dateHeight + Px(16);

                card.SetBounds(i % columns * (cardWidth + cardGap),
                    galleryTop + i / columns * (cardHeight + cardGap), cardWidth, cardHeight);
                picture.SetBounds(0, 0, card.ClientSize.Width, imageHeight);
                int labelWidth = Math.Max(1, card.ClientSize.Width - Px(24));
                title.SetBounds(Px(12), picture.Bottom + Px(6), labelWidth, titleHeight);
                date.SetBounds(title.Left, title.Bottom, labelWidth, dateHeight);
                cardBottom = card.Bottom;
            }

            int topMargin = Px(18);
            Point scrollOffset = viewport.AutoScrollPosition;
            content.SetBounds((clientWidth - width) / 2 + scrollOffset.X,
                topMargin + scrollOffset.Y, width, cardBottom);
            viewport.AutoScrollMinSize = new Size(0, topMargin + cardBottom + Px(24));
        }
        finally
        {
            content.ResumeLayout(true);
            viewport.ResumeLayout(true);
        }
    }
}
