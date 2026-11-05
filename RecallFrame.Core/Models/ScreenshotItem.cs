using RecallFrame.Core.Enums;

namespace RecallFrame.Core.Models;

public class ScreenshotItem
{
    public int ScreenshotId { get; set; }
    public int SourceId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string? OcrText { get; set; }        // null = لم يُعالَج، "" = معالَج بلا نص
    public string? AiDescription { get; set; }  // حقل واحد في Screenshots (المصدر الوحيد للحقيقة)
    public OcrStatus OcrStatus { get; set; }
    public bool IsFavorite { get; set; }
    public DateTime CapturedAt { get; set; }    // تاريخ الملف
    public DateTime AddedAt { get; set; }       // وقت الإضافة لقاعدة البيانات
    public long FileSize { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
}
