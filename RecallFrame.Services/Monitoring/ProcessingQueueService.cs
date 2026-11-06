using System.Data.Common;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;

namespace RecallFrame.Services.Monitoring;

/// <summary>
/// Creates and retries durable OCR jobs. Does not perform OCR itself:
/// the OCR worker belongs to the team member implementing IOcrService.
/// </summary>
public sealed class ProcessingQueueService : IProcessingQueueService
{
    private readonly IScreenshotRepository _screenshots;
    private readonly IProcessingJobRepository _jobs;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public ProcessingQueueService(
        IScreenshotRepository screenshots,
        IProcessingJobRepository jobs)
    {
        _screenshots = screenshots ?? throw new ArgumentNullException(nameof(screenshots));
        _jobs = jobs ?? throw new ArgumentNullException(nameof(jobs));
    }

    public async Task EnqueueAsync(int screenshotId)
    {
        if (screenshotId <= 0) throw new ArgumentOutOfRangeException(nameof(screenshotId));

        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            var screenshot = await _screenshots.GetByIdAsync(screenshotId).ConfigureAwait(false)
                ?? throw new InvalidOperationException($"Screenshot {screenshotId} does not exist.");

            // One historical job per screenshot; Failed jobs must use RetryAsync.
            // A Completed screenshot must never be re-queued by a folder rescan.
            var previous = await _jobs.GetByScreenshotIdAsync(screenshotId).ConfigureAwait(false);
            if (previous.Count != 0 || screenshot.OcrStatus == OcrStatus.Completed)
                return;

            try
            {
                await _jobs.InsertAsync(new ProcessingJob
                {
                    ScreenshotId = screenshotId,
                    Status = OcrStatus.Pending,
                    CreatedAt = DateTime.Now,
                    AttemptCount = 0
                }).ConfigureAwait(false);
            }
            catch (DbException ex) when (IsSqlUniqueViolation(ex))
            {
                // Another instance may have created the same active job.
                // SQL index UX_ProcessingJobs_ActivePerScreenshot is the final guard.
                var concurrent = await _jobs.GetByScreenshotIdAsync(screenshotId).ConfigureAwait(false);
                if (concurrent.Count == 0) throw;
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task RetryAsync(int jobId)
    {
        if (jobId <= 0) throw new ArgumentOutOfRangeException(nameof(jobId));

        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            var job = await _jobs.GetByIdAsync(jobId).ConfigureAwait(false)
                ?? throw new InvalidOperationException($"Job {jobId} does not exist.");
            if (job.Status != OcrStatus.Failed)
                throw new InvalidOperationException("Only Failed jobs can be retried.");

            var all = await _jobs.GetByScreenshotIdAsync(job.ScreenshotId).ConfigureAwait(false);
            if (all.Any(j => j.JobId != jobId &&
                (j.Status == OcrStatus.Pending || j.Status == OcrStatus.Processing)))
                throw new InvalidOperationException("This screenshot already has an active job.");

            await _jobs.ResetForRetryAsync(jobId).ConfigureAwait(false);
            await _screenshots.SetOcrStatusAsync(job.ScreenshotId, OcrStatus.Pending)
                .ConfigureAwait(false);
        }
        finally
        {
            _gate.Release();
        }
    }

    private static bool IsSqlUniqueViolation(DbException ex)
    {
        // Avoid adding a SQL-client dependency to the Services project.
        // Both Microsoft.Data.SqlClient and System.Data.SqlClient expose Number.
        var number = ex.GetType().GetProperty("Number")?.GetValue(ex);
        return number is int n && (n == 2601 || n == 2627);
    }
}
