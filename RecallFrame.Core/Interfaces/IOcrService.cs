
using RecallFrame.Core.DTOs;
using RecallFrame.Core.Enums;

namespace RecallFrame.Core.Interfaces;

public interface IOcrService
{
    Task<OcrResult> ExtractTextAsync(
        string imagePath,
        OcrLanguage language = OcrLanguage.Auto,
        CancellationToken cancellationToken = default);
}
