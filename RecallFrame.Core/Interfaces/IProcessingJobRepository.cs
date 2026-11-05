
using RecallFrame.Core.Models;

namespace RecallFrame.Core.Interfaces;

public interface IProcessingJobRepository
{
    Task<int> InsertAsync(ProcessingJob job);

    Task<ProcessingJob?> GetByIdAsync(int jobId);

    Task<IReadOnlyList<ProcessingJob>> GetByScreenshotIdAsync(
        int screenshotId);

    Task<IReadOnlyList<ProcessingJob>> GetPendingAsync();

    Task MarkProcessingAsync(int jobId, DateTime startedAt);

    Task MarkCompletedAsync(int jobId, DateTime completedAt);

    Task MarkFailedAsync(
        int jobId,
        DateTime completedAt,
        string errorMessage);

    Task ResetForRetryAsync(int jobId);
}
