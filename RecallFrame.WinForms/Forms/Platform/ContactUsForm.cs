using System.Globalization;
using System.Text.RegularExpressions;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Repositories;
using RecallFrame.WinForms.Controls;

namespace RecallFrame.WinForms.Forms.Platform;

// Help > Contact Us... (MDI page). Validates every field and saves the message
// to dbo.ContactMessages through ContactMessageRepository.
public partial class ContactUsForm : Form
{
    private const int SubjectMin = 5, SubjectMax = 150;
    private const int MessageMin = 20, MessageMax = 2000;

    // Letters only (English A–Z and Arabic letters), single spaces between words.
    private static readonly Regex NamePattern = new(
        @"^[A-Za-zء-يٱ-ۓ]+(?: [A-Za-zء-يٱ-ۓ]+)*$",
        RegexOptions.CultureInvariant);

    // Strict email: no leading/trailing/double dots, real domain labels, 2–24 letter TLD.
    private static readonly Regex EmailPattern = new(
        @"^(?!\.)(?!.*\.\.)[A-Za-z0-9._%+-]{1,64}(?<!\.)@(?:[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?\.)+[A-Za-z]{2,24}$",
        RegexOptions.CultureInvariant);

    private readonly IContactMessageRepository repository;

    public ContactUsForm(IContactMessageRepository? repository = null)
    {
        InitializeComponent();
        this.repository = repository ?? new ContactMessageRepository();

        // Values that depend on "today" cannot live in the Designer.
        dtpIssueDate.MaxDate = DateTime.Today;
        dtpIssueDate.MinDate = DateTime.Today.AddYears(-5);
        dtpIssueDate.Value = DateTime.Today;
        cmbPriority.SelectedItem = "Normal";

        foreach (Control field in new Control[] { txtFullName, txtEmail, mtbPhone, messageTypePanel,
                     txtSubject, txtMessage, chkConsent })
        {
            errorProvider.SetIconAlignment(field, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(field, 4);
        }

        toolTip.SetToolTip(txtFullName, "Arabic or English letters and spaces only.");
        toolTip.SetToolTip(mtbPhone, "Saudi mobile number starting with 5, e.g. +966 55 123 4567.");
        toolTip.SetToolTip(dtpIssueDate, "Shown in your Windows calendar; the Gregorian date is beside it.");

        // Input restrictions while typing.
        txtFullName.KeyPress += (_, e) => e.Handled = !IsAllowedNameChar(e.KeyChar);
        txtEmail.KeyPress += (_, e) => e.Handled = char.IsWhiteSpace(e.KeyChar);

        // Validation when leaving a field (and again on Send).
        txtFullName.Validating += (_, _) => Show(txtFullName, ValidateFullName());
        txtEmail.Validating += (_, _) => Show(txtEmail, ValidateEmail());
        mtbPhone.Validating += (_, _) => Show(mtbPhone, ValidatePhone());
        txtSubject.Validating += (_, _) => Show(txtSubject, ValidateSubject());
        txtMessage.Validating += (_, _) => Show(txtMessage, ValidateMessage());

        foreach (RadioButton option in TypeOptions)
            option.CheckedChanged += (_, _) =>
            {
                UpdateIssueDateState();
                if (SelectedType is not null) errorProvider.SetError(messageTypePanel, "");
            };
        dtpIssueDate.ValueChanged += (_, _) => UpdateIssueDateState();
        txtMessage.TextChanged += (_, _) => UpdateCharCounter();
        chkConsent.CheckedChanged += (_, _) =>
        {
            btnSend.Enabled = chkConsent.Checked;
            if (chkConsent.Checked) errorProvider.SetError(chkConsent, "");
        };

        btnSend.Click += async (_, _) => await SendAsync();
        lnkClear.LinkClicked += (_, _) => ClearForm(clearStatus: true);

        // Put the caret on the first empty digit after "+966 " when the field is focused or clicked.
        mtbPhone.Enter += (_, _) => BeginInvoke((Action)PlacePhoneCaret);
        mtbPhone.MouseUp += (_, _) => BeginInvoke((Action)PlacePhoneCaret);

        // Keep the readable width similar to the other pages and recolor
        // link/status text after the app's Light/Dark theme is applied.
        viewportPanel.ClientSizeChanged += (_, _) => FitPageWidth();
        formCard.BackColorChanged += (_, _) => ApplyThemeAccents();
        Shown += (_, _) => { FitPageWidth(); ApplyThemeAccents(); };

        UpdateIssueDateState();
        UpdateCharCounter();
        ApplyThemeAccents();
    }

    private RadioButton[] TypeOptions => new[] { rdoBugReport, rdoFeatureRequest, rdoOcrAiIssue, rdoGeneralQuestion };

    private string? SelectedType => TypeOptions.FirstOrDefault(o => o.Checked)?.Text;

    private bool IssueDateApplies => rdoBugReport.Checked || rdoOcrAiIssue.Checked;

    private bool IsDark => formCard.BackColor.GetBrightness() < .4f;

    // ------------------------------------------------------------------
    // Validation rules (each returns an error message, or "" when valid)
    // ------------------------------------------------------------------
    private static bool IsAllowedNameChar(char c) =>
        char.IsControl(c) || c == ' ' ||
        (c is >= 'A' and <= 'Z') || (c is >= 'a' and <= 'z') ||
        (c >= 'ء' && c <= 'ي') || (c >= 'ٱ' && c <= 'ۓ');

    private string ValidateFullName()
    {
        string name = txtFullName.Text.Trim();
        if (name.Length == 0) return "Full name is required.";
        if (name.Length < 2) return "Full name must be at least 2 letters.";
        if (!NamePattern.IsMatch(name)) return "Use Arabic or English letters with single spaces only.";
        return "";
    }

    private string ValidateEmail()
    {
        string email = txtEmail.Text.Trim();
        if (email.Length == 0) return "Email is required.";
        if (!EmailPattern.IsMatch(email)) return "Enter a valid email, e.g. name@example.com.";
        return "";
    }

    private string ValidatePhone()
    {
        string national = new(mtbPhone.Text.Skip(4).Where(char.IsDigit).ToArray());
        if (national.Length == 0) return "Mobile number is required.";
        if (!mtbPhone.MaskCompleted) return "Complete the mobile number: +966 5X XXX XXXX.";
        if (national[0] != '5') return "Saudi mobile numbers start with 5 after +966.";
        return "";
    }

    private string ValidateType() => SelectedType is null ? "Choose a message type." : "";

    private string ValidateSubject()
    {
        int length = txtSubject.Text.Trim().Length;
        if (length == 0) return "Subject is required.";
        if (length < SubjectMin) return $"Subject must be at least {SubjectMin} characters.";
        if (length > SubjectMax) return $"Subject must be at most {SubjectMax} characters.";
        return "";
    }

    private string ValidateMessage()
    {
        int length = txtMessage.Text.Trim().Length;
        if (length == 0) return "Message is required.";
        if (length < MessageMin) return $"Message must be at least {MessageMin} characters ({length} so far).";
        if (length > MessageMax) return $"Message must be at most {MessageMax} characters.";
        return "";
    }

    private string ValidateConsent() =>
        chkConsent.Checked ? "" : "Please agree so we can save your details for follow-up.";

    // "Subject must be at least 5..." -> "Must be at least 5..." (the bullet already names the field).
    private static string WithoutCaption(string error, string caption)
    {
        if (!error.StartsWith(caption + " ", StringComparison.OrdinalIgnoreCase))
            return error;
        string rest = error[(caption.Length + 1)..];
        return char.ToUpperInvariant(rest[0]) + rest[1..];
    }

    private string Show(Control field, string error)
    {
        errorProvider.SetError(field, error);
        return error;
    }

    // Runs every rule, shows all errors at once, and focuses the first invalid field.
    private bool ValidateAll()
    {
        var checks = new (Control Field, string Caption, string Error)[]
        {
            (txtFullName, "Full name", Show(txtFullName, ValidateFullName())),
            (txtEmail, "Email", Show(txtEmail, ValidateEmail())),
            (mtbPhone, "Mobile number", Show(mtbPhone, ValidatePhone())),
            (messageTypePanel, "Message type", Show(messageTypePanel, ValidateType())),
            (txtSubject, "Subject", Show(txtSubject, ValidateSubject())),
            (txtMessage, "Message", Show(txtMessage, ValidateMessage())),
            (chkConsent, "Agreement", Show(chkConsent, ValidateConsent()))
        };

        var invalid = checks.Where(c => c.Error.Length > 0).ToList();
        if (invalid.Count == 0)
            return true;

        SetStatus($"Please fix {invalid.Count} highlighted field(s).", error: true);

        // One popup listing every problem; the red icons stay beside each field.
        string details = string.Join(Environment.NewLine,
            invalid.Select(c => $"• {c.Caption}: {WithoutCaption(c.Error, c.Caption)}"));
        MessageBox.Show(this,
            "Please correct the following before sending:" + Environment.NewLine + Environment.NewLine + details,
            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        // Focus after the popup closes so the cursor lands on the first invalid field.
        Control first = invalid[0].Field;
        (first == messageTypePanel ? rdoBugReport : first).Focus();
        return false;
    }

    // ------------------------------------------------------------------
    // UI state
    // ------------------------------------------------------------------
    private void UpdateIssueDateState()
    {
        dtpIssueDate.Enabled = IssueDateApplies;
        lblIssueDateEcho.Text = IssueDateApplies
            ? "= " + dtpIssueDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            : "Only for Bug Report and OCR/AI Issue";
    }

    private void UpdateCharCounter()
    {
        int length = txtMessage.Text.Trim().Length;
        lblCharCounter.Text = $"{txtMessage.TextLength} / {MessageMax}";
        bool tooShort = length > 0 && length < MessageMin;
        lblCharCounter.ForeColor = tooShort ? ErrorColor : MutedColor;
    }

    private Color ErrorColor => IsDark ? Color.FromArgb(255, 159, 166) : Color.FromArgb(176, 42, 55);
    private Color SuccessColor => IsDark ? Color.FromArgb(130, 218, 169) : Color.FromArgb(36, 111, 77);
    private Color MutedColor => IsDark ? RecallPalette.NightMuted : Color.FromArgb(98, 112, 122);

    private void SetStatus(string text, bool error = false, bool success = false)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = error ? ErrorColor : success ? SuccessColor : MutedColor;
    }

    private void ApplyThemeAccents()
    {
        Color link = IsDark ? RecallPalette.NightAccentText : RecallPalette.AccentText;
        lnkClear.LinkColor = lnkClear.ActiveLinkColor = lnkClear.VisitedLinkColor = link;
        UpdateCharCounter();
    }

    private void FitPageWidth()
    {
        // Cap the readable width at ~1000px; extra space stays on the right.
        int client = viewportPanel.ClientSize.Width;
        int side = LogicalToDeviceUnits(44);
        int maxContent = LogicalToDeviceUnits(1000);
        int right = Math.Max(side, client - side - maxContent);
        if (pagePanel.Padding.Right != right)
            pagePanel.Padding = new Padding(side, pagePanel.Padding.Top, right, pagePanel.Padding.Bottom);
    }

    private void ClearForm(bool clearStatus)
    {
        txtFullName.Clear();
        txtEmail.Clear();
        mtbPhone.Clear();
        foreach (RadioButton option in TypeOptions)
            option.Checked = false;
        cmbPriority.SelectedItem = "Normal";
        dtpIssueDate.Value = DateTime.Today;
        txtSubject.Clear();
        txtMessage.Clear();
        chkConsent.Checked = false;
        if (clearStatus)
            SetStatus("Fields marked * are required.");
        // Moving focus runs Validating on the (now empty) field that had it,
        // so clear the error icons only after focus has moved.
        txtFullName.Focus();
        errorProvider.Clear();
    }

    // ------------------------------------------------------------------
    // Insert
    // ------------------------------------------------------------------
    private async Task SendAsync()
    {
        if (!ValidateAll())
            return;

        var message = new ContactMessage
        {
            FullName = Regex.Replace(txtFullName.Text.Trim(), " {2,}", " "),
            Email = txtEmail.Text.Trim(),
            Phone = mtbPhone.Text,
            MessageType = SelectedType!,
            Priority = cmbPriority.SelectedItem?.ToString() ?? "Normal",
            IssueDate = IssueDateApplies ? dtpIssueDate.Value.Date : null,
            Subject = txtSubject.Text.Trim(),
            Body = txtMessage.Text.Trim()
        };

        btnSend.Enabled = false;
        SetStatus("Saving...");
        try
        {
            int id = await repository.InsertAsync(message);
            if (IsDisposed) return;
            ClearForm(clearStatus: false);
            SetStatus($"Thank you! Message #{id} was saved.", success: true);
            SuccessToast.ShowCentered(MdiParent ?? this,
                "Your message has been sent successfully!", IsDark);
        }
        catch (Exception error)
        {
            if (IsDisposed) return;
            SetStatus("Could not save the message: " + error.Message, error: true);
            btnSend.Enabled = chkConsent.Checked;
        }
    }

    // ------------------------------------------------------------------
    // Mobile caret: jump to the first empty digit after "+966 "
    // ------------------------------------------------------------------
    private void PlacePhoneCaret()
    {
        if (mtbPhone.IsDisposed || !mtbPhone.Focused || mtbPhone.SelectionLength > 0)
            return;

        int firstEmpty = mtbPhone.MaskedTextProvider?.FindUnassignedEditPositionFrom(0, true) ?? -1;
        if (firstEmpty < 0)
            return; // number already complete: leave the caret where the user clicked

        // Clicked on the "+966 " prefix or past the typed digits -> first empty digit.
        // Clicking inside digits already typed keeps the user's position for editing.
        if (mtbPhone.SelectionStart < firstEmpty && mtbPhone.SelectionStart >= PhonePrefixLength)
            return;
        mtbPhone.Select(firstEmpty, 0);
    }

    private const int PhonePrefixLength = 5; // "+966 "
}
