
using RecallFrame.Core.Models;

namespace RecallFrame.Core.Interfaces;

public interface ICollectionRepository
{
    // إنشاء مجموعة جديدة
    Task<int> InsertAsync(string name);

    // جلب جميع المجموعات
    Task<IReadOnlyList<Collection>> GetAllAsync();

    // جلب مجموعة محددة
    Task<Collection?> GetByIdAsync(int collectionId);

    // تعديل اسم مجموعة
    Task UpdateNameAsync(int collectionId, string newName);

    // حذف مجموعة دون حذف الصور الأصلية
    Task DeleteAsync(int collectionId);

    // إضافة صورة إلى مجموعة
    Task AddScreenshotAsync(
        int collectionId,
        int screenshotId);

    // إزالة صورة من مجموعة
    Task RemoveScreenshotAsync(
        int collectionId,
        int screenshotId);

    // جلب صور مجموعة معينة
    Task<IReadOnlyList<ScreenshotItem>> GetScreenshotsAsync(
        int collectionId);
}
