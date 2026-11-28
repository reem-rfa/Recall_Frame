using RecallFrame.Core.Models;

namespace RecallFrame.Core.Interfaces;

public interface IContactMessageRepository
{
    // حفظ رسالة جديدة وإرجاع رقمها
    Task<int> InsertAsync(ContactMessage message);

    // جلب كل الرسائل (الأحدث أولًا)
    Task<IReadOnlyList<ContactMessage>> GetAllAsync();

    // تغيير الحالة: New أو Resolved
    Task UpdateStatusAsync(int messageId, string status);

    // حذف رسالة
    Task DeleteAsync(int messageId);
}
