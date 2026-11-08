
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Enums;
using RecallFrame.Services.OCR;

namespace RecallFrame.WinForms.Forms.Content;

public partial class OcrReaderForm : Form
{
    private readonly int _screenshotId;
    private readonly TesseractOcrService _ocrService = new();
    private readonly IScreenshotRepository? _repository;
    private readonly INavigationService? _navigation;

    // For Windows Forms Designer
    public OcrReaderForm()
    {
        InitializeComponent();
        btnRerunOcr.Click += BtnRerunOcr_Click;
        btnCopyText.Click += BtnCopyText_Click;
        btnBack.Enabled = false; // Enabled only when a navigation service is supplied.
        btnBack.Click += BtnBack_Click;
    }
    //هذا زر الحدث 
    private async void BtnRerunOcr_Click(object? sender, EventArgs e)
    {
        if (_repository == null || _screenshotId <= 0)
            return;

        btnRerunOcr.Enabled = false;
        prgLoading.Visible = true;
        lblStatusMessage.Text = "Extracting text...";

        try
        {
            var screenshot = await _repository.GetByIdAsync(_screenshotId);
            if (IsDisposed) return;

            if (screenshot == null)
            {
                lblStatusMessage.Text = "Screenshot not found.";
                return;
            }

            var result = await _ocrService.ExtractTextAsync(
          screenshot.FilePath,
          OcrLanguage.ArabicAndEnglish);
            if (!result.Succeeded)
            {
                await _repository.SetOcrStatusAsync(
                    _screenshotId,
                    OcrStatus.Failed);

                lblOcrStatus.Text = "Failed";
                lblStatusMessage.Text =
                    result.ErrorMessage ?? "OCR failed.";

                return;
            }
            if (string.IsNullOrWhiteSpace(result.Text))
            {
                await _repository.UpdateOcrTextAsync(
                    _screenshotId,
                    string.Empty,
                    OcrStatus.Completed);

                txtExtractedText.Clear();

                lblEmptyState.Text = "No text was detected in this image.";
                lblEmptyState.Visible = true;
                lblEmptyState.BringToFront();

                lblCharCount.Text = "0 characters";
                lblOcrStatus.Text = "No text detected";
                lblLanguage.Text = "-";
                lblConfidence.Text = "-";
                lblStatusMessage.Text = "OCR finished. No text detected.";

                return;
            }
          
                       await _repository.UpdateOcrTextAsync(
                _screenshotId,
                result.Text,
                OcrStatus.Completed);

                       lblOcrStatus.Text = "Completed";
            txtExtractedText.Text = result.Text;
            lblEmptyState.Visible = string.IsNullOrWhiteSpace(result.Text);

            if (lblEmptyState.Visible)
                lblEmptyState.BringToFront();

            lblCharCount.Text = $"{result.Text.Length} characters";
            lblLanguage.Text = DetectTextLanguage(result.Text);
            lblConfidence.Text = $"{result.Confidence:P0}";
            lblStatusMessage.Text = "OCR completed and saved successfully.";
        }
        catch (Exception ex)
        {
            lblStatusMessage.Text = "OCR error: " + ex.Message;
        }
        finally
        {
            prgLoading.Visible = false;
            btnRerunOcr.Enabled = true;
        }
    }

    // For opening a real screenshot
    public OcrReaderForm(
        int screenshotId,
        IScreenshotRepository repository,
        INavigationService navigation) : this()
    {
        if (screenshotId <= 0)
            throw new ArgumentOutOfRangeException(nameof(screenshotId));

        _repository = repository
            ?? throw new ArgumentNullException(nameof(repository));

        _navigation = navigation
            ?? throw new ArgumentNullException(nameof(navigation));

        _screenshotId = screenshotId;
        btnBack.Enabled = true;
        Shown += async (_, _) => await LoadScreenshotInfoAsync();
    }



    //هذه الدالة تقوم بالكشف عن اللغة المستخدمة في النص المستخرج من الصورة
    private static string DetectTextLanguage(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "-";

        int arabicCount = 0;
        int englishCount = 0;

        foreach (char c in text)
        {
            if ((c >= '\u0600' && c <= '\u06FF' && char.IsLetter(c)) ||
                (c >= '\u0750' && c <= '\u077F' && char.IsLetter(c)) ||
                (c >= '\u08A0' && c <= '\u08FF' && char.IsLetter(c)))
            {
                arabicCount++;
            }
            else if ((c >= 'A' && c <= 'Z') ||
                     (c >= 'a' && c <= 'z'))
            {
                englishCount++;
            }
        }

        int total = arabicCount + englishCount;

        if (total == 0)
            return "-";

        double arabicRatio = (double)arabicCount / total;
        double englishRatio = (double)englishCount / total;

        // Ignore a few incorrectly recognized letters.
        bool hasArabic = arabicCount >= 5 && arabicRatio >= 0.10;
        bool hasEnglish = englishCount >= 5 && englishRatio >= 0.10;

        if (hasArabic && hasEnglish)
            return "Arabic + English";

        if (hasArabic)
            return "Arabic";

        if (hasEnglish)
            return "English";

        return arabicCount >= englishCount ? "Arabic" : "English";
    }

    private async Task LoadScreenshotInfoAsync()
    {
        if (_repository == null || _screenshotId <= 0)
            return;

        try
        {
            var screenshot = await _repository.GetByIdAsync(_screenshotId);
            if (IsDisposed) return;

            if (screenshot == null)
            {
                lblFileName.Text = "Screenshot not found";
                lblOcrStatus.Text = "-";
                return;
            }

            lblFileName.Text = screenshot.FileName;
            lblOcrStatus.Text =
       screenshot.OcrStatus == OcrStatus.Completed &&
       string.IsNullOrWhiteSpace(screenshot.OcrText)
           ? "No text detected"
           : screenshot.OcrStatus.ToString();

            string ocrText = screenshot.OcrText ?? string.Empty;

            txtExtractedText.Text = ocrText;
            lblEmptyState.Visible = string.IsNullOrWhiteSpace(ocrText);
            if (screenshot.OcrStatus == OcrStatus.Completed &&
    string.IsNullOrWhiteSpace(screenshot.OcrText))
            {
                lblEmptyState.Text = "No text was detected in this image.";
            }

            if (lblEmptyState.Visible)
            {
                lblEmptyState.BringToFront();
            }

            lblCharCount.Text = $"{ocrText.Length} characters";
            lblLanguage.Text = DetectTextLanguage(ocrText);
            // Confidence is not persisted by the screenshot repository.
            lblConfidence.Text = "-";

            // Display the original screenshot
            if (File.Exists(screenshot.FilePath))
            {
                byte[] imageBytes =
                    await File.ReadAllBytesAsync(screenshot.FilePath);

                using var stream = new MemoryStream(imageBytes);
                using var loadedImage = Image.FromStream(stream);

                var newImage = new Bitmap(loadedImage);
                if (IsDisposed)
                {
                    newImage.Dispose();
                    return;
                }

                var oldImage = picOriginal.Image;
                picOriginal.Image = newImage;
                oldImage?.Dispose();

                lblImageMissing.Visible = false;
            }
            else
            {
                var oldImage = picOriginal.Image;
                picOriginal.Image = null;
                oldImage?.Dispose();

                lblImageMissing.Text = "Image file not found";
                lblImageMissing.Visible = true;
                lblImageMissing.BringToFront();
            }
        }
        catch (Exception ex)
        {
            lblStatusMessage.Text =
                "Failed to load screenshot: " + ex.Message;
        }
    }
    //]copy text method 
    private void BtnCopyText_Click(object? sender, EventArgs e)
    {
        string text = txtExtractedText.Text;

        if (string.IsNullOrWhiteSpace(text))
        {
            lblStatusMessage.Text = "No text available to copy.";
            return;
        }

        try
        {
            Clipboard.SetText(text);
            lblStatusMessage.Text = "Text copied to clipboard successfully.";
        }
        catch (Exception ex)
        {
            lblStatusMessage.Text = "Failed to copy text: " + ex.Message;
        }
    }
    private void BtnBack_Click(object? sender, EventArgs e)
    {
        if (_screenshotId <= 0) return;
        _navigation?.OpenScreenshotDetails(_screenshotId);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        var image = picOriginal.Image;
        picOriginal.Image = null;
        image?.Dispose();
        base.OnFormClosed(e);
    }

}
