
using RecallFrame.Core.DTOs;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.Services.Monitoring;

try
{
    Console.WriteLine("Starting isolated OCR worker checks...");

    await CheckFailureAndRetryAsync();
    await CheckGracefulStopAsync();

    Console.WriteLine();
    Console.WriteLine("ALL OCR WORKER CHECKS PASSED");
}
catch (Exception ex)
{
    Console.Error.WriteLine("TEST FAILED: " + ex);
    Environment.ExitCode = 1;
}

static void Check(bool condition, string message)
{
    if (!condition)
        throw new Exception(message);
}

static async Task WaitUntilAsync(
    Func<bool> condition,
    int timeoutSeconds = 10)
{
    using var timeout = new CancellationTokenSource(
        TimeSpan.FromSeconds(timeoutSeconds));

    while (!condition())
    {
        timeout.Token.ThrowIfCancellationRequested();
        await Task.Delay(100, timeout.Token);
    }
}

// TEST 1: Failure, Retry, and successful OCR
static async Task CheckFailureAndRetryAsync()
{
    Console.WriteLine();
    Console.WriteLine("[1] Testing Failed -> Retry -> Completed");

    var screenshots = new FakeScreenshotRepository();
    var jobs = new FakeJobRepository(screenshots);
    var ocr = new FailOnceOcrService();

    var queue = new ProcessingQueueService(
        screenshots, jobs);

    await queue.EnqueueAsync(1);

    var worker = new OcrProcessingWorker(
        screenshots, jobs, ocr);

    worker.Start();

    try
    {
        // Wait until both the job and screenshot are Failed.
        await WaitUntilAsync(
            () =>
                jobs.Job?.Status == OcrStatus.Failed &&
                screenshots.Item.OcrStatus == OcrStatus.Failed);

        Check(
            screenshots.Item.OcrStatus == OcrStatus.Failed,
            "Screenshot was not marked Failed.");

        Check(
            jobs.Job?.ErrorMessage == "Simulated OCR failure.",
            "Failure message was not saved.");

        Console.WriteLine("PASS: OCR failure recorded.");

        await queue.RetryAsync(jobs.Job!.JobId);

        Check(
            jobs.Job.Status == OcrStatus.Pending,
            "Retry did not return job to Pending.");

        Check(
            screenshots.Item.OcrStatus == OcrStatus.Pending,
            "Retry did not reset screenshot to Pending.");

        Console.WriteLine(
            "PASS: Retry returned job to Pending.");

        await WaitUntilAsync(
            () =>
                jobs.Job.Status == OcrStatus.Completed &&
                screenshots.Item.OcrStatus == OcrStatus.Completed);

        Check(
            screenshots.Item.OcrText == "TEST OCR SUCCESS",
            "Extracted text was not saved.");

        Check(
            ocr.CallCount == 2,
            "Unexpected OCR invocation count.");

        Console.WriteLine(
            "PASS: OCR completed and text saved.");
    }
    finally
    {
        await worker.StopAsync();
    }
}

// TEST 2: Graceful application shutdown
static async Task CheckGracefulStopAsync()
{
    Console.WriteLine();
    Console.WriteLine("[2] Testing graceful shutdown");

    var screenshots = new FakeScreenshotRepository();
    var jobs = new FakeJobRepository(screenshots);
    var ocr = new ControlledOcrService();

    var queue = new ProcessingQueueService(
        screenshots, jobs);

    await queue.EnqueueAsync(1);

    var worker = new OcrProcessingWorker(
        screenshots, jobs, ocr);

    worker.Start();

    try
    {
        await ocr.Started.Task.WaitAsync(
            TimeSpan.FromSeconds(5));

        Check(
            jobs.Job?.Status == OcrStatus.Processing,
            "Job never entered Processing.");

        Console.WriteLine("PASS: OCR processing started.");

        // Simulate normal application shutdown during OCR.
        Task stopTask = worker.StopAsync();

        await Task.Delay(200);

        Check(
            !stopTask.IsCompleted,
            "Worker stopped before active OCR finished.");

        Console.WriteLine(
            "PASS: Shutdown waits for active OCR.");

        // Let the ongoing OCR finish.
        ocr.Finish.TrySetResult(new OcrResult
        {
            Text = "COMPLETED BEFORE SHUTDOWN"
        });

        await stopTask.WaitAsync(
            TimeSpan.FromSeconds(5));

        Check(
            jobs.Job?.Status == OcrStatus.Completed,
            "Job did not complete before shutdown.");

        Check(
            screenshots.Item.OcrText ==
                "COMPLETED BEFORE SHUTDOWN",
            "OCR text was not saved before shutdown.");

        Console.WriteLine(
            "PASS: Graceful shutdown completed.");
    }
    finally
    {
        // Prevent a test failure from leaving OCR waiting.
        ocr.Finish.TrySetResult(new OcrResult
        {
            Text = "TEST CLEANUP"
        });

    }
}

// Fake screenshot repository: RAM only, no SQL.
sealed class FakeScreenshotRepository : IScreenshotRepository
{
    public ScreenshotItem Item { get; } = new()
    {
        ScreenshotId = 1,
        SourceId = 1,
        FileName = "fake-test.png",
        FilePath = "fake-test.png",
        OcrStatus = OcrStatus.Pending
    };

    public Task<int> InsertAsync(ScreenshotItem screenshot) =>
        throw new NotSupportedException();

    public Task<ScreenshotItem?> GetByIdAsync(int screenshotId) =>
        Task.FromResult<ScreenshotItem?>(
            screenshotId == 1 ? Item : null);

    public Task<IReadOnlyList<ScreenshotItem>> GetRecentAsync(
        int count) =>
        Task.FromResult<IReadOnlyList<ScreenshotItem>>(
            new[] { Item });

    public Task<IReadOnlyList<ScreenshotItem>> GetRecentBySourceAsync(int count, int sourceId) =>
        throw new NotSupportedException();

    public Task<IReadOnlyList<ScreenshotItem>> GetLibraryImagesAsync(int? sourceId, bool favoritesOnly = false) =>
        throw new NotSupportedException();

    public Task UpdateTitleAsync(int id, string title)
    {
        Item.Title = title;
        return Task.CompletedTask;
    }

    public Task UpdateOcrTextAsync(
        int id,
        string text,
        OcrStatus status)
    {
        Item.OcrText = text;
        Item.OcrStatus = status;
        return Task.CompletedTask;
    }

    public Task SetOcrStatusAsync(
        int id,
        OcrStatus status)
    {
        Item.OcrStatus = status;
        return Task.CompletedTask;
    }

    public Task UpdateAiDescriptionAsync(
        int id,
        string description) =>
        Task.CompletedTask;

    public Task SetFavoriteAsync(
        int id,
        bool favorite) =>
        Task.CompletedTask;

    public Task DeleteAsync(int id) =>
        Task.CompletedTask;
}

// Fake job repository: RAM only, no SQL.
sealed class FakeJobRepository(FakeScreenshotRepository screenshots) : IProcessingJobRepository
{
    public ProcessingJob? Job { get; private set; }

    // FIX: This class needs its own Check method.
    // Top-level local functions cannot be accessed here.
    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    public Task<int> InsertAsync(ProcessingJob job)
    {
        job.JobId = 1;
        Job = job;
        return Task.FromResult(1);
    }

    public Task<ProcessingJob?> GetByIdAsync(int jobId) =>
        Task.FromResult(
            Job?.JobId == jobId ? Job : null);

    public Task<IReadOnlyList<ProcessingJob>>
        GetByScreenshotIdAsync(int screenshotId)
    {
        IReadOnlyList<ProcessingJob> result =
            Job is { } job &&
            job.ScreenshotId == screenshotId
                ? new[] { job }
                : Array.Empty<ProcessingJob>();

        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<ProcessingJob>> GetPendingAsync()
    {
        IReadOnlyList<ProcessingJob> result =
            Job is { Status: OcrStatus.Pending } job
                ? new[] { job }
                : Array.Empty<ProcessingJob>();

        return Task.FromResult(result);
    }

    public Task MarkProcessingAsync(
        int jobId,
        DateTime startedAt)
    {
        var job = RequireJob(jobId);

        Check(
            job.Status == OcrStatus.Pending,
            "Invalid transition to Processing.");

        job.Status = OcrStatus.Processing;
        job.StartedAt = startedAt;
        job.AttemptCount++;

        return Task.CompletedTask;
    }

    public Task MarkCompletedAsync(
        int jobId,
        DateTime completedAt)
    {
        var job = RequireJob(jobId);

        Check(
            job.Status == OcrStatus.Processing,
            "Invalid transition to Completed.");

        job.Status = OcrStatus.Completed;
        job.CompletedAt = completedAt;

        return Task.CompletedTask;
    }

    public Task MarkFailedAsync(
        int jobId,
        DateTime completedAt,
        string errorMessage)
    {
        var job = RequireJob(jobId);

        Check(
            job.Status == OcrStatus.Processing,
            "Invalid transition to Failed.");

        job.Status = OcrStatus.Failed;
        job.CompletedAt = completedAt;
        job.ErrorMessage = errorMessage;

        return Task.CompletedTask;
    }

    public Task ResetForRetryAsync(int jobId)
    {
        var job = RequireJob(jobId);

        Check(
            job.Status == OcrStatus.Failed,
            "Only Failed jobs can be retried.");

        if (screenshots.Item.OcrStatus != OcrStatus.Completed)
            screenshots.Item.OcrStatus = OcrStatus.Pending;

        job.Status = OcrStatus.Pending;
        job.StartedAt = null;
        job.CompletedAt = null;
        job.ErrorMessage = null;

        return Task.CompletedTask;
    }

    private ProcessingJob RequireJob(int jobId)
    {
        if (Job is null || Job.JobId != jobId)
            throw new InvalidOperationException(
                "Test job not found.");

        return Job;
    }
}

// Fake OCR: first call fails, second call succeeds.
sealed class FailOnceOcrService : IOcrService
{
    private int _calls;

    public int CallCount => _calls;

    public Task<OcrResult> ExtractTextAsync(
        string imagePath,
        OcrLanguage language = OcrLanguage.Auto,
        CancellationToken cancellationToken = default)
    {
        int attempt = Interlocked.Increment(ref _calls);

        return Task.FromResult(
            attempt == 1
                ? new OcrResult
                {
                    ErrorMessage = "Simulated OCR failure."
                }
                : new OcrResult
                {
                    Text = "TEST OCR SUCCESS"
                });
    }
}

// Fake OCR: finishes only when the test allows it.
sealed class ControlledOcrService : IOcrService
{
    public TaskCompletionSource<bool> Started { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    public TaskCompletionSource<OcrResult> Finish { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task<OcrResult> ExtractTextAsync(
        string imagePath,
        OcrLanguage language = OcrLanguage.Auto,
        CancellationToken cancellationToken = default)
    {
        Started.TrySetResult(true);
        return Finish.Task;
    }
}
