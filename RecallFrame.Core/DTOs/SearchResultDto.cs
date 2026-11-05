
using RecallFrame.Core.Enums;

namespace RecallFrame.Core.DTOs;

public class SearchResultDto
{
    public int ScreenshotId { get; set; }

    public string Title { get; set; } = string.Empty;

    // مسار الصورة لعرض المصغرة
    public string FilePath { get; set; } = string.Empty;

    // مقتطف النص المطابق
    public string Snippet { get; set; } = string.Empty;

    // الحقل الذي يحتوي التطابق الأساسي
    public SearchField MatchedField { get; set; }

    // تاريخ الصورة
    public DateTime CapturedAt { get; set; }
}