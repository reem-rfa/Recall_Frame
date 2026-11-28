namespace RecallFrame.Core.Interfaces;

// Implementations obtain provider credentials from configuration outside the repository.
public interface IImageDescriptionService
{
    /// <summary>يرسل الصورة للمزوّد ويرجع الوصف. يُستدعى فقط بعد موافقة المستخدم الصريحة.</summary>
    Task<string> DescribeAsync(string imagePath, CancellationToken cancellationToken);
}
