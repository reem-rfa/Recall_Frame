using RecallFrame.Core.DTOs;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;
using RecallFrame.DataAccess.Repositories;
using RecallFrame.Services.Search;

namespace RecallFrame.WinForms.Forms;

public partial class SmartSearchForm : Form
{
    private readonly ISearchService _searchService;

    public SmartSearchForm(ISearchService? searchService = null)
    {
        InitializeComponent();
        _searchService = searchService ?? new SearchService(new SearchRepository());
    }

    public void SetInitialQuery(string query)
    {
        txtSearch.Text = query;
        if (!string.IsNullOrWhiteSpace(query))
        {
            PerformSearch();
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

    private async void PerformSearch()
    {
        var query = txtSearch.Text.Trim();
        if (string.IsNullOrWhiteSpace(query))
        {
            MessageBox.Show("Please enter a query to search.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var fields = new List<SearchField>();
        if (chkTitle.Checked) fields.Add(SearchField.Title);
        if (chkOcrText.Checked) fields.Add(SearchField.OcrText);
        if (chkDescription.Checked) fields.Add(SearchField.Description);
        if (chkTags.Checked) fields.Add(SearchField.Tags);

        if (fields.Count == 0)
        {
            MessageBox.Show("Please select at least one field to search in.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnSearch.Enabled = false;
        lblStatus.Text = $"Searching for \"{query}\"...";
        resultsPanel.Controls.Clear();

        try
        {
            var criteria = new SearchCriteria
            {
                Query = query,
                Fields = fields
            };

            var results = await _searchService.SearchAsync(criteria);

            if (results.Count == 0)
            {
                lblStatus.Text = $"No results found for \"{query}\".";
                var pnlNo = new Panel
                {
                    Size = new Size(600, 150),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Padding = new Padding(20)
                };
                var lbl1 = new Label { Text = "No matching screenshots found", Font = new Font("Segoe UI", 12f, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };
                var lbl2 = new Label { Text = "Try a different search query or select more fields in 'Search in'.", Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(100, 116, 139), AutoSize = true, Location = new Point(20, 50) };
                pnlNo.Controls.Add(lbl1);
                pnlNo.Controls.Add(lbl2);
                resultsPanel.Controls.Add(pnlNo);
            }
            else
            {
                lblStatus.Text = $"Found {results.Count} matching result(s) for \"{query}\".";

                foreach (var item in results)
                {
                    var card = CreateResultCard(item, query);
                    resultsPanel.Controls.Add(card);
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Error occurred while searching.";
            MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnSearch.Enabled = true;
        }
    }

    private Control CreateResultCard(SearchResultDto item, string query)
    {
        var card = new Panel
        {
            Size = new Size(930, 105),
            BackColor = Color.White,
            Margin = new Padding(0, 0, 0, 12),
            Padding = new Padding(12),
            Cursor = Cursors.Hand
        };
        card.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var picThumb = new PictureBox
        {
            Size = new Size(110, 80),
            Location = new Point(12, 12),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(248, 250, 252)
        };

        try
        {
            if (File.Exists(item.FilePath))
            {
                using var fs = new FileStream(item.FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                picThumb.Image = Image.FromStream(fs);
            }
            else
            {
                picThumb.Image = CreateMockThumb(item.Title);
            }
        }
        catch
        {
            picThumb.Image = CreateMockThumb(item.Title);
        }

        var detailsPanel = new Panel
        {
            Location = new Point(135, 10),
            Size = new Size(650, 85),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        var titleLabel = new Label
        {
            Text = item.Title,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = true,
            Location = new Point(0, 0)
        };

        var badgeLabel = new Label
        {
            Text = item.MatchedField.ToString(),
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            BackColor = Color.FromArgb(232, 240, 254),
            ForeColor = Color.FromArgb(29, 78, 216),
            Padding = new Padding(4, 2, 4, 2),
            AutoSize = true,
            Location = new Point(titleLabel.PreferredWidth + 10, 2)
        };

        var dateLabel = new Label
        {
            Text = item.CapturedAt.ToString("yyyy-MM-dd HH:mm"),
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(100, 116, 139),
            AutoSize = true,
            Location = new Point(0, 24)
        };

        var rtbSnippet = new RichTextBox
        {
            Location = new Point(0, 44),
            Size = new Size(640, 36),
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            ReadOnly = true,
            Font = new Font("Segoe UI", 9f),
            ForeColor = Color.FromArgb(71, 85, 105),
            ScrollBars = RichTextBoxScrollBars.None,
            Cursor = Cursors.Hand
        };
        rtbSnippet.Text = item.Snippet;
        HighlightWordInRichText(rtbSnippet, query);

        detailsPanel.Controls.Add(titleLabel);
        detailsPanel.Controls.Add(badgeLabel);
        detailsPanel.Controls.Add(dateLabel);
        detailsPanel.Controls.Add(rtbSnippet);

        var btnPreview = new Button
        {
            Text = "Preview",
            Location = new Point(810, 35),
            Size = new Size(100, 34),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(29, 78, 216),
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnPreview.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
        btnPreview.Click += (s, e) => OpenPreview(item);

        card.Click += (s, e) => OpenPreview(item);
        picThumb.Click += (s, e) => OpenPreview(item);
        rtbSnippet.Click += (s, e) => OpenPreview(item);

        card.Controls.Add(picThumb);
        card.Controls.Add(detailsPanel);
        card.Controls.Add(btnPreview);

        return card;
    }

    private void HighlightWordInRichText(RichTextBox rtb, string word)
    {
        if (string.IsNullOrWhiteSpace(word) || string.IsNullOrEmpty(rtb.Text)) return;

        var index = 0;
        while ((index = rtb.Text.IndexOf(word, index, StringComparison.OrdinalIgnoreCase)) != -1)
        {
            rtb.Select(index, word.Length);
            rtb.SelectionBackColor = Color.FromArgb(254, 240, 138);
            rtb.SelectionColor = Color.FromArgb(133, 77, 14);
            rtb.SelectionFont = new Font(rtb.Font, FontStyle.Bold);
            index += word.Length;
        }
        rtb.Select(0, 0);
    }

    private static Image CreateMockThumb(string title)
    {
        var bmp = new Bitmap(110, 80);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(248, 250, 252));
        using var cardPen = new Pen(Color.FromArgb(226, 232, 240));
        g.DrawRectangle(cardPen, 5, 5, 100, 70);

        using var font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
        using var brush = new SolidBrush(Color.FromArgb(100, 116, 139));
        var text = title.Length > 12 ? title[..12] + "..." : title;
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(text, font, brush, new RectangleF(5, 5, 100, 70), sf);
        return bmp;
    }

    private void OpenPreview(SearchResultDto item)
    {
        var preview = new ImagePreviewForm(item.FilePath, item.Title);
        preview.ShowDialog(this);
    }
}
