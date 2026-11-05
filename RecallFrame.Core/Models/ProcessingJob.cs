
using RecallFrame.Core.Enums;

namespace RecallFrame.Core.Models;

public class ProcessingJob
{
    public int JobId { get; set; }
    public int ScreenshotId { get; set; }

    public OcrStatus Status { get; set; } = OcrStatus.Pending;

    public DateTime CreatedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public int AttemptCount { get; set; }

    public string? ErrorMessage { get; set; }
}
