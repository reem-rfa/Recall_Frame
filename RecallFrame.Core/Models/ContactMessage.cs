namespace RecallFrame.Core.Models;

// One row of dbo.ContactMessages (Help > Contact Us).
public class ContactMessage
{
    public int MessageId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    // Bug Report | Feature Request | OCR/AI Issue | General Question
    public string MessageType { get; set; } = string.Empty;

    // Low | Normal | High
    public string Priority { get; set; } = "Normal";

    // Only for Bug Report and OCR/AI Issue.
    public DateTime? IssueDate { get; set; }

    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;

    // New | Resolved
    public string Status { get; set; } = "New";

    public DateTime CreatedAt { get; set; }
}
