namespace RecallFrame.Core.Interfaces;

// عقد بسيط لأي مزوّد يصف الصور (مثل Gemini). لا يوجد تنفيذ حاليًا، فالفورم تعرض
// "Gemini integration is not configured" وتبقى Generate معطّلة. المفاتيح السرية
// يجب أن تُقرأ داخل التنفيذ من مصدر آمن (متغير بيئة / user-secrets) وليس من الكود.
public interface IImageDescriptionService
{
    /// <summary>يرسل الصورة للمزوّد ويرجع الوصف. يُستدعى فقط بعد موافقة المستخدم الصريحة.</summary>
    Task<string> DescribeAsync(string imagePath, CancellationToken cancellationToken);
}
