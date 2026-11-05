
using RecallFrame.Core.Models;

namespace RecallFrame.Core.Interfaces;

public interface ITagRepository
{
    // جلب جميع الوسوم
    Task<IReadOnlyList<Tag>> GetAllAsync();

    // جلب وسوم صورة محددة
    Task<IReadOnlyList<Tag>> GetByScreenshotIdAsync(
        int screenshotId);

    // إنشاء وسم جديد وإرجاع معرفه
    Task<int> InsertAsync(string name);

    // إضافة وسم إلى صورة
    Task AddToScreenshotAsync(
        int screenshotId,
        int tagId);

    // إزالة وسم من صورة دون حذفه من المكتبة
    Task RemoveFromScreenshotAsync(
        int screenshotId,
        int tagId);

    // حذف الوسم من المكتبة وعلاقاته بالصور
    Task DeleteAsync(int tagId);
}
