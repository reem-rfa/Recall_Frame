using System.Diagnostics;
using RecallFrame.Core.Models;
using RecallFrame.Core.Interfaces;
using RecallFrame.DataAccess.Repositories;

namespace RecallFrame.WinForms.Forms;

public partial class ImagePreviewForm : Form
{
    private ScreenshotItem? _screenshotItem;
    private string? _imagePath;
    private string _title = "";
    private bool _isFavorite;
    private readonly IScreenshotRepository _screenshots = new ScreenshotRepository();
    private readonly ITagRepository _tags = new TagRepository();
    private readonly INavigationService? _navigation;
    private readonly int _screenshotId;
    private bool _busy;
    public Action? BackAction { get; set; }


    public ImagePreviewForm(ScreenshotItem screenshot)
        : this(screenshot.FilePath, screenshot.Title, screenshot)
    {
    }

    // Open the student's "Screenshot Details" design from real search results.
    public ImagePreviewForm(int screenshotId, INavigationService navigation)
    {
        InitializeComponent();
        _screenshotId = screenshotId;
        _navigation = navigation;
        SetupIntegratedPage();
        Shown += async (_, _) => await ReloadAsync();
    }

    public ImagePreviewForm(string imagePath, string title, ScreenshotItem? screenshotItem = null)
    {
        InitializeComponent();

        _imagePath = imagePath;
        _title = string.IsNullOrWhiteSpace(title) ? "Screenshot Details" : title;
        _screenshotItem = screenshotItem;
        _screenshotId = screenshotItem?.ScreenshotId ?? 0;
        SetupIntegratedPage();
        ApplyData();
        Shown += async (_, _) => await ReloadTagsAsync();
    }

    private void SetupIntegratedPage()
    {
        sidebarPanel.Visible = false;
        mainPanel.Dock = DockStyle.Fill;
        // The student template contained hard-coded "university"/"planning" chips.
        tagsContainer.Controls.Clear();
        tagsContainer.Controls.Add(btnAddTag);
        txtTitleEdit.Text = "";
        lblWinTitle.Text = "Loading screenshot...";
        lblOcrBadge.Text = "Loading...";
        txtTitleEdit.Leave += async (_, _) => await SaveTitleAsync();
        txtTitleEdit.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            btnFavorite.Focus();
        };
        // Don't imply edits have been saved before they reach SQL.
    }

    private async Task ReloadAsync()
    {
        if (_screenshotId <= 0) return;
        try
        {
            var record = await _screenshots.GetByIdAsync(_screenshotId);
            if (IsDisposed) return;
            if (record is null)
            {
                MessageBox.Show(this, "Screenshot was not found in the database.",
                    "RecallFrame", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _screenshotItem = record;
            _imagePath = record.FilePath;
            _title = record.Title;
            _isFavorite = record.IsFavorite;
            ApplyData();
            await ReloadTagsAsync();
        }
        catch (Exception ex)
        {
            if (!IsDisposed) MessageBox.Show(this, ex.Message, "Screenshot Details",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task SaveTitleAsync()
    {
        if (_busy || _screenshotId <= 0 || _screenshotItem is null) return;
        string title = txtTitleEdit.Text.Trim();
        if (title.Length == 0) { txtTitleEdit.Text = _title; return; }
        if (title == _title) return;
        try
        {
            await _screenshots.UpdateTitleAsync(_screenshotId, title);
            _title = title;
            _screenshotItem.Title = title;
            lblWinTitle.Text = title;
        }
        catch (Exception ex)
        {
            txtTitleEdit.Text = _title;
            MessageBox.Show(this, ex.Message, "Save title", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task ReloadTagsAsync()
    {
        if (_screenshotId <= 0 || IsDisposed) return;
        try
        {
            var all = await _tags.GetByScreenshotIdAsync(_screenshotId);
            if (IsDisposed) return;
            tagsContainer.Controls.Clear();
            foreach (var tag in all)
            {
                var chip = CreateTagChip(tag.Name);
                chip.Click += async (_, _) =>
                {
                    try
                    {
                        await _tags.RemoveFromScreenshotAsync(_screenshotId, tag.TagId);
                        await ReloadTagsAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, ex.Message, "Remove tag",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };
                tagsContainer.Controls.Add(chip);
            }
            tagsContainer.Controls.Add(btnAddTag);
        }
        catch (Exception ex)
        {
            if (!IsDisposed) MessageBox.Show(this, ex.Message, "Load tags",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

    private void ApplyData()
    {
        txtTitleEdit.Text = _title;
        lblWinTitle.Text = $"Screenshot — {_title}";

        if (_screenshotItem != null)
        {
            lblMetaCapturedVal.Text = _screenshotItem.CapturedAt.ToString("MMM dd, yyyy 'at' h:mm tt", System.Globalization.CultureInfo.InvariantCulture);
            lblMetaOcrBadge(_screenshotItem.OcrStatus.ToString());

            if (_screenshotItem.Width > 0 && _screenshotItem.Height > 0)
            {
                lblMetaDimVal.Text = $"{_screenshotItem.Width} × {_screenshotItem.Height}";
            }

            if (_screenshotItem.FileSize > 0)
            {
                lblMetaSizeVal.Text = $"{_screenshotItem.FileSize / 1024} KB";
            }

            if (!string.IsNullOrEmpty(_screenshotItem.FilePath))
            {
                var dir = Path.GetDirectoryName(_screenshotItem.FilePath) ?? "";
                lnkMetaLocVal.Text = ShortenPath(dir);
            }

            _isFavorite = _screenshotItem.IsFavorite;
            btnFavorite.Text = _isFavorite ? "★ Favorite" : "☆ Favorite";
            btnFavorite.ForeColor = _isFavorite
                ? Color.FromArgb(202, 138, 4) : Color.FromArgb(51, 65, 85);
        }
        else
        {
            lblMetaCapturedVal.Text = "—";
        }

        LoadScreenshotImage();
    }

    private void lblMetaOcrBadge(string status)
    {
        bool dark = mainPanel.BackColor.R < 80 && mainPanel.BackColor.G < 90;
        if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
            status.Equals("Complete", StringComparison.OrdinalIgnoreCase))
        {
            lblOcrBadge.Text = "✓ Completed";
            lblOcrBadge.BackColor = dark ? Color.FromArgb(29, 67, 53) : Color.FromArgb(220, 252, 231);
            lblOcrBadge.ForeColor = dark ? Color.FromArgb(155, 233, 185) : Color.FromArgb(22, 101, 52);
        }
        else if (status.Equals("Failed", StringComparison.OrdinalIgnoreCase))
        {
            lblOcrBadge.Text = "✕ Failed";
            lblOcrBadge.BackColor = dark ? Color.FromArgb(77, 38, 48) : Color.FromArgb(254, 226, 226);
            lblOcrBadge.ForeColor = dark ? Color.FromArgb(255, 180, 185) : Color.FromArgb(185, 28, 28);
        }
        else
        {
            lblOcrBadge.Text = "⏳ " + status;
            lblOcrBadge.BackColor = dark ? Color.FromArgb(71, 59, 35) : Color.FromArgb(254, 243, 199);
            lblOcrBadge.ForeColor = dark ? Color.FromArgb(255, 222, 159) : Color.FromArgb(180, 83, 9);
        }
    }

    private static string ShortenPath(string path)
    {
        if (string.IsNullOrEmpty(path)) return "...\\Pictures\\Screenshots";
        if (path.Length <= 28) return path;
        return "..." + path[^25..];
    }

    private Control CreateTagChip(string name)
    {
        var chip = new Label
        {
            Text = $"{name}  ✕",
            Font = new Font("Segoe UI", 8f),
            ForeColor = Color.FromArgb(3, 105, 161),
            BackColor = Color.FromArgb(224, 242, 254),
            AutoSize = true,
            Padding = new Padding(6, 3, 6, 3),
            Margin = new Padding(3, 3, 4, 3),
            Cursor = Cursors.Hand
        };
        return chip;
    }

    private void LoadScreenshotImage()
    {
        try
        {
            if (!string.IsNullOrEmpty(_imagePath) && File.Exists(_imagePath))
            {
                using var fs = new FileStream(_imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(fs);
                var old = picPreview.Image;
                picPreview.Image = new Bitmap(img);
                old?.Dispose();

                var fi = new FileInfo(_imagePath);
                lblMetaSizeVal.Text = $"{fi.Length / 1024} KB";
                lblMetaDimVal.Text = $"{img.Width} × {img.Height}";
            }
            else
            {
                var old = picPreview.Image;
                picPreview.Image = null;
                old?.Dispose();
                lblMetaSizeVal.Text = "File not found";
                lblMetaDimVal.Text = "—";
            }
        }
        catch (Exception ex)
        {
            var old = picPreview.Image;
            picPreview.Image = null;
            old?.Dispose();
            lblMetaSizeVal.Text = "Cannot open file";
            lblMetaDimVal.Text = "—";
            System.Diagnostics.Debug.WriteLine("[RecallFrame preview] " + ex.Message);
        }
    }

    private void btnBack_Click(object? sender, EventArgs e)
    {
        if (BackAction is not null) BackAction();
        else Close();
    }

    private void btnNavHome_Click(object? sender, EventArgs e)
    {
        if (_navigation is not null) _navigation.OpenHome(); else Close();
    }

    private void btnNavSearch_Click(object? sender, EventArgs e)
    {
        if (_navigation is not null) _navigation.OpenSmartSearch(); else Close();
    }

    private async void btnFavorite_Click(object? sender, EventArgs e)
    {
        if (_busy || _screenshotId <= 0) return;
        _busy = true;
        try
        {
            bool favorite = !_isFavorite;
            await _screenshots.SetFavoriteAsync(_screenshotId, favorite);
            _isFavorite = favorite;
            btnFavorite.Text = favorite ? "★ Favorite" : "☆ Favorite";
            btnFavorite.ForeColor = favorite ? Color.FromArgb(202, 138, 4) : Color.FromArgb(51, 65, 85);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Favorites", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally { _busy = false; }
    }

    private async void btnAddTag_Click(object? sender, EventArgs e)
    {
        if (_busy || _screenshotId <= 0) return;
        string name = Microsoft.VisualBasic.Interaction.InputBox(
            "Enter new tag name:", "Add Tag", "").Trim();
        if (name.Length == 0) return;
        _busy = true;
        try
        {
            int id = await _tags.InsertAsync(name);
            await _tags.AddToScreenshotAsync(_screenshotId, id);
            await ReloadTagsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Add tag", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally { _busy = false; }
    }

    private void lnkMetaLocVal_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        try
        {
            var dir = _screenshotItem != null && !string.IsNullOrEmpty(_screenshotItem.FilePath)
                ? Path.GetDirectoryName(_screenshotItem.FilePath)
                : Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
            {
                Process.Start(new ProcessStartInfo("explorer.exe", dir) { UseShellExecute = true });
            }
            else
            {
                MessageBox.Show($"File directory: {dir}", "Screenshot Location", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void btnOpenOcrText_Click(object? sender, EventArgs e)
    {
        if (_screenshotId <= 0 || _navigation is null) return;
        _navigation.OpenOcrReader(_screenshotId);
    }

    private void btnAiDescription_Click(object? sender, EventArgs e)
    {
        if (_screenshotId <= 0 || _navigation is null) return;
        _navigation.OpenAiDescription(_screenshotId);
    }
}
