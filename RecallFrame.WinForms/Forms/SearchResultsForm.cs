using RecallFrame.Core.DTOs;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;
using RecallFrame.DataAccess.Repositories;
using RecallFrame.Services.Search;

namespace RecallFrame.WinForms.Forms;

public partial class SearchResultsForm : Form
{
    private readonly ISearchService _searchService;
    private readonly List<SearchField> _searchFields;
    private readonly int? _sourceId;
    private string _currentQuery;
    public Action<int>? OpenPreviewAction { get; set; }
    public Action? BackAction { get; set; }
    private bool _searching;
    private bool _sizingRows;

    public SearchResultsForm(
        string query = "",
        List<SearchField>? fields = null,
        ISearchService? searchService = null,
        int? sourceId = null)
    {
        InitializeComponent();

        _searchService = searchService ?? new SearchService(new SearchRepository());
        _currentQuery = query.Trim();
        _sourceId = sourceId;
        _searchFields = fields ?? new List<SearchField> { SearchField.Title, SearchField.OcrText, SearchField.Description, SearchField.Tags };
        // Only MainForm renders the global sidebar; preserve the colleague's results layout.
        sidebarPanel.Visible = false;
        mainPanel.Dock = DockStyle.Fill;
        mainPanel.AutoScroll = false;
        mainPanel.Padding = Padding.Empty;
        topBarPanel.Dock = DockStyle.None;
        filterBarPanel.Anchor = searchInputCard.Anchor = resultsListPanel.Anchor =
            txtSearch.Anchor = btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTitle.AutoSize = lblSubTitle.AutoSize = false;
        lblTitle.AutoEllipsis = lblSubTitle.AutoEllipsis = true;
        lblTitle.TextAlign = lblSubTitle.TextAlign = ContentAlignment.MiddleLeft;
        chipOcrFilter.Visible = false; // old design's chip did not implement an actual filter
        chipDateFilter.Visible = false; // avoid presenting a fake date filter
        lblSortRelevance.Visible = false; // SQL returns most recent results, not relevance-sorted

        txtSearch.Text = _currentQuery;
        lblSearchIcon.Paint += DrawSearchIcon;
        mainPanel.ClientSizeChanged += (_, _) => LayoutPage();
        resultsListPanel.ClientSizeChanged += (_, _) => SizeRows();
        Shown += (_, _) => LayoutPage();
        LayoutPage();
        ExecuteSearch();
    }

    private int Px(int value) => LogicalToDeviceUnits(value);

    private void DrawSearchIcon(object? sender, PaintEventArgs e)
    {
        int diameter = Math.Min(Px(12), lblSearchIcon.ClientSize.Width / 2);
        if (diameter <= 0)
            return;

        int left = (lblSearchIcon.ClientSize.Width - diameter - Px(4)) / 2;
        int top = (lblSearchIcon.ClientSize.Height - diameter - Px(4)) / 2;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var pen = new Pen(lblSearchIcon.ForeColor, Px(2));
        e.Graphics.DrawEllipse(pen, left, top, diameter, diameter);
        e.Graphics.DrawLine(pen, left + diameter - Px(1), top + diameter - Px(1),
            left + diameter + Px(4), top + diameter + Px(4));
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        LayoutPage();
    }

    private void LayoutPage()
    {
        int clientWidth = mainPanel.ClientSize.Width;
        if (clientWidth <= 0)
            return;

        int margin = Math.Min(Px(28), clientWidth / 5);
        int width = Math.Min(Px(1120), clientWidth - 2 * margin);
        int left = (clientWidth - width) / 2;
        int titleLeft = Math.Min(Px(52), width / 3);
        int titleHeight = lblTitle.Font.Height + Px(6);
        int subtitleHeight = lblSubTitle.Font.Height + Px(4);
        topBarPanel.SetBounds(left, Px(20), width, titleHeight + subtitleHeight);
        int backSize = Math.Min(Px(36), Math.Min(titleLeft, titleHeight));
        btnBack.SetBounds(0, (titleHeight - backSize) / 2, backSize, backSize);
        lblTitle.SetBounds(titleLeft, 0, width - titleLeft, titleHeight);
        lblSubTitle.SetBounds(titleLeft, titleHeight, width - titleLeft, subtitleHeight);

        int searchHeight = Math.Max(Px(44), txtSearch.PreferredHeight + Px(16));
        filterBarPanel.SetBounds(left, topBarPanel.Bottom + Px(14), width, searchHeight);
        searchInputCard.SetBounds(0, 0, width, searchHeight);
        Rectangle searchArea = searchInputCard.ClientRectangle;
        int buttonInset = Px(3);
        int buttonWidth = Math.Min(searchArea.Width / 2,
            TextRenderer.MeasureText(btnSearch.Text, btnSearch.Font).Width + Px(24));
        btnSearch.SetBounds(Math.Max(0, searchArea.Width - buttonWidth - buttonInset), buttonInset,
            buttonWidth, Math.Max(0, searchArea.Height - 2 * buttonInset));
        int iconWidth = Math.Min(Px(24), btnSearch.Left / 3);
        lblSearchIcon.SetBounds(Px(8), 0, iconWidth, searchArea.Height);
        int inputLeft = lblSearchIcon.Right + Px(6);
        txtSearch.SetBounds(inputLeft, Math.Max(0, (searchArea.Height - txtSearch.PreferredHeight) / 2),
            Math.Max(0, btnSearch.Left - inputLeft - Px(6)), txtSearch.PreferredHeight);

        int resultsTop = filterBarPanel.Bottom + Px(14);
        resultsListPanel.SetBounds(left, resultsTop, width,
            Math.Max(0, mainPanel.ClientSize.Height - resultsTop - Px(20)));
        SizeRows();
    }

    private void SizeRows()
    {
        if (_sizingRows || resultsListPanel.ClientSize.Width <= 0)
            return;

        _sizingRows = true;
        try
        {
            int width = resultsListPanel.ClientSize.Width;
            ApplyRowWidths(width);
            if (resultsListPanel.ClientSize.Width != width)
                ApplyRowWidths(resultsListPanel.ClientSize.Width);
        }
        finally
        {
            _sizingRows = false;
        }
    }

    private void ApplyRowWidths(int width)
    {
        resultsListPanel.SuspendLayout();
        try
        {
            foreach (Control row in resultsListPanel.Controls)
                row.Width = Math.Max(1, width - Px(4));
        }
        finally
        {
            resultsListPanel.ResumeLayout(true);
        }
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

    private void btnBack_Click(object? sender, EventArgs e)
    {
        if (BackAction is not null) BackAction();
        else Close();
    }

    private void btnNavHome_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void btnNavSearch_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            _currentQuery = txtSearch.Text.Trim();
            ExecuteSearch();
        }
    }

    private void btnSearch_Click(object? sender, EventArgs e)
    {
        _currentQuery = txtSearch.Text.Trim();
        ExecuteSearch();
    }

    public async void ExecuteSearch()
    {
        if (_searching) return;
        _searching = true;
        var q = _currentQuery.Trim();
        if (string.IsNullOrWhiteSpace(q))
        {
            lblSubTitle.Text = "Please enter a search query";
            foreach (Control old in resultsListPanel.Controls.Cast<Control>().ToArray())
            {
                foreach (PictureBox pic in old.Controls.OfType<Panel>().SelectMany(p => p.Controls.OfType<PictureBox>()))
                {
                    var image = pic.Image;
                    pic.Image = null;
                    image?.Dispose();
                }
                old.Dispose();
            }
            resultsListPanel.Controls.Clear();
            _searching = false;
            return;
        }

        lblSubTitle.Text = $"Searching for \"{q}\"...";
        foreach (Control old in resultsListPanel.Controls.Cast<Control>().ToArray())
        {
            foreach (PictureBox pic in old.Controls.OfType<Panel>().SelectMany(p => p.Controls.OfType<PictureBox>()))
            {
                var image = pic.Image;
                pic.Image = null;
                image?.Dispose();
            }
            old.Dispose();
        }
        resultsListPanel.Controls.Clear();

        try
        {
            var criteria = new SearchCriteria
            {
                Query = q,
                Fields = _searchFields,
                SourceId = _sourceId
            };

            var results = await _searchService.SearchAsync(criteria);
            if (IsDisposed || Disposing)
                return;

            string matchLabel = results.Count == 1 ? "match" : "matches";
            lblSubTitle.Text = $"{results.Count} {matchLabel} for \"{q}\"";

            if (results.Count == 0)
            {
                var pnlEmpty = new Panel
                {
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = Padding.Empty
                };
                var lblE1 = new Label { Text = "No matches found", Font = new Font("Segoe UI", 12f, FontStyle.Bold) };
                var lblE2 = new Label { Text = "Try adjusting your query or removing search filters.", Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(100, 116, 139) };
                pnlEmpty.Controls.Add(lblE1);
                pnlEmpty.Controls.Add(lblE2);
                pnlEmpty.ClientSizeChanged += (_, _) =>
                {
                    int inset = Px(16);
                    int textWidth = Math.Max(1, pnlEmpty.ClientSize.Width - 2 * inset);
                    int hintHeight = TextRenderer.MeasureText(lblE2.Text, lblE2.Font,
                        new Size(textWidth, int.MaxValue), TextFormatFlags.WordBreak).Height;
                    lblE1.SetBounds(inset, inset, textWidth, lblE1.Font.Height + Px(6));
                    lblE2.SetBounds(inset, lblE1.Bottom + Px(4), textWidth, hintHeight);
                    int borderHeight = pnlEmpty.Height - pnlEmpty.ClientSize.Height;
                    int height = lblE2.Bottom + inset + borderHeight;
                    if (pnlEmpty.Height != height)
                        pnlEmpty.Height = height;
                };
                resultsListPanel.Controls.Add(pnlEmpty);
            }
            else
            {
                foreach (var item in results)
                {
                    var card = CreateResultRowCard(item, q);
                    resultsListPanel.Controls.Add(card);
                }
            }
            SizeRows();
        }
        catch (Exception ex)
        {
            lblSubTitle.Text = $"Error: {ex.Message}";
        }
        finally
        {
            _searching = false;
        }
    }

    private Control CreateResultRowCard(SearchResultDto item, string query)
    {
        var card = new Panel
        {
            BackColor = Color.White,
            Cursor = Cursors.Hand
        };
        card.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var thumbPanel = new Panel
        {
            BackColor = Color.FromArgb(241, 245, 249),
            BorderStyle = BorderStyle.FixedSingle
        };

        var pic = new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(241, 245, 249)
        };

        try
        {
            if (File.Exists(item.FilePath))
            {
                using var fs = new FileStream(item.FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(fs);
                pic.Image = new Bitmap(img);
            }
            else
            {
                pic.Image = null;
            }
        }
        catch
        {
            pic.Image = null;
        }

        thumbPanel.Controls.Add(pic);

        // Middle Content
        var contentPanel = new Panel
        {
            BackColor = Color.Transparent
        };

        // Badge: e.g. OCR match / Tag match
        string badgeText = item.MatchedField switch
        {
            SearchField.Title => "Title match",
            SearchField.Tags => "Tag match",
            SearchField.Description => "AI match",
            _ => "OCR match"
        };
        var badge = new Label
        {
            Text = badgeText,
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(3, 105, 161),
            BackColor = Color.FromArgb(224, 242, 254),
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Yellow highlight is applied only when this result matched Title.
        var lblTitle = new HighlightedSnippetView(
            item.Title ?? string.Empty,
            _searchFields.Contains(SearchField.Title) ? query : string.Empty,
            forceLeftAlignment: true)
        {
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Cursor = Cursors.Hand
        };

        // Keep the full mixed Arabic/English snippet as a single text run;
        // the owner-drawn view highlights matches without splitting words.
        var snippetText = CreateHighlightedSnippet(
            item.Snippet,
            _searchFields.Contains(item.MatchedField) ? query : string.Empty);

        // Metadata line: e.g. "Today, 10:42 AM · Microsoft Edge"
        var diff = DateTime.Now - item.CapturedAt;
        string dateStr = diff.TotalDays >= 0 && diff.TotalDays < 1
            ? $"Today, {item.CapturedAt.ToString("h:mm tt", System.Globalization.CultureInfo.InvariantCulture)}"
            : item.CapturedAt.ToString("MMM dd, h:mm tt", System.Globalization.CultureInfo.InvariantCulture);
        var lblMeta = new Label
        {
            Text = $"{dateStr} · Screenshot",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(100, 116, 139),
            AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleLeft
        };

        contentPanel.Controls.Add(badge);
        contentPanel.Controls.Add(lblTitle);
        contentPanel.Controls.Add(snippetText);
        contentPanel.Controls.Add(lblMeta);

        // Right Chevron
        var lblChevron = new Label
        {
            Text = "›",
            Font = new Font("Segoe UI", 16f),
            ForeColor = Color.FromArgb(148, 163, 184),
            TextAlign = ContentAlignment.MiddleCenter
        };

        void LayoutCard()
        {
            int inset = Math.Min(Px(12), card.ClientSize.Width / 8);
            int thumbWidth = Math.Min(Px(140), card.ClientSize.Width / 4);
            int chevronWidth = Math.Min(Px(22), card.ClientSize.Width / 8);
            int textLeft = inset + thumbWidth + inset;
            int textWidth = Math.Max(1, card.ClientSize.Width - textLeft - chevronWidth - inset);
            int badgeWidth = Math.Min(textWidth, TextRenderer.MeasureText(badge.Text, badge.Font).Width + Px(12));

            badge.SetBounds(0, 0, badgeWidth, badge.Font.Height + Px(6));
            lblTitle.SetBounds(0, badge.Bottom + Px(4), textWidth, lblTitle.Font.Height + Px(4));
            snippetText.SetBounds(0, lblTitle.Bottom + Px(2), textWidth, snippetText.Font.Height + Px(4));
            lblMeta.SetBounds(0, snippetText.Bottom + Px(3), textWidth, lblMeta.Font.Height + Px(4));

            int thumbHeight = Math.Min(Px(94), thumbWidth);
            int bodyHeight = Math.Max(thumbHeight, lblMeta.Bottom);
            thumbPanel.SetBounds(inset, inset + (bodyHeight - thumbHeight) / 2, thumbWidth, thumbHeight);
            contentPanel.SetBounds(textLeft, inset, textWidth, bodyHeight);
            lblChevron.SetBounds(textLeft + textWidth, inset, chevronWidth, bodyHeight);
            card.Margin = new Padding(0, 0, 0, Px(10));
            card.Height = bodyHeight + 2 * inset;
        }

        void OpenItem()
        {
            if (OpenPreviewAction is not null)
            {
                OpenPreviewAction(item.ScreenshotId);
                return;
            }
            // Standalone fallback: load the complete real record for the colleague's details layout.
            _ = OpenStandalonePreviewAsync(item.ScreenshotId); // fire-and-forget; errors handled inside
        }

        card.Click += (s, e) => OpenItem();
        thumbPanel.Click += (s, e) => OpenItem();
        pic.Click += (s, e) => OpenItem();
        contentPanel.Click += (s, e) => OpenItem();
        badge.Click += (s, e) => OpenItem();
        lblTitle.Click += (s, e) => OpenItem();
        lblMeta.Click += (s, e) => OpenItem();
        lblChevron.Click += (s, e) => OpenItem();
        snippetText.Click += (s, e) => OpenItem();

        card.Controls.Add(thumbPanel);
        card.Controls.Add(contentPanel);
        card.Controls.Add(lblChevron);
        card.ClientSizeChanged += (_, _) => LayoutCard();
        card.DpiChangedAfterParent += (_, _) => LayoutCard();
        LayoutCard();

        return card;
    }

    // Render the entire mixed Arabic/English sentence in one text draw call.
    // The previous one-line RichTextBox stopped displaying OCR snippets on some
    // WinForms layouts. This control paints readable text directly and only
    // paints the yellow match background separately (never splits the sentence).
    private static HighlightedSnippetView CreateHighlightedSnippet(string snippet, string query)
    {
        string text = string.IsNullOrWhiteSpace(snippet)
            ? "Matching record in the local screenshot library."
            : System.Text.RegularExpressions.Regex.Replace(snippet, @"\s+", " ").Trim();

        return new HighlightedSnippetView(text, query)
        {
            Cursor = Cursors.Hand
        };
    }

    private sealed class HighlightedSnippetView : Control
    {
        private readonly string _query;
        private readonly bool _rightToLeftText;
        private readonly bool _forceLeftAlignment;

        public HighlightedSnippetView(string text, string query, bool forceLeftAlignment = false)
        {
            Text = text;
            _query = query;
            _forceLeftAlignment = forceLeftAlignment;
            Font = new Font("Segoe UI", 9f);
            ForeColor = Color.FromArgb(51, 65, 85);
            BackColor = Color.White;
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            // Base direction on the first actual letter, rather than any Arabic
            // letter somewhere in an otherwise English OCR sentence.
            _rightToLeftText = text.FirstOrDefault(char.IsLetter) is char first &&
                ((first >= '\u0600' && first <= '\u08FF') ||
                 (first >= '\uFB50' && first <= '\uFDFF') ||
                 (first >= '\uFE70' && first <= '\uFEFF'));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (string.IsNullOrEmpty(Text)) return;

            e.Graphics.Clear(BackColor);
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using var format = new StringFormat(StringFormat.GenericDefault)
            {
                Trimming = StringTrimming.EllipsisCharacter,
                Alignment = _forceLeftAlignment ? StringAlignment.Near :
                    (_rightToLeftText ? StringAlignment.Far : StringAlignment.Near),
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces |
                    (_rightToLeftText && !_forceLeftAlignment ? StringFormatFlags.DirectionRightToLeft : (StringFormatFlags)0)
            };
            var area = new RectangleF(0f, 0f, Math.Max(1, ClientSize.Width - 2),
                                      Math.Max(1, ClientSize.Height));

            // Keep all matched glyphs legible in dark mode: the app theme may
            // set ForeColor to white, which has poor contrast on yellow.
            // First draw the highlight backgrounds, then paint the entire string
            // normally, and finally repaint ONLY the highlighted glyphs dark.
            using var highlightedArea = new Region();
            highlightedArea.MakeEmpty();
            bool hasHighlights = false;

            foreach (string term in _query.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                          .Distinct(StringComparer.CurrentCultureIgnoreCase))
            {
                if (term.Length == 0) continue;
                int start = 0;
                while (start < Text.Length)
                {
                    int at = Text.IndexOf(term, start, StringComparison.CurrentCultureIgnoreCase);
                    if (at < 0) break;
                    using var measureFormat = (StringFormat)format.Clone();
                    measureFormat.SetMeasurableCharacterRanges(new[] { new CharacterRange(at, term.Length) });
                    try
                    {
                        using var region = e.Graphics.MeasureCharacterRanges(Text, Font, area, measureFormat)[0];
                        highlightedArea.Union(region);
                        hasHighlights = true;
                    }
                    catch (ArgumentException)
                    {
                        // Invalid OCR edge cases must never hide the text.
                    }
                    start = at + Math.Max(1, term.Length);
                }
            }

            if (hasHighlights)
            {
                using var yellow = new SolidBrush(Color.FromArgb(254, 240, 138));
                e.Graphics.FillRegion(yellow, highlightedArea);
            }

            using (var normalInk = new SolidBrush(ForeColor))
                e.Graphics.DrawString(Text, Font, normalInk, area, format);

            if (hasHighlights)
            {
                // Repaint using the exact same text run and layout so Arabic
                // shaping stays intact. Clip to matches rather than splitting
                // the sentence into characters or labels.
                var originalState = e.Graphics.Save();
                try
                {
                    e.Graphics.SetClip(highlightedArea,
                        System.Drawing.Drawing2D.CombineMode.Intersect);
                    using var darkInk = new SolidBrush(Color.FromArgb(20, 32, 50));
                    e.Graphics.DrawString(Text, Font, darkInk, area, format);
                }
                finally
                {
                    e.Graphics.Restore(originalState);
                }
            }
        }
    }

    private async Task OpenStandalonePreviewAsync(int screenshotId)
    {
        try
        {
            var item = await new ScreenshotRepository().GetByIdAsync(screenshotId);
            if (item is null) return;
            using var preview = new ImagePreviewForm(item);
            preview.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Preview", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
