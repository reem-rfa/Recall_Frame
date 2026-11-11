namespace RecallFrame.Core.DTOs;

public class LibraryStatisticsDto
{
    public int TotalScreenshots { get; set; }
    public int CompletedCount { get; set; }
    public int FailedCount { get; set; }
    public int FavoriteCount { get; set; }
    public int CollectionCount { get; set; }
    public int PendingCount { get; set; }
    public int AiDescriptionCount { get; set; }
    public int GroupedItemsCount { get; set; }
    public long TotalStorageBytes { get; set; }
    public long DatabaseBytes { get; set; }
    public DateTime? OldestScreenshotAt { get; set; }
}
