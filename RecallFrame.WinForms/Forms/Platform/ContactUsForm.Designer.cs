#nullable disable

namespace RecallFrame.WinForms.Forms.Platform
{
    partial class ContactUsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel viewportPanel;
        private TableLayoutPanel pagePanel;
        private Label workspaceLabel;
        private Label titleLabel;
        private Label subtitleLabel;

        // Message card
        private TableLayoutPanel formCard;
        private Label formSectionLabel;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPhone;
        private MaskedTextBox mtbPhone;
        private Label lblPriority;
        private ComboBox cmbPriority;
        private Label lblMessageType;
        private FlowLayoutPanel messageTypePanel;
        private RadioButton rdoBugReport;
        private RadioButton rdoFeatureRequest;
        private RadioButton rdoOcrAiIssue;
        private RadioButton rdoGeneralQuestion;
        private Label lblIssueDate;
        private FlowLayoutPanel issueDatePanel;
        private DateTimePicker dtpIssueDate;
        private Label lblIssueDateEcho;
        private Label lblSubject;
        private TextBox txtSubject;
        private Label lblMessage;
        private Label lblCharCounter;
        private TextBox txtMessage;
        private CheckBox chkConsent;
        private TableLayoutPanel actionsRow;
        private LinkLabel lnkClear;
        private Label lblStatus;
        private Button btnSend;

        private ErrorProvider errorProvider;
        private ToolTip toolTip;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            viewportPanel = new Panel();
            pagePanel = new TableLayoutPanel();
            workspaceLabel = new Label();
            titleLabel = new Label();
            subtitleLabel = new Label();
            formCard = new TableLayoutPanel();
            formSectionLabel = new Label();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhone = new Label();
            mtbPhone = new MaskedTextBox();
            lblPriority = new Label();
            cmbPriority = new ComboBox();
            lblMessageType = new Label();
            messageTypePanel = new FlowLayoutPanel();
            rdoBugReport = new RadioButton();
            rdoFeatureRequest = new RadioButton();
            rdoOcrAiIssue = new RadioButton();
            rdoGeneralQuestion = new RadioButton();
            lblIssueDate = new Label();
            issueDatePanel = new FlowLayoutPanel();
            dtpIssueDate = new DateTimePicker();
            lblIssueDateEcho = new Label();
            lblSubject = new Label();
            txtSubject = new TextBox();
            lblMessage = new Label();
            lblCharCounter = new Label();
            txtMessage = new TextBox();
            chkConsent = new CheckBox();
            actionsRow = new TableLayoutPanel();
            lnkClear = new LinkLabel();
            lblStatus = new Label();
            btnSend = new Button();
            errorProvider = new ErrorProvider(components);
            toolTip = new ToolTip(components);

            viewportPanel.SuspendLayout();
            pagePanel.SuspendLayout();
            formCard.SuspendLayout();
            messageTypePanel.SuspendLayout();
            issueDatePanel.SuspendLayout();
            actionsRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();

            // ---------------------------------------------------------------
            // Page shell (scrollable, same palette as Screenshot Sources)
            // ---------------------------------------------------------------
            viewportPanel.Name = "viewportPanel";
            viewportPanel.Dock = DockStyle.Fill;
            viewportPanel.AutoScroll = true;
            viewportPanel.BackColor = Color.FromArgb(247, 249, 248);
            viewportPanel.Controls.Add(pagePanel);

            pagePanel.Name = "pagePanel";
            pagePanel.Dock = DockStyle.Top;
            pagePanel.AutoSize = true;
            pagePanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pagePanel.BackColor = Color.FromArgb(247, 249, 248);
            pagePanel.ColumnCount = 1;
            pagePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pagePanel.Padding = new Padding(44, 26, 44, 30);
            pagePanel.Controls.Add(workspaceLabel, 0, 0);
            pagePanel.Controls.Add(titleLabel, 0, 1);
            pagePanel.Controls.Add(subtitleLabel, 0, 2);
            pagePanel.Controls.Add(formCard, 0, 3);

            workspaceLabel.Name = "workspaceLabel";
            workspaceLabel.AutoSize = true;
            workspaceLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            workspaceLabel.ForeColor = Color.FromArgb(65, 126, 104);
            workspaceLabel.Margin = new Padding(2, 0, 0, 2);
            workspaceLabel.Text = "HELP & SUPPORT";
            workspaceLabel.UseMnemonic = false;

            titleLabel.Name = "titleLabel";
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(30, 42, 37);
            titleLabel.Margin = new Padding(0);
            titleLabel.Text = "Contact Us";

            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.AutoSize = true;
            subtitleLabel.Font = new Font("Segoe UI", 10F);
            subtitleLabel.ForeColor = Color.FromArgb(98, 112, 122);
            subtitleLabel.Margin = new Padding(2, 2, 0, 18);
            subtitleLabel.Text = "Report a problem, suggest a feature, or ask a question. Messages are saved in your local SQL Server library.";

            // ---------------------------------------------------------------
            // Message card: two columns of fields
            // ---------------------------------------------------------------
            formCard.Name = "formCard";
            formCard.Dock = DockStyle.Fill;
            formCard.AutoSize = true;
            formCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            formCard.BackColor = Color.White;
            formCard.BorderStyle = BorderStyle.FixedSingle;
            formCard.Margin = new Padding(0);
            formCard.Padding = new Padding(24, 18, 24, 18);
            formCard.ColumnCount = 2;
            formCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            formCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            formCard.Controls.Add(formSectionLabel, 0, 0);
            formCard.SetColumnSpan(formSectionLabel, 2);
            formCard.Controls.Add(lblFullName, 0, 1);
            formCard.Controls.Add(lblEmail, 1, 1);
            formCard.Controls.Add(txtFullName, 0, 2);
            formCard.Controls.Add(txtEmail, 1, 2);
            formCard.Controls.Add(lblPhone, 0, 3);
            formCard.Controls.Add(lblPriority, 1, 3);
            formCard.Controls.Add(mtbPhone, 0, 4);
            formCard.Controls.Add(cmbPriority, 1, 4);
            formCard.Controls.Add(lblMessageType, 0, 5);
            formCard.SetColumnSpan(lblMessageType, 2);
            formCard.Controls.Add(messageTypePanel, 0, 6);
            formCard.SetColumnSpan(messageTypePanel, 2);
            formCard.Controls.Add(lblIssueDate, 0, 7);
            formCard.SetColumnSpan(lblIssueDate, 2);
            formCard.Controls.Add(issueDatePanel, 0, 8);
            formCard.SetColumnSpan(issueDatePanel, 2);
            formCard.Controls.Add(lblSubject, 0, 9);
            formCard.SetColumnSpan(lblSubject, 2);
            formCard.Controls.Add(txtSubject, 0, 10);
            formCard.SetColumnSpan(txtSubject, 2);
            formCard.Controls.Add(lblMessage, 0, 11);
            formCard.Controls.Add(lblCharCounter, 1, 11);
            formCard.Controls.Add(txtMessage, 0, 12);
            formCard.SetColumnSpan(txtMessage, 2);
            formCard.Controls.Add(chkConsent, 0, 13);
            formCard.SetColumnSpan(chkConsent, 2);
            formCard.Controls.Add(actionsRow, 0, 14);
            formCard.SetColumnSpan(actionsRow, 2);

            formSectionLabel.Name = "formSectionLabel";
            formSectionLabel.AutoSize = true;
            formSectionLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            formSectionLabel.ForeColor = Color.FromArgb(29, 43, 58);
            formSectionLabel.Margin = new Padding(0, 0, 0, 10);
            formSectionLabel.Text = "Send a message";

            ConfigureFieldLabel(lblFullName, "Full name *");
            ConfigureFieldLabel(lblEmail, "Email *");
            ConfigureFieldLabel(lblPhone, "Mobile number *");
            ConfigureFieldLabel(lblPriority, "Priority");
            ConfigureFieldLabel(lblMessageType, "Message type *");
            ConfigureFieldLabel(lblIssueDate, "When did the issue happen?");
            ConfigureFieldLabel(lblSubject, "Subject *");
            ConfigureFieldLabel(lblMessage, "Message *");

            // Full name: letters (Arabic/English) and spaces only.
            txtFullName.Name = "txtFullName";
            txtFullName.Dock = DockStyle.Fill;
            txtFullName.Margin = new Padding(0, 0, 28, 12);
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.BackColor = Color.FromArgb(250, 251, 253);
            txtFullName.Font = new Font("Segoe UI", 10F);
            txtFullName.MaxLength = 100;
            txtFullName.PlaceholderText = "e.g. Sara Ahmed";
            txtFullName.TabIndex = 0;

            txtEmail.Name = "txtEmail";
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Margin = new Padding(0, 0, 28, 12);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.BackColor = Color.FromArgb(250, 251, 253);
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.MaxLength = 254;
            txtEmail.PlaceholderText = "name@example.com";
            txtEmail.TabIndex = 1;

            // Saudi mobile: +966 5X XXX XXXX
            mtbPhone.Name = "mtbPhone";
            mtbPhone.Dock = DockStyle.Fill;
            mtbPhone.Margin = new Padding(0, 0, 28, 12);
            mtbPhone.BorderStyle = BorderStyle.FixedSingle;
            mtbPhone.BackColor = Color.FromArgb(250, 251, 253);
            mtbPhone.Font = new Font("Segoe UI", 10F);
            mtbPhone.Mask = "+\\966 00 000 0000";
            mtbPhone.PromptChar = '_';
            mtbPhone.TextMaskFormat = MaskFormat.IncludeLiterals;
            mtbPhone.TabIndex = 2;

            cmbPriority.Name = "cmbPriority";
            cmbPriority.Dock = DockStyle.Fill;
            cmbPriority.Margin = new Padding(0, 0, 28, 12);
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.FlatStyle = FlatStyle.Flat;
            cmbPriority.Font = new Font("Segoe UI", 10F);
            cmbPriority.Items.AddRange(new object[] { "Low", "Normal", "High" });
            cmbPriority.TabIndex = 3;

            // Message type: exactly one RadioButton must be chosen.
            messageTypePanel.Name = "messageTypePanel";
            messageTypePanel.AutoSize = true;
            messageTypePanel.Dock = DockStyle.Fill;
            messageTypePanel.Margin = new Padding(0, 0, 28, 10);
            messageTypePanel.BackColor = Color.Transparent;
            messageTypePanel.WrapContents = true;
            messageTypePanel.TabIndex = 4;
            messageTypePanel.Controls.Add(rdoBugReport);
            messageTypePanel.Controls.Add(rdoFeatureRequest);
            messageTypePanel.Controls.Add(rdoOcrAiIssue);
            messageTypePanel.Controls.Add(rdoGeneralQuestion);
            ConfigureTypeOption(rdoBugReport, "rdoBugReport", "Bug Report");
            ConfigureTypeOption(rdoFeatureRequest, "rdoFeatureRequest", "Feature Request");
            ConfigureTypeOption(rdoOcrAiIssue, "rdoOcrAiIssue", "OCR/AI Issue");
            ConfigureTypeOption(rdoGeneralQuestion, "rdoGeneralQuestion", "General Question");

            // Issue date: enabled for Bug Report and OCR/AI Issue only.
            issueDatePanel.Name = "issueDatePanel";
            issueDatePanel.AutoSize = true;
            issueDatePanel.Dock = DockStyle.Fill;
            issueDatePanel.Margin = new Padding(0, 0, 0, 12);
            issueDatePanel.BackColor = Color.Transparent;
            issueDatePanel.WrapContents = false;
            issueDatePanel.Controls.Add(dtpIssueDate);
            issueDatePanel.Controls.Add(lblIssueDateEcho);

            dtpIssueDate.Name = "dtpIssueDate";
            dtpIssueDate.Format = DateTimePickerFormat.Custom;
            dtpIssueDate.CustomFormat = "yyyy-MM-dd";
            dtpIssueDate.Font = new Font("Segoe UI", 10F);
            dtpIssueDate.Margin = new Padding(0, 0, 10, 0);
            dtpIssueDate.Size = new Size(170, 25);
            dtpIssueDate.Enabled = false;
            dtpIssueDate.TabIndex = 5;

            lblIssueDateEcho.Name = "lblIssueDateEcho";
            lblIssueDateEcho.AutoSize = true;
            lblIssueDateEcho.Anchor = AnchorStyles.Left;
            lblIssueDateEcho.Font = new Font("Segoe UI", 9F);
            lblIssueDateEcho.ForeColor = Color.FromArgb(98, 112, 122);
            lblIssueDateEcho.Margin = new Padding(0, 4, 0, 0);
            lblIssueDateEcho.Text = "Only for Bug Report and OCR/AI Issue";

            txtSubject.Name = "txtSubject";
            txtSubject.Dock = DockStyle.Fill;
            txtSubject.Margin = new Padding(0, 0, 28, 12);
            txtSubject.BorderStyle = BorderStyle.FixedSingle;
            txtSubject.BackColor = Color.FromArgb(250, 251, 253);
            txtSubject.Font = new Font("Segoe UI", 10F);
            txtSubject.MaxLength = 150;
            txtSubject.PlaceholderText = "Short summary (5–150 characters)";
            txtSubject.TabIndex = 6;

            lblCharCounter.Name = "lblCharCounter";
            lblCharCounter.AutoSize = true;
            lblCharCounter.Anchor = AnchorStyles.Right;
            lblCharCounter.Font = new Font("Segoe UI", 9F);
            lblCharCounter.ForeColor = Color.FromArgb(98, 112, 122);
            lblCharCounter.Margin = new Padding(0, 0, 28, 4);
            lblCharCounter.Text = "0 / 2000";

            txtMessage.Name = "txtMessage";
            txtMessage.Dock = DockStyle.Fill;
            txtMessage.Margin = new Padding(0, 0, 28, 12);
            txtMessage.BorderStyle = BorderStyle.FixedSingle;
            txtMessage.BackColor = Color.FromArgb(250, 251, 253);
            txtMessage.Font = new Font("Segoe UI", 10F);
            txtMessage.Multiline = true;
            txtMessage.ScrollBars = ScrollBars.Vertical;
            txtMessage.AcceptsReturn = true;
            txtMessage.MaxLength = 2000;
            txtMessage.MinimumSize = new Size(0, 130);
            txtMessage.Size = new Size(400, 130);
            txtMessage.PlaceholderText = "Describe the problem or idea (at least 20 characters).";
            txtMessage.TabIndex = 7;

            chkConsent.Name = "chkConsent";
            chkConsent.AutoSize = true;
            chkConsent.Font = new Font("Segoe UI", 9.5F);
            chkConsent.ForeColor = Color.FromArgb(44, 50, 54);
            chkConsent.Margin = new Padding(0, 0, 0, 14);
            chkConsent.Text = "I agree to save my details for follow-up";
            chkConsent.TabIndex = 8;

            // Actions: Clear link (left) · status (fill) · Send (right)
            actionsRow.Name = "actionsRow";
            actionsRow.AutoSize = true;
            actionsRow.Dock = DockStyle.Fill;
            actionsRow.Margin = new Padding(0);
            actionsRow.BackColor = Color.Transparent;
            actionsRow.ColumnCount = 3;
            actionsRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            actionsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            actionsRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            actionsRow.Controls.Add(lnkClear, 0, 0);
            actionsRow.Controls.Add(lblStatus, 1, 0);
            actionsRow.Controls.Add(btnSend, 2, 0);

            lnkClear.Name = "lnkClear";
            lnkClear.AutoSize = true;
            lnkClear.Anchor = AnchorStyles.Left;
            lnkClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lnkClear.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkClear.Margin = new Padding(0, 0, 18, 0);
            lnkClear.Text = "Clear form";
            lnkClear.TabIndex = 10;

            lblStatus.Name = "lblStatus";
            lblStatus.AutoSize = true;
            lblStatus.Anchor = AnchorStyles.Left;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(98, 112, 122);
            lblStatus.Margin = new Padding(0);
            lblStatus.Text = "Fields marked * are required.";

            btnSend.Name = "btnSend";
            btnSend.Size = new Size(140, 38);
            btnSend.Margin = new Padding(0, 0, 28, 0);
            btnSend.BackColor = Color.FromArgb(59, 80, 232);
            btnSend.ForeColor = Color.White;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSend.Text = "Send message";
            btnSend.Enabled = false;
            btnSend.TabIndex = 9;

            errorProvider.ContainerControl = this;
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            // ---------------------------------------------------------------
            // Form
            // ---------------------------------------------------------------
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            BackColor = Color.FromArgb(247, 249, 248);
            ClientSize = new Size(1060, 860);
            Controls.Add(viewportPanel);
            Font = new Font("Segoe UI", 9.5F);
            Name = "ContactUsForm";
            Text = "Contact Us";

            viewportPanel.ResumeLayout(false);
            viewportPanel.PerformLayout();
            pagePanel.ResumeLayout(false);
            pagePanel.PerformLayout();
            formCard.ResumeLayout(false);
            formCard.PerformLayout();
            messageTypePanel.ResumeLayout(false);
            messageTypePanel.PerformLayout();
            issueDatePanel.ResumeLayout(false);
            issueDatePanel.PerformLayout();
            actionsRow.ResumeLayout(false);
            actionsRow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureFieldLabel(Label label, string text)
        {
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(44, 50, 54);
            label.Margin = new Padding(0, 0, 0, 5);
            label.Text = text;
        }

        private static void ConfigureTypeOption(RadioButton option, string name, string text)
        {
            option.Name = name;
            option.AutoSize = true;
            option.Font = new Font("Segoe UI", 9.5F);
            option.ForeColor = Color.FromArgb(44, 50, 54);
            option.Margin = new Padding(0, 2, 22, 2);
            option.Text = text;
        }
    }
}
