using RecallFrame.Core.DTOs;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;
using RecallFrame.DataAccess.Repositories;
using RecallFrame.Services.Search;
using RecallFrame.WinForms.Controls;

namespace RecallFrame.WinForms.Forms;

public partial class SmartSearchForm : Form
{
    private readonly ISearchService _searchService;
    // Keep a generous local history without letting the file grow forever.
    private const int MaxRecentQueries = 100;
    private const int VisibleRecentRows = 5;
    // Keep only search terms on this computer; never store screenshot content.
    private static readonly string RecentHistoryPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RecallFrame", "recent_searches.json");
    private static readonly List<string> RecentQueries = LoadRecentQueries();
    private readonly List<Panel> _extraRecentRows = new();
    private bool _arrangingHistoryRows;
    private bool _historyLayoutQueued;
    private readonly Label _emptyHistoryHint = new()
    {
        Text = "No recent searches yet. Your searches will appear here.",
        AutoEllipsis = true,
        TextAlign = ContentAlignment.MiddleLeft,
        ForeColor = Color.FromArgb(100, 116, 139),
        Font = new Font("Segoe UI", 9F)
    };

    private static List<string> LoadRecentQueries()
    {
        try
        {
            if (!File.Exists(RecentHistoryPath)) return new List<string>();
            return (System.Text.Json.JsonSerializer.Deserialize<List<string>>(
                File.ReadAllText(RecentHistoryPath)) ?? new List<string>())
                .Where(q => !string.IsNullOrWhiteSpace(q))
                .Select(q => q.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(MaxRecentQueries)
                .ToList();
        }
        catch (Exception)
        {
            // A missing or invalid cache must never stop searching.
            return new List<string>();
        }
    }

    private static void SaveRecentQueries()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(RecentHistoryPath)!);
            File.WriteAllText(RecentHistoryPath,
                System.Text.Json.JsonSerializer.Serialize(RecentQueries));
        }
        catch (IOException) { /* Search must remain usable if storage is full. */ }
        catch (UnauthorizedAccessException) { /* A locked profile must not crash the UI. */ }
    }

    public static void RecordRecentQuery(string query)
    {
        query = (query ?? "").Trim();
        if (query.Length == 0) return;
        if (query.Length > 200) query = query.Substring(0, 200);
        RecentQueries.RemoveAll(q => string.Equals(q, query, StringComparison.OrdinalIgnoreCase));
        RecentQueries.Insert(0, query);
        if (RecentQueries.Count > MaxRecentQueries)
            RecentQueries.RemoveRange(MaxRecentQueries, RecentQueries.Count - MaxRecentQueries);
        SaveRecentQueries();
    }
    private bool _searchCardStylesQueued;
    public Action<SearchCriteria>? OpenResultsAction { get; set; }

    public SmartSearchForm(ISearchService? searchService = null)
    {
        InitializeComponent();
        _searchService = searchService ?? new SearchService(new SearchRepository());

        // Style all search fields and react to checkboxes directly.
        foreach (var checkbox in new[] { chkTitle, chkOcrText, chkAiDesc, chkTags })
            checkbox.CheckedChanged += (_, _) => UpdateCardStyles();
        UpdateCardStyles();
        // MainForm applies light/dark colors after this form is constructed.
        // Reconcile selection backgrounds after the host has finished theming.
        mainPanel.BackColorChanged += (_, _) => QueueCardStyleRefresh();
        foreach (var card in new[] { cardTitle, cardOcr, cardAi, cardTags })
            card.BackColorChanged += (_, _) => QueueCardStyleRefresh();
        Shown += (_, _) => QueueCardStyleRefresh();
        Activated += (_, _) => QueueCardStyleRefresh();
        sidebarPanel.Visible = false; // MainForm already owns the navigation bar.
        mainPanel.Dock = DockStyle.Fill;
        // A fixed-height viewport for history: scroll its contents instead of
        // making the whole page grow each time the history gains another term.
        recentListPanel.AutoScroll = true;
        recentListPanel.AutoScrollMargin = Size.Empty;
        foreach (var row in new[] { rowRecent1, rowRecent2, rowRecent3 })
        {
            // The designer docks these rows. Explicit positions are required
            // when using an AutoScroll viewport with more than three rows.
            row.Dock = DockStyle.None;
            row.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        }
        // The original emoji clock may be clipped by Windows font fallback.
        // Draw a small clock ourselves so every row stays identical at any DPI.
        foreach (var clock in new[] { lblClock1, lblClock2, lblClock3 })
            ConfigureRecentClock(clock);
        foreach (var title in new[] { lblRecentText1, lblRecentText2, lblRecentText3 })
        {
            title.AutoSize = false;
            title.AutoEllipsis = true;
            title.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            title.TextAlign = ContentAlignment.MiddleLeft;
        }
        recentListPanel.Controls.Add(_emptyHistoryHint);
        recentListPanel.ClientSizeChanged += (_, _) => QueueHistoryLayout();
        RefreshRecentSearches();
        mainPanel.Resize += (_, _) => ArrangeSearchSections();
        // Re-render history on return from Search Results or another page.
        Activated += (_, _) => RefreshRecentSearches();
        Shown += (_, _) =>
        {
            ArrangeSearchSections();
            SizeHistoryRowsToViewport();
        };
        lblRecentText1.Click += rowRecent1_Click;
        lblRecentText2.Click += rowRecent2_Click;
        lblRecentText3.Click += rowRecent3_Click;
        lblClock1.Click += rowRecent1_Click;
        lblClock2.Click += rowRecent2_Click;
        lblClock3.Click += rowRecent3_Click;
    }

    private static void ConfigureRecentClock(Label clock)
    {
        clock.AutoSize = false;
        clock.Text = string.Empty; // no emoji rendering or font-dependent clipping
        clock.Cursor = Cursors.Hand;
        clock.Paint += DrawRecentClock;
        clock.Invalidate();
    }

    private static void DrawRecentClock(object? sender, PaintEventArgs e)
    {
        if (sender is not Label clock) return;

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        float diameter = Math.Max(4f, Math.Min(clock.ClientSize.Width, clock.ClientSize.Height) * 0.68f);
        float left = (clock.ClientSize.Width - diameter) / 2f;
        float top = (clock.ClientSize.Height - diameter) / 2f;
        float centerX = left + diameter / 2f;
        float centerY = top + diameter / 2f;

        using var pen = new Pen(clock.ForeColor, Math.Max(1f, clock.DeviceDpi / 96f))
        {
            StartCap = System.Drawing.Drawing2D.LineCap.Round,
            EndCap = System.Drawing.Drawing2D.LineCap.Round
        };
        e.Graphics.DrawEllipse(pen, left, top, diameter, diameter);
        e.Graphics.DrawLine(pen, centerX, centerY, centerX, centerY - diameter * 0.25f);
        e.Graphics.DrawLine(pen, centerX, centerY, centerX + diameter * 0.20f, centerY);
    }

    public void SetInitialQuery(string query)
    {
        txtSearch.Text = query;
        txtSearch.SelectionStart = txtSearch.TextLength;
    }

    private void logoPanel_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var pen = new Pen(Color.White, 2.2f);
        // Top-left corner
        e.Graphics.DrawLine(pen, 7, 13, 7, 7);
        e.Graphics.DrawLine(pen, 7, 7, 13, 7);
        // Top-right corner
        e.Graphics.DrawLine(pen, 25, 13, 25, 7);
        e.Graphics.DrawLine(pen, 25, 7, 19, 7);
        // Bottom-left corner
        e.Graphics.DrawLine(pen, 7, 19, 7, 25);
        e.Graphics.DrawLine(pen, 7, 25, 13, 25);
        // Bottom-right corner
        e.Graphics.DrawLine(pen, 25, 19, 25, 25);
        e.Graphics.DrawLine(pen, 25, 25, 19, 25);
        // Center dot
        using var brush = new SolidBrush(Color.White);
        e.Graphics.FillEllipse(brush, 14, 14, 4, 4);
    }

    private void btnNavHome_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void cardTitle_Click(object? sender, EventArgs e)
    {
        chkTitle.Checked = !chkTitle.Checked;
    }

    private void cardOcr_Click(object? sender, EventArgs e)
    {
        chkOcrText.Checked = !chkOcrText.Checked;
        UpdateCardStyles();
    }

    private void cardAi_Click(object? sender, EventArgs e)
    {
        chkAiDesc.Checked = !chkAiDesc.Checked;
        UpdateCardStyles();
    }

    private void cardTags_Click(object? sender, EventArgs e)
    {
        chkTags.Checked = !chkTags.Checked;
        UpdateCardStyles();
    }

    private void QueueCardStyleRefresh()
    {
        if (_searchCardStylesQueued || IsDisposed || !IsHandleCreated) return;
        _searchCardStylesQueued = true;
        BeginInvoke((Action)(() =>
        {
            _searchCardStylesQueued = false;
            if (!IsDisposed) UpdateCardStyles();
        }));
    }

    private void UpdateCardStyles()
    {
        // The original student code recolored unselected cards white on every click.
        // Respect the parent theme when the user changes the search fields.
        bool dark = mainPanel.BackColor.R < 80 && mainPanel.BackColor.G < 90;
        Color selected = dark ? RecallPalette.NightSelection : RecallPalette.Selection;
        Color normal = dark ? RecallPalette.NightSurface : RecallPalette.Surface;
        Color accent = dark ? RecallPalette.NightAccentText : RecallPalette.AccentText;
        Color muted = dark ? RecallPalette.NightMuted : RecallPalette.Muted;

        cardTitle.BackColor = chkTitle.Checked ? selected : normal;
        lblTitleIcon.ForeColor = chkTitle.Checked ? accent : muted;
        cardOcr.BackColor = chkOcrText.Checked ? selected : normal;
        cardAi.BackColor = chkAiDesc.Checked ? selected : normal;
        cardTags.BackColor = chkTags.Checked ? selected : normal;
        lblOcrIcon.ForeColor = chkOcrText.Checked ? accent : muted;
        lblAiIcon.ForeColor = chkAiDesc.Checked ? accent : muted;
        lblTagsIcon.ForeColor = chkTags.Checked ? accent : muted;

        // Keep native checkbox surfaces consistent across all four cards.
        foreach (var (check, card) in new[] {
            (chkTitle, cardTitle), (chkOcrText, cardOcr),
            (chkAiDesc, cardAi), (chkTags, cardTags) })
        {
            check.UseVisualStyleBackColor = !dark;
            if (dark) check.BackColor = card.BackColor;
        }
    }

    private void btnSearch_Click(object? sender, EventArgs e)
    {
        PerformSearch();
    }

    private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            PerformSearch();
        }
    }

    private void lnkClearHistory_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        RecentQueries.Clear();
        SaveRecentQueries();
        RefreshRecentSearches();
    }

    private void rowRecent1_Click(object? sender, EventArgs e)
    {
        if (RecentQueries.Count > 0) { txtSearch.Text = RecentQueries[0]; PerformSearch(); }
    }

    private void rowRecent2_Click(object? sender, EventArgs e)
    {
        if (RecentQueries.Count > 1) { txtSearch.Text = RecentQueries[1]; PerformSearch(); }
    }

    private void rowRecent3_Click(object? sender, EventArgs e)
    {
        if (RecentQueries.Count > 2) { txtSearch.Text = RecentQueries[2]; PerformSearch(); }
    }

    private void RefreshRecentSearches()
    {
        var rows = new[] { rowRecent1, rowRecent2, rowRecent3 };
        var titles = new[] { lblRecentText1, lblRecentText2, lblRecentText3 };
        var counts = new[] { lblRecentCount1, lblRecentCount2, lblRecentCount3 };
        // Start from the top on each refresh. Otherwise adding a new search
        // while scrolled can place rows outside the visible viewport.
        recentListPanel.AutoScrollPosition = Point.Empty;
        for (int i = 0; i < rows.Length; i++)
        {
            rows[i].Visible = i < RecentQueries.Count;
            titles[i].Text = i < RecentQueries.Count ? RecentQueries[i] : "";
            counts[i].Text = ""; // never present fabricated result counts
        }

        // The Designer supplies three rows. Create additional rows when the
        // history has four or more entries, without changing Designer.cs.
        foreach (var row in _extraRecentRows)
        {
            recentListPanel.Controls.Remove(row);
            row.Dispose();
        }
        _extraRecentRows.Clear();
        for (int i = rows.Length; i < RecentQueries.Count; i++)
        {
            string query = RecentQueries[i];
            var row = new Panel
            {
                Name = $"recentExtraRow{i + 1}",
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                BackColor = recentListPanel.BackColor,
                Cursor = Cursors.Hand,
                TabIndex = i
            };
            var clock = new Label
            {
                AutoSize = false,
                Font = lblClock1.Font,
                ForeColor = lblClock1.ForeColor,
                Text = string.Empty,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            ConfigureRecentClock(clock);
            var title = new Label
            {
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = lblRecentText1.Font,
                ForeColor = lblRecentText1.ForeColor,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Text = query
            };
            void RepeatSearch(object? _, EventArgs __)
            {
                txtSearch.Text = query;
                PerformSearch();
            }
            row.Click += RepeatSearch;
            clock.Click += RepeatSearch;
            title.Click += RepeatSearch;
            row.Controls.Add(clock);
            row.Controls.Add(title);
            recentListPanel.Controls.Add(row);
            _extraRecentRows.Add(row);
        }

        // Always show recent searches, including a helpful empty message.
        recentListPanel.Visible = true;
        recentSearchesHeaderPanel.Visible = true;
        _emptyHistoryHint.Visible = RecentQueries.Count == 0;

        ArrangeSearchSections();
        SizeHistoryRowsToViewport();
    }

    private int Px(int value) => LogicalToDeviceUnits(value);
    private int RecentRowHeight => Math.Max(Px(32), lblRecentText1.Font.Height + Px(12));

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        ArrangeSearchSections();
        SizeHistoryRowsToViewport();
    }

    private void QueueHistoryLayout()
    {
        if (!IsHandleCreated || _historyLayoutQueued || IsDisposed || Disposing)
            return;

        _historyLayoutQueued = true;
        // Scrollbar changes can raise ClientSizeChanged before WinForms
        // has finished applying the new scroll range.
        BeginInvoke((Action)(() =>
        {
            _historyLayoutQueued = false;
            if (!IsDisposed && !Disposing)
                SizeHistoryRowsToViewport();
        }));
    }

    private void SizeHistoryRowsToViewport()
    {
        if (_arrangingHistoryRows || recentListPanel.IsDisposed)
            return;

        _arrangingHistoryRows = true;
        try
        {
            recentListPanel.AutoScrollMinSize = new Size(0, RecentQueries.Count * RecentRowHeight);
            int width = recentListPanel.ClientSize.Width;
            LayoutHistoryRows(width);
            if (recentListPanel.ClientSize.Width != width)
                LayoutHistoryRows(recentListPanel.ClientSize.Width);
        }
        finally
        {
            _arrangingHistoryRows = false;
        }
    }

    private void LayoutHistoryRows(int width)
    {
        width = Math.Max(0, width - Px(4));
        int height = RecentRowHeight;
        int inset = Math.Min(Px(12), width / 6);
        int iconSize = Math.Min(Px(20), width / 4);
        int textLeft = inset + iconSize + Px(8);
        int scrollY = recentListPanel.AutoScrollPosition.Y;

        recentListPanel.SuspendLayout();
        try
        {
            var rows = new[] { rowRecent1, rowRecent2, rowRecent3 }.Concat(_extraRecentRows);
            int index = 0;
            foreach (Panel row in rows.Take(RecentQueries.Count))
            {
                row.SetBounds(0, scrollY + index++ * height, width, height);
                row.Controls[0].SetBounds(inset, (height - iconSize) / 2, iconSize, iconSize);
                row.Controls[1].SetBounds(textLeft, 0, Math.Max(0, width - textLeft - inset), height);
            }

            _emptyHistoryHint.SetBounds(inset, 0, Math.Max(0, width - 2 * inset), Px(48));
        }
        finally
        {
            recentListPanel.ResumeLayout(true);
        }
        // Recompute the scroll range after a resize, even if child layout was deferred.
        recentListPanel.PerformLayout();
    }

    private void ArrangeSearchSections()
    {
        if (mainPanel.IsDisposed) return;

        // Keep Recent searches directly under filters, always visible.
        int afterFilters = searchInCardsLayout.Bottom + 22;
        recentSearchesHeaderPanel.Top = afterFilters;
        recentListPanel.Top = recentSearchesHeaderPanel.Bottom + 6;
        // Fill the available space between Recent searches and the privacy
        // notice. This shows more history rows on tall windows while keeping
        // AutoScroll inside the history panel for longer lists.
        const int sectionGap = 22;
        int privacyAtBottom = mainPanel.ClientSize.Height
            - mainPanel.Padding.Bottom - privacyBanner.Height;
        int historyCount = RecentQueries.Count;
        int visibleRows = Math.Min(VisibleRecentRows, Math.Max(1, historyCount));
        int preferredHistoryHeight = historyCount == 0 ? Px(48) + 2
            : visibleRows * RecentRowHeight + 2;
        int heightToFillGap = privacyAtBottom - sectionGap - recentListPanel.Top;
        int minimumHistoryHeight = historyCount == 0 ? preferredHistoryHeight : RecentRowHeight + 2;
        recentListPanel.Height = Math.Clamp(heightToFillGap, minimumHistoryHeight, preferredHistoryHeight);

        // On a smaller window, keep sections separated instead of overlapping;
        // the page's existing scrolling handles overflow.
        privacyBanner.Top = Math.Max(privacyAtBottom,
            recentListPanel.Bottom + sectionGap);

        // Older designer placeholders are intentionally hidden; results open
        // in the dedicated Search Results page.
        lblResultsHeader.Visible = false;
        resultsPanel.Visible = false;
    }

    private void PerformSearch()
    {
        var query = txtSearch.Text.Trim();
        if (string.IsNullOrWhiteSpace(query))
        {
            MessageBox.Show("Please enter a search term.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // Search exclusively within the fields the user selected.
        var fields = new List<SearchField>();
        if (chkTitle.Checked) fields.Add(SearchField.Title);
        if (chkOcrText.Checked) fields.Add(SearchField.OcrText);
        if (chkAiDesc.Checked) fields.Add(SearchField.Description);
        if (chkTags.Checked) fields.Add(SearchField.Tags);
        if (fields.Count == 0)
        {
            MessageBox.Show("Select at least one search field.", "Notice",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        RecordRecentQuery(query);
        RefreshRecentSearches();

        var criteria = new SearchCriteria { Query = query, Fields = fields };
        if (OpenResultsAction is not null)
            OpenResultsAction(criteria); // opens colleague's separate results page inside MainForm
        else
        {
            using var resultsForm = new SearchResultsForm(query, fields, _searchService);
            resultsForm.ShowDialog(this);
        }
    }

}
