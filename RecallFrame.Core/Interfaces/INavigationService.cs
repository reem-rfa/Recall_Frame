
using RecallFrame.Core.DTOs;

namespace RecallFrame.Core.Interfaces;

public interface INavigationService
{
    // الصفحة الرئيسية
    void OpenHome();

    // مصادر الصور وحالة المعالجة
    void OpenScreenshotSources();
    void OpenProcessingStatus();

    // تفاصيل الصور ومحتواها
    void OpenScreenshotDetails(int screenshotId);
    void OpenOcrReader(int screenshotId);
    void OpenAiDescription(int screenshotId);

    // البحث والمعاينة
    void OpenSmartSearch();
    void OpenSearchResults(SearchCriteria criteria);
    void OpenImagePreview(int screenshotId);

    // تنظيم المكتبة
    void OpenCollections();
    void OpenFavorites();
    void OpenStatistics();
}