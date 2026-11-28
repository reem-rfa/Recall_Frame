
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
                var result = ReadPage(engine, image, engine.DefaultPageSegMode);
                cancellationToken.ThrowIfCancellationRequested();

                // Short labels and isolated lines in screenshots can be missed
                // by automatic page layout detection.
                if (result.Text.Length == 0)
                {
                    result = ReadPage(engine, image, PageSegMode.SparseText);
                    cancellationToken.ThrowIfCancellationRequested();
                }

                // A wide, short crop can be a single line whose connected
                // characters were skipped by the layout-based passes.
                if (result.Text.Length == 0 && image.Width >= 5L * image.Height)
                {
                    var line = ReadPage(engine, image, PageSegMode.RawLine);
                    // RawLine can hallucinate a single glyph on a blank strip.
                    if (line.Text.Count(char.IsLetterOrDigit) >= 2)
                        result = line;

                    cancellationToken.ThrowIfCancellationRequested();
                }

                return result;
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

    private static OcrResult ReadPage(TesseractEngine engine, Pix image, PageSegMode mode)
    {
        using var page = engine.Process(image, mode);
        return new OcrResult
        {
            Text = (page.GetText() ?? string.Empty).Trim(),
            Confidence = page.GetMeanConfidence()
        };
    }

    private static OcrResult Failed(string message) => new()
    {
        Text = string.Empty,
        Confidence = null,
        ErrorMessage = message
    };
}
