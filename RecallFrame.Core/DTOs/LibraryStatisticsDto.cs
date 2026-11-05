namespace RecallFrame.Core.DTOs;

public class LibraryStatisticsDto
{
    public int TotalScreenshots { get; set; }
    public int CompletedCount { get; set; }
    public int FailedCount { get; set; }
    public int FavoriteCount { get; set; }
    public int CollectionCount { get; set; }
}
