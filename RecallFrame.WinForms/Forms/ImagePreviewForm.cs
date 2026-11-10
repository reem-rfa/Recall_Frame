using RecallFrame.Core.Models;

namespace RecallFrame.WinForms.Forms;

public partial class ImagePreviewForm : Form
{
    private readonly ScreenshotItem? _screenshotItem;
    private readonly string? _imagePath;
    private readonly string _title;
    private Image? _originalImage;
    private float _zoomFactor = 1.0f;

    public ImagePreviewForm(ScreenshotItem screenshot)
        : this(screenshot.FilePath, screenshot.Title, screenshot)
    {
    }

    public ImagePreviewForm(string imagePath, string title, ScreenshotItem? screenshotItem = null)
    {
        InitializeComponent();

        _imagePath = imagePath;
        _title = title;
        _screenshotItem = screenshotItem;

        titleLabel.Text = _title;
        Text = $"Image Preview — {_title}";

        LoadImage();
    }

    private void LoadImage()
    {
        try
        {
            if (!string.IsNullOrEmpty(_imagePath) && File.Exists(_imagePath))
            {
                using var fs = new FileStream(_imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var temp = Image.FromStream(fs);
                _originalImage = new Bitmap(temp);
                FitToWindow();
                lblInfo.Text = $"File: {_imagePath} | Resolution: {_originalImage.Width} × {_originalImage.Height} px";
            }
            else
            {
                var bmp = new Bitmap(900, 550);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.FromArgb(248, 250, 252));
                    using var cardBrush = new SolidBrush(Color.White);
                    using var pen = new Pen(Color.FromArgb(203, 213, 225), 2);
                    g.FillRectangle(cardBrush, 40, 40, 820, 470);
                    g.DrawRectangle(pen, 40, 40, 820, 470);

                    using var topBrush = new SolidBrush(Color.FromArgb(241, 245, 249));
                    g.FillRectangle(topBrush, 40, 40, 820, 45);

                    using var textBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
                    using var font = new Font("Segoe UI", 14f, FontStyle.Bold);
                    g.DrawString(_title, font, textBrush, 60, 50);

                    using var subFont = new Font("Segoe UI", 10.5f);
                    using var subBrush = new SolidBrush(Color.FromArgb(100, 116, 139));
                    var info = _screenshotItem != null
                        ? $"OCR Status: {_screenshotItem.OcrStatus}\nCaptured: {_screenshotItem.CapturedAt:yyyy-MM-dd HH:mm:ss}\n\nOCR Text:\n{_screenshotItem.OcrText}\n\nDescription:\n{_screenshotItem.AiDescription}"
                        : $"Path: {_imagePath}";
                    g.DrawString(info, subFont, subBrush, new RectangleF(60, 110, 780, 380));
                }
                _originalImage = bmp;
                FitToWindow();
                lblInfo.Text = $"Preview mode | {_title}";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading image: {ex.Message}", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void Zoom(float factor)
    {
        if (_originalImage == null) return;
        _zoomFactor *= factor;
        _zoomFactor = Math.Clamp(_zoomFactor, 0.1f, 5.0f);
        ApplyZoom();
    }

    private void ResetZoom()
    {
        _zoomFactor = 1.0f;
        ApplyZoom();
    }

    private void FitToWindow()
    {
        if (_originalImage == null || imageContainer.ClientSize.Width <= 0 || imageContainer.ClientSize.Height <= 0) return;

        var factorX = (float)imageContainer.ClientSize.Width / _originalImage.Width;
        var factorY = (float)imageContainer.ClientSize.Height / _originalImage.Height;
        _zoomFactor = Math.Min(factorX, factorY) * 0.92f;
        ApplyZoom();
    }

    private void ApplyZoom()
    {
        if (_originalImage == null) return;

        var newWidth = (int)(_originalImage.Width * _zoomFactor);
        var newHeight = (int)(_originalImage.Height * _zoomFactor);

        pictureBox.Size = new Size(newWidth, newHeight);

        var posX = Math.Max(0, (imageContainer.ClientSize.Width - newWidth) / 2);
        var posY = Math.Max(0, (imageContainer.ClientSize.Height - newHeight) / 2);
        pictureBox.Location = new Point(posX, posY);

        pictureBox.Image = _originalImage;
        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        btnResetZoom.Text = $"{(int)(_zoomFactor * 100)}%";
    }

    private void btnZoomIn_Click(object? sender, EventArgs e) => Zoom(1.2f);
    private void btnZoomOut_Click(object? sender, EventArgs e) => Zoom(0.8f);
    private void btnResetZoom_Click(object? sender, EventArgs e) => ResetZoom();
    private void btnFit_Click(object? sender, EventArgs e) => FitToWindow();

    private void btnOpenDetails_Click(object? sender, EventArgs e)
    {
        var msg = _screenshotItem != null
            ? $"Screenshot Details:\n\n" +
              $"ID: {_screenshotItem.ScreenshotId}\n" +
              $"Title: {_screenshotItem.Title}\n" +
              $"File Name: {_screenshotItem.FileName}\n" +
              $"File Path: {_screenshotItem.FilePath}\n" +
              $"OCR Status: {_screenshotItem.OcrStatus}\n" +
              $"Captured: {_screenshotItem.CapturedAt:yyyy-MM-dd HH:mm:ss}\n" +
              $"Size: {_screenshotItem.FileSize / 1024} KB\n\n" +
              $"OCR Text Extracted:\n{(_screenshotItem.OcrText ?? "Not processed yet")}\n\n" +
              $"AI Description:\n{(_screenshotItem.AiDescription ?? "None")}"
            : $"Screenshot Details:\nTitle: {_title}\nPath: {_imagePath}";

        MessageBox.Show(msg, "Open screenshot details", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
