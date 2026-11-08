
using RecallFrame.Core.DTOs;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;
using Tesseract;

namespace RecallFrame.Services.OCR;

public sealed class TesseractOcrService : IOcrService
{
    private readonly string _tessdataPath;

    public TesseractOcrService(string? tessdataPath = null)
    {
        _tessdataPath = tessdataPath
            ?? Path.Combine(AppContext.BaseDirectory, "tessdata");
    }

    public async Task<OcrResult> ExtractTextAsync(
        string imagePath,
        OcrLanguage language = OcrLanguage.Auto,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(imagePath))
            return Failed("Image path is empty.");

        if (!File.Exists(imagePath))
            return Failed("Image file was not found.");

        string languageCode = language switch
        {
            OcrLanguage.English => "eng",
            OcrLanguage.Arabic => "ara",
            OcrLanguage.ArabicAndEnglish => "ara+eng",
            OcrLanguage.Auto => "ara+eng",
            _ => throw new ArgumentOutOfRangeException(nameof(language))
        };

        if (!Directory.Exists(_tessdataPath))
            return Failed($"Tessdata folder not found: {_tessdataPath}");

        foreach (string code in languageCode.Split('+'))
        {
            string dataFile = Path.Combine(
                _tessdataPath,
                $"{code}.traineddata");

            if (!File.Exists(dataFile))
                return Failed($"Missing language file: {dataFile}");
        }

        try
        {
            byte[] imageBytes =
                await File.ReadAllBytesAsync(imagePath, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            return await Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                using var engine = new TesseractEngine(
                    _tessdataPath,
                    languageCode,
                    EngineMode.Default);

                using var image = Pix.LoadFromMemory(imageBytes);
                using var page = engine.Process(image);

                cancellationToken.ThrowIfCancellationRequested();

                return new OcrResult
                {
                    Text = (page.GetText() ?? string.Empty).Trim(),
                    Confidence = page.GetMeanConfidence(),
                    ErrorMessage = null
                };
            }, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Failed($"OCR failed: {ex.Message}");
        }
    }

    private static OcrResult Failed(string message) => new()
    {
        Text = string.Empty,
        Confidence = null,
        ErrorMessage = message
    };
}
