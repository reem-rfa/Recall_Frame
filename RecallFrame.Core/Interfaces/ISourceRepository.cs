
using RecallFrame.Core.Models;

namespace RecallFrame.Core.Interfaces;

public interface ISourceRepository
{
    // قراءة مصدر الصور المحفوظ
    Task<ScreenshotSource?> GetCurrentAsync();

    // إضافة المصدر أو تحديث إعداداته
    Task<int> SaveAsync(ScreenshotSource source);

    // إزالة إعدادات المصدر
    Task DeleteAsync(int sourceId);
}
