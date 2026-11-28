
using System.Diagnostics;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;

namespace RecallFrame.Services.Monitoring;

public sealed class OcrProcessingWorker
{
    private readonly IScreenshotRepository _screenshots;
    private readonly IProcessingJobRepository _jobs;
    private readonly IOcrService _ocr;

    private readonly CancellationTokenSource _stop = new();
    private Task? _workerTask;

    public OcrProcessingWorker(
        IScreenshotRepository screenshots,
        IProcessingJobRepository jobs,
        IOcrService ocr)
    {
        _screenshots = screenshots;
        _jobs = jobs;
        _ocr = ocr;
    }

    public void Start()
    {
        _workerTask ??= Task.Run(ProcessLoopAsync);
    }

    private async Task ProcessLoopAsync()
    {
        while (!_stop.IsCancellationRequested)
        {
            try
            {
                var pendingJobs = await _jobs.GetPendingAsync();

                foreach (ProcessingJob job in pendingJobs)
                {
                    if (_stop.IsCancellationRequested)
                        break;

                    await ProcessJobAsync(job);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[OCR worker] " + ex);
            }

            try
            {
                await Task.Delay(3000, _stop.Token);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task ProcessJobAsync(ProcessingJob job)
    {
        // Claim the job before starting OCR.
        try
        {
            await _jobs.MarkProcessingAsync(
                job.JobId,
                DateTime.Now);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                "[OCR worker] Could not claim job: " + ex);
            return;
        }

        try
        {
            var screenshot =
                await _screenshots.GetByIdAsync(job.ScreenshotId);

            if (screenshot is null)
                throw new InvalidOperationException(
                    "Screenshot not found.");

            // OCR may already have been completed manually.
            // Preserve the saved text and reconcile the job.
            if (screenshot.OcrStatus == OcrStatus.Completed)
            {
                await _jobs.MarkCompletedAsync(
                    job.JobId,
                    DateTime.Now);
                return;
            }

            await _screenshots.SetOcrStatusAsync(
                screenshot.ScreenshotId,
                OcrStatus.Processing);

            var result = await _ocr.ExtractTextAsync(
                screenshot.FilePath,
                OcrLanguage.ArabicAndEnglish);

            if (!result.Succeeded)
                throw new InvalidOperationException(
                    result.ErrorMessage ?? "OCR failed.");

            // Empty text is still a successful OCR result.
            await _screenshots.UpdateOcrTextAsync(
                screenshot.ScreenshotId,
                result.Text ?? string.Empty,
                OcrStatus.Completed);

            await _jobs.MarkCompletedAsync(
                job.JobId,
                DateTime.Now);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                "[OCR worker] Processing failed: " + ex);

            try
            {
                var current =
                    await _screenshots.GetByIdAsync(
                        job.ScreenshotId);

                // Do not overwrite successfully saved OCR.
                if (current?.OcrStatus == OcrStatus.Completed)
                {
                    await _jobs.MarkCompletedAsync(
                        job.JobId,
                        DateTime.Now);
                    return;
                }

                if (current is not null)
                {
                    await _screenshots.SetOcrStatusAsync(
                        job.ScreenshotId,
                        OcrStatus.Failed);
                }

                await _jobs.MarkFailedAsync(
                    job.JobId,
                    DateTime.Now,
                    ex.Message);
            }
            catch (Exception updateEx)
            {
                Debug.WriteLine(
                    "[OCR worker] State update failed: " +
                    updateEx);
            }
        }
    }

    public async Task StopAsync()
    {
        if (_workerTask is null)
            return;

        _stop.Cancel();

        // Allow an OCR operation already in progress
        // to finish before the application exits.
        await _workerTask;

        _stop.Dispose();
    }
}
