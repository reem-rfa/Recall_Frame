using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Repositories;
using RecallFrame.Services.Search;

namespace RecallFrame.WinForms.Forms;

public partial class HomeForm : Form
{
    private readonly IScreenshotRepository _screenshotRepository;
    private readonly ISearchService _searchService;

    public HomeForm(
        IScreenshotRepository? screenshotRepository = null,
        ISearchService? searchService = null)
    {
        InitializeComponent();

        _screenshotRepository = screenshotRepository ?? new ScreenshotRepository();
        _searchService = searchService ?? new SearchService(new SearchRepository());

        LoadScreenshots();
    }

    private async void LoadScreenshots()
    {
        btnSyncNow.Enabled = false;
        gridPanel.Controls.Clear();

        try
        {
            var screenshots = await _screenshotRepository.GetRecentAsync(12);

            lblBanner.Text = $"Local library ready · Showing {screenshots.Count} recent screenshots";
            lblRecentCount.Text = $"{screenshots.Count} recent screenshot(s)";
            lblStatusReady.Text = $"Ready · {screenshots.Count} screenshots";

            if (screenshots.Count == 0)
            {
                var lblEmpty = new Label
                {
                    Text = "No screenshots found yet.",
                    Font = new Font("Segoe UI", 10f),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    AutoSize = true,
                    Margin = new Padding(10)
                };
                gridPanel.Controls.Add(lblEmpty);
            }
            else
            {
                foreach (var item in screenshots)
                {
                    var card = CreateScreenshotCard(item);
                    gridPanel.Controls.Add(card);
                }
            }
        }
        catch (Exception ex)
        {
            lblBanner.Text = $"Database notice: {ex.Message}";
        }
        finally
        {
            btnSyncNow.Enabled = true;
        }
    }

    private Control CreateScreenshotCard(ScreenshotItem item)
    {
        var card = new Panel
        {
            Dock = DockStyle.Top,
            Height = 220,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 16, 16),
            Cursor = Cursors.Hand
        };
        card.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var pic = new PictureBox
        {
            Location = new Point(1, 1),
            Size = new Size(card.Width - 2, 145),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(248, 250, 252)
        };

        try
        {
            if (File.Exists(item.FilePath))
            {
                using var fs = new FileStream(item.FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                pic.Image = Image.FromStream(fs);
            }
            else
            {
                pic.Image = GenerateAppMockup(item.Title);
            }
        }
        catch
        {
            pic.Image = GenerateAppMockup(item.Title);
        }

        var lblItemTitle = new Label
        {
            Text = item.Title,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(12, 158),
            Size = new Size(card.Width - 24, 20),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true
        };

        var lblItemDate = new Label
        {
            Text = item.CapturedAt.ToString("yyyy-MM-dd HH:mm"),
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(12, 182),
            Size = new Size(card.Width - 24, 18),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        void OpenPreview()
        {
            var preview = new ImagePreviewForm(item);
            preview.ShowDialog(this);
        }

        card.Click += (s, e) => OpenPreview();
        pic.Click += (s, e) => OpenPreview();
        lblItemTitle.Click += (s, e) => OpenPreview();
        lblItemDate.Click += (s, e) => OpenPreview();

        card.Controls.Add(pic);
        card.Controls.Add(lblItemTitle);
        card.Controls.Add(lblItemDate);

        return card;
    }

    private static Image GenerateAppMockup(string title)
    {
        var bmp = new Bitmap(320, 160);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(248, 250, 252));

        using (var barBrush = new SolidBrush(Color.FromArgb(226, 232, 240)))
        {
            g.FillRectangle(barBrush, 10, 10, 300, 18);
        }

        using (var sideBrush = new SolidBrush(Color.FromArgb(241, 245, 249)))
        {
            g.FillRectangle(sideBrush, 10, 28, 55, 120);
        }

        using (var cardBrush = new SolidBrush(Color.White))
        using (var cardPen = new Pen(Color.FromArgb(226, 232, 240), 1))
        {
            g.FillRectangle(cardBrush, 75, 38, 225, 95);
            g.DrawRectangle(cardPen, 75, 38, 225, 95);
        }

        using var font = new Font("Segoe UI", 8f, FontStyle.Bold);
        using var textBrush = new SolidBrush(Color.FromArgb(100, 116, 139));
        var text = title.Length > 22 ? title[..22] + "..." : title;
        g.DrawString(text, font, textBrush, 85, 48);

        return bmp;
    }

    private void btnNavSearch_Click(object? sender, EventArgs e)
    {
        var searchForm = new SmartSearchForm(_searchService);
        searchForm.ShowDialog(this);
    }

    private void btnNavSettings_Click(object? sender, EventArgs e)
    {
        MessageBox.Show("Settings configuration dialog.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnSources_Click(object? sender, EventArgs e)
    {
        MessageBox.Show("Screenshot Sources configuration module.", "Screenshot Sources", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnSyncNow_Click(object? sender, EventArgs e)
    {
        LoadScreenshots();
    }

    private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            var q = txtSearch.Text.Trim();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var searchForm = new SmartSearchForm(_searchService);
                searchForm.SetInitialQuery(q);
                searchForm.ShowDialog(this);
            }
        }
    }
}
