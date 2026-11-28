
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Enums;
using RecallFrame.Services.OCR;
using RecallFrame.DataAccess.Repositories;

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
    // Both the first opening of OCR Reader and the Re-run button use
    // the same processing pipeline and update the same Processing Status job.
    private bool _ocrInProgress;

    private async void BtnRerunOcr_Click(object? sender, EventArgs e)
    {
        await RunOcrAsync();
    }

    private async Task RunOcrAsync()
    {
        if (_repository == null || _screenshotId <= 0 || _ocrInProgress || IsDisposed)
            return;

        _ocrInProgress = true;
        btnRerunOcr.Enabled = false;
        prgLoading.Visible = true;
        lblStatusMessage.Text = "Extracting text...";
        SetOcrStatusBadge(OcrStatus.Processing);

        var jobs = new ProcessingJobRepository();
        int? activeJobId = null;
        bool alreadyCompleted = false;

        try
        {
            var screenshot = await _repository.GetByIdAsync(_screenshotId);
            if (IsDisposed) return;

            if (screenshot == null)
            {
                lblStatusMessage.Text = "Screenshot not found.";
                return;
            }

            // Rescans normally create a Pending job; support manually added
            // screenshots too, and retry previously Failed jobs on user click.
            var existing = await jobs.GetByScreenshotIdAsync(_screenshotId);
            var job = existing.FirstOrDefault();
            int? pendingJobId = null;
            if (job == null)
            {
                pendingJobId = await jobs.InsertAsync(new RecallFrame.Core.Models.ProcessingJob
                {
                    ScreenshotId = _screenshotId,
                    Status = OcrStatus.Pending,
                    CreatedAt = DateTime.Now
                });
            }
            else if (job.Status == OcrStatus.Completed)
            {
                // Preserve Completed when re-running OCR: one successful
                // operation is enough for the overall status.
                alreadyCompleted = true;
            }
            else if (job.Status == OcrStatus.Processing)
            {
                await LoadScreenshotInfoAsync();
                if (!IsDisposed)
                    lblStatusMessage.Text = "OCR is already processing this screenshot.";
                return;
            }
            else
            {
                pendingJobId = job.JobId;
                if (job.Status == OcrStatus.Failed)
                    await jobs.ResetForRetryAsync(job.JobId);
            }

            if (pendingJobId is int jobId)
            {
                try
                {
                    await jobs.MarkProcessingAsync(jobId, DateTime.Now);
                    activeJobId = jobId;
                }
                catch (InvalidOperationException)
                {
                    var currentJob = await jobs.GetByIdAsync(jobId);
                    if (currentJob?.Status is not (OcrStatus.Processing or OcrStatus.Completed))
                        throw;

                    await LoadScreenshotInfoAsync();
                    if (!IsDisposed)
                        lblStatusMessage.Text = currentJob.Status == OcrStatus.Completed
                            ? "OCR completed in the background."
                            : "OCR is already processing this screenshot.";
                    return;
                }
            }

            if (!alreadyCompleted)
                await _repository.SetOcrStatusAsync(_screenshotId, OcrStatus.Processing);

            var result = await _ocrService.ExtractTextAsync(
                screenshot.FilePath, OcrLanguage.ArabicAndEnglish);

            if (!result.Succeeded)
                throw new InvalidOperationException(result.ErrorMessage ?? "OCR failed.");

            // An empty text result is still a successful OCR operation.
            await _repository.UpdateOcrTextAsync(
                _screenshotId, result.Text ?? string.Empty, OcrStatus.Completed);
            alreadyCompleted = true;

            if (activeJobId.HasValue)
                await jobs.MarkCompletedAsync(activeJobId.Value, DateTime.Now);

            if (IsDisposed) return;
            string text = result.Text ?? string.Empty;
            txtExtractedText.Text = text;
            lblEmptyState.Visible = string.IsNullOrWhiteSpace(text);
            if (lblEmptyState.Visible)
                lblEmptyState.BringToFront();

            lblCharCount.Text = $"{text.Length} characters";
            SetOcrStatusBadge(OcrStatus.Completed, text.Length == 0);
            lblLanguage.Text = text.Length == 0 ? "-" : DetectTextLanguage(text);
            lblConfidence.Text = text.Length == 0 ? "-" : $"{result.Confidence:P0}";
            lblStatusMessage.Text = text.Length == 0
                ? "OCR finished. No text detected."
                : "OCR completed and saved successfully.";
        }
        catch (Exception ex)
        {
            // If OCR was previously successful, a failed manual re-run must
            // not erase the existing Completed overall status.
            if (activeJobId.HasValue)
            {
                try
                {
                    if (alreadyCompleted)
                    {
                        await jobs.MarkCompletedAsync(activeJobId.Value, DateTime.Now);
                    }
                    else
                    {
                        await _repository.SetOcrStatusAsync(_screenshotId, OcrStatus.Failed);
                        await jobs.MarkFailedAsync(activeJobId.Value, DateTime.Now, ex.Message);
                    }
                }
                catch (Exception stateError)
                {
                    lblStatusMessage.Text = "OCR error: " + ex.Message
                        + " (Could not save processing status: " + stateError.Message + ")";
                    return;
                }
            }

            if (!IsDisposed)
            {
                SetOcrStatusBadge(alreadyCompleted ? OcrStatus.Completed : OcrStatus.Failed);
                lblStatusMessage.Text = "OCR error: " + ex.Message;
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                prgLoading.Visible = false;
                btnRerunOcr.Enabled = true;
                _ocrInProgress = false;
            }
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
        Shown += async (_, _) => await OnReaderShownAsync();
    }



    // Display any saved OCR result immediately. Only a new Pending image
    // runs OCR automatically when the user opens OCR Reader.
    // Failed images wait for an explicit Re-run click.
    private async Task OnReaderShownAsync()
    {
        await LoadScreenshotInfoAsync();

        if (_repository == null || IsDisposed || _screenshotId <= 0)
            return;

        try
        {
            var screenshot = await _repository.GetByIdAsync(_screenshotId);
            if (IsDisposed || screenshot == null)
                return;

            if (screenshot.OcrStatus == OcrStatus.Pending)
                await RunOcrAsync();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                lblStatusMessage.Text = "Unable to start OCR: " + ex.Message;
        }
    }

    // Update the status label's text and colors together, without altering its font,
    // position, size or padding. This also supports the application's dark theme.
    private void SetOcrStatusBadge(OcrStatus status, bool noTextDetected = false)
    {
        if (IsDisposed) return;

        bool dark = (lblOcrStatus.Parent?.BackColor ?? BackColor).GetBrightness() < 0.45f;
        lblOcrStatus.Text = status == OcrStatus.Completed && noTextDetected
            ? "No text detected"
            : status.ToString();

        switch (status)
        {
            case OcrStatus.Completed:
                lblOcrStatus.BackColor = dark ? Color.FromArgb(20, 83, 65) : Color.FromArgb(220, 252, 231);
                lblOcrStatus.ForeColor = dark ? Color.FromArgb(134, 239, 172) : Color.FromArgb(22, 101, 52);
                break;
            case OcrStatus.Processing:
                lblOcrStatus.BackColor = dark ? Color.FromArgb(30, 58, 95) : Color.FromArgb(219, 234, 254);
                lblOcrStatus.ForeColor = dark ? Color.FromArgb(147, 197, 253) : Color.FromArgb(30, 64, 175);
                break;
            case OcrStatus.Failed:
                lblOcrStatus.BackColor = dark ? Color.FromArgb(90, 35, 40) : Color.FromArgb(254, 226, 226);
                lblOcrStatus.ForeColor = dark ? Color.FromArgb(252, 165, 165) : Color.FromArgb(153, 27, 27);
                break;
            default:
                lblOcrStatus.BackColor = dark ? Color.FromArgb(75, 57, 29) : Color.FromArgb(252, 247, 226);
                lblOcrStatus.ForeColor = dark ? Color.FromArgb(253, 230, 138) : Color.FromArgb(146, 64, 14);
                break;
        }
        lblOcrStatus.Invalidate();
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
            SetOcrStatusBadge(
                screenshot.OcrStatus,
                screenshot.OcrStatus == OcrStatus.Completed &&
                string.IsNullOrWhiteSpace(screenshot.OcrText));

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
