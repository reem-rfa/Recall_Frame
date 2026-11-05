namespace RecallFrame.Core.Enums;

// يُخزَّن في SQL كنص (Pending/Processing/Completed/Failed) وليس كرقم، فلا يعتمد على ترتيب القيم.
public enum OcrStatus
{
    Pending,
    Processing,
    Completed,
    Failed
}
