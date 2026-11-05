namespace RecallFrame.Core.Interfaces;

public interface IProcessingQueueService
{
    Task EnqueueAsync(int screenshotId);   // لا تنشئ أكثر من Job نشط للصورة نفسها
    Task RetryAsync(int jobId);
}
