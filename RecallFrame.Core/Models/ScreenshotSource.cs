namespace RecallFrame.Core.Models;

public class ScreenshotSource
{
    public int SourceId { get; set; }
    public string FolderPath { get; set; } = string.Empty;
    public bool MonitorEnabled { get; set; }
    public bool IncludeSubfolders { get; set; }
}
