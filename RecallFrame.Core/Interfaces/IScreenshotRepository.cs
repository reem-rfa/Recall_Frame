using RecallFrame.Core.Enums;
using RecallFrame.Core.Models;

namespace RecallFrame.Core.Interfaces;

public interface IScreenshotRepository
{
    Task<int> InsertAsync(ScreenshotItem screenshot);
    Task<ScreenshotItem?> GetByIdAsync(int screenshotId);
    Task<IReadOnlyList<ScreenshotItem>> GetRecentAsync(int count);
    Task UpdateTitleAsync(int screenshotId, string title);
    Task UpdateOcrTextAsync(int screenshotId, string ocrText, OcrStatus status);
    Task SetOcrStatusAsync(int screenshotId, OcrStatus status);
    Task UpdateAiDescriptionAsync(int screenshotId, string description);
    Task SetFavoriteAsync(int screenshotId, bool isFavorite);
    Task DeleteAsync(int screenshotId);
}
