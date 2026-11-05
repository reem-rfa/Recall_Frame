namespace RecallFrame.Core.DTOs;

public class OcrResult
{
    public string Text { get; set; } = string.Empty;   // "" مقبول: صورة بلا نص ≠ فشل
    public float? Confidence { get; set; }
    public string? ErrorMessage { get; set; }          // null = نجح
    public bool Succeeded => ErrorMessage is null;
}
