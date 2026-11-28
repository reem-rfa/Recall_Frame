namespace RecallFrame.WinForms.Forms.Content
{
    partial class AiDescriptionForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // تصميم فقط (لا منطق ولا حلقات). القياسات على أساس 96 DPI وتتكبر تلقائيًا على 125% و150% و200%.
        // الألوان: نص غامق (31,42,56)، نص عادي (51,65,85)، رمادي (110,128,149)، حدود (216,224,235)،
        // خلفية فاتحة (247,249,252)، أزرق (69,112,188)، لمسة بنفسجية للذكاء الاصطناعي (104,81,180).
        private void InitializeComponent()
        {
            layoutMain = new TableLayoutPanel();
            layoutHeader = new TableLayoutPanel();
            btnBack = new Button();
            lblHeading = new Label();
            lblSubtitle = new Label();
            pnlScroll = new Panel();
            layoutContent = new TableLayoutPanel();
            pnlPreviewCard = new Panel();
            pnlPreview = new Panel();
            lblImageMissing = new Label();
            picPreview = new PictureBox();
            pnlPanelCard = new Panel();
            layoutPanel = new TableLayoutPanel();
            layoutPanelHeader = new TableLayoutPanel();
            lblAiIcon = new Label();
            lblGeminiHeading = new Label();
            lblGeminiSub = new Label();
            pnlConsentBorder = new Panel();
            layoutConsent = new TableLayoutPanel();
            chkConsent = new CheckBox();
            lblConsentNote = new Label();
            btnGenerate = new Button();
            prgGenerate = new ProgressBar();
            lblGenerateNote = new Label();
            pnlSeparator = new Panel();
            lblDescriptionCaption = new Label();
            pnlEditorBorder = new Panel();
            pnlEditorInner = new Panel();
            lblPlaceholder = new Label();
            txtDescription = new TextBox();
            lblHint = new Label();
            layoutFooter = new TableLayoutPanel();
            lblStatus = new Label();
            btnSave = new Button();
            layoutMain.SuspendLayout();
            layoutHeader.SuspendLayout();
            pnlScroll.SuspendLayout();
            layoutContent.SuspendLayout();
            pnlPreviewCard.SuspendLayout();
            pnlPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            pnlPanelCard.SuspendLayout();
            layoutPanel.SuspendLayout();
            layoutPanelHeader.SuspendLayout();
            pnlConsentBorder.SuspendLayout();
            layoutConsent.SuspendLayout();
            pnlEditorBorder.SuspendLayout();
            pnlEditorInner.SuspendLayout();
            layoutFooter.SuspendLayout();
            SuspendLayout();
            // 
            // layoutMain  (الرأس + منطقة المحتوى القابلة للتمرير)
            // 
            layoutMain.BackColor = Color.White;
            layoutMain.ColumnCount = 1;
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutMain.Controls.Add(layoutHeader, 0, 0);
            layoutMain.Controls.Add(pnlScroll, 0, 1);
            layoutMain.Dock = DockStyle.Fill;
            layoutMain.Location = new Point(0, 0);
            layoutMain.Margin = new Padding(0);
            layoutMain.Name = "layoutMain";
            layoutMain.Padding = new Padding(24, 20, 24, 16);
            layoutMain.RowCount = 2;
            layoutMain.RowStyles.Add(new RowStyle());
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMain.TabIndex = 0;
            // 
            // layoutHeader  (زر Back + العنوان والوصف)
            // 
            layoutHeader.AutoSize = true;
            layoutHeader.ColumnCount = 2;
            layoutHeader.ColumnStyles.Add(new ColumnStyle());
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutHeader.Controls.Add(btnBack, 0, 0);
            layoutHeader.Controls.Add(lblHeading, 1, 0);
            layoutHeader.Controls.Add(lblSubtitle, 1, 1);
            layoutHeader.Dock = DockStyle.Top;
            layoutHeader.Margin = new Padding(0, 0, 0, 14);
            layoutHeader.Name = "layoutHeader";
            layoutHeader.RowCount = 2;
            layoutHeader.RowStyles.Add(new RowStyle());
            layoutHeader.RowStyles.Add(new RowStyle());
            layoutHeader.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnBack.BackColor = Color.White;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(216, 224, 235);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 12F);
            btnBack.ForeColor = Color.FromArgb(51, 65, 85);
            btnBack.Margin = new Padding(0, 0, 14, 0);
            btnBack.MinimumSize = new Size(36, 36);
            btnBack.Name = "btnBack";
            layoutHeader.SetRowSpan(btnBack, 2);
            btnBack.Size = new Size(36, 36);
            btnBack.TabIndex = 0;
            btnBack.AccessibleName = "Back to Screenshot Details";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(31, 42, 56);
            lblHeading.Margin = new Padding(0);
            lblHeading.Name = "lblHeading";
            lblHeading.TabIndex = 1;
            lblHeading.Text = "AI Description";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(110, 128, 149);
            lblSubtitle.Margin = new Padding(0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Optionally create a searchable description with Gemini.";
            // 
            // pnlScroll  (تمرير عمودي عند الحاجة؛ الحد الأدنى للارتفاع يُضبط بالكود)
            // 
            pnlScroll.AutoScroll = true;
            pnlScroll.Controls.Add(layoutContent);
            pnlScroll.Dock = DockStyle.Fill;
            pnlScroll.Margin = new Padding(0);
            pnlScroll.Name = "pnlScroll";
            pnlScroll.TabIndex = 1;
            // 
            // layoutContent  (عمودان: الصورة | اللوحة. يتحول لعمود واحد بالكود عند العرض الضيق)
            // 
            layoutContent.ColumnCount = 2;
            layoutContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            layoutContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            layoutContent.Controls.Add(pnlPreviewCard, 0, 0);
            layoutContent.Controls.Add(pnlPanelCard, 1, 0);
            layoutContent.Dock = DockStyle.Fill;
            layoutContent.Location = new Point(0, 0);
            layoutContent.Margin = new Padding(0);
            layoutContent.Name = "layoutContent";
            layoutContent.RowCount = 2;
            layoutContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            layoutContent.TabIndex = 0;
            // 
            // pnlPreviewCard  (إطار رفيع حول معاينة الصورة)
            // 
            pnlPreviewCard.BackColor = Color.FromArgb(216, 224, 235);
            pnlPreviewCard.Controls.Add(pnlPreview);
            pnlPreviewCard.Dock = DockStyle.Fill;
            pnlPreviewCard.Margin = new Padding(0, 0, 20, 0);
            pnlPreviewCard.Name = "pnlPreviewCard";
            pnlPreviewCard.Padding = new Padding(1);
            pnlPreviewCard.TabIndex = 0;
            // 
            // pnlPreview  (lblImageMissing أولًا ليبقى فوق الصورة عند ظهوره)
            // 
            pnlPreview.BackColor = Color.FromArgb(247, 249, 252);
            pnlPreview.Controls.Add(lblImageMissing);
            pnlPreview.Controls.Add(picPreview);
            pnlPreview.Dock = DockStyle.Fill;
            pnlPreview.Location = new Point(1, 1);
            pnlPreview.Margin = new Padding(0);
            pnlPreview.Name = "pnlPreview";
            pnlPreview.TabIndex = 0;
            // 
            // lblImageMissing
            // 
            lblImageMissing.Dock = DockStyle.Fill;
            lblImageMissing.Font = new Font("Segoe UI", 10F);
            lblImageMissing.ForeColor = Color.FromArgb(110, 128, 149);
            lblImageMissing.Location = new Point(0, 0);
            lblImageMissing.Name = "lblImageMissing";
            lblImageMissing.TabIndex = 0;
            lblImageMissing.Text = "Image file not found";
            lblImageMissing.TextAlign = ContentAlignment.MiddleCenter;
            lblImageMissing.Visible = false;
            // 
            // picPreview  (Zoom: يحافظ على النسبة ولا يشوّه الصورة)
            // 
            picPreview.Dock = DockStyle.Fill;
            picPreview.Location = new Point(0, 0);
            picPreview.Name = "picPreview";
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 1;
            picPreview.TabStop = false;
            // 
            // pnlPanelCard  (بطاقة اللوحة اليمنى بإطار رفيع)
            // 
            pnlPanelCard.BackColor = Color.FromArgb(216, 224, 235);
            pnlPanelCard.Controls.Add(layoutPanel);
            pnlPanelCard.Dock = DockStyle.Fill;
            pnlPanelCard.Margin = new Padding(0);
            pnlPanelCard.Name = "pnlPanelCard";
            pnlPanelCard.Padding = new Padding(1);
            pnlPanelCard.TabIndex = 1;
            // 
            // layoutPanel  (رأس / موافقة / زر توليد / محرر الوصف / شريط الحفظ)
            // 
            layoutPanel.BackColor = Color.White;
            layoutPanel.ColumnCount = 1;
            layoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPanel.Controls.Add(layoutPanelHeader, 0, 0);
            layoutPanel.Controls.Add(pnlConsentBorder, 0, 1);
            layoutPanel.Controls.Add(btnGenerate, 0, 2);
            layoutPanel.Controls.Add(prgGenerate, 0, 3);
            layoutPanel.Controls.Add(lblGenerateNote, 0, 4);
            layoutPanel.Controls.Add(pnlSeparator, 0, 5);
            layoutPanel.Controls.Add(lblDescriptionCaption, 0, 6);
            layoutPanel.Controls.Add(pnlEditorBorder, 0, 7);
            layoutPanel.Controls.Add(lblHint, 0, 8);
            layoutPanel.Controls.Add(layoutFooter, 0, 9);
            layoutPanel.Dock = DockStyle.Fill;
            layoutPanel.Location = new Point(1, 1);
            layoutPanel.Margin = new Padding(0);
            layoutPanel.Name = "layoutPanel";
            layoutPanel.Padding = new Padding(24);
            layoutPanel.RowCount = 10;
            layoutPanel.RowStyles.Add(new RowStyle());
            layoutPanel.RowStyles.Add(new RowStyle());
            layoutPanel.RowStyles.Add(new RowStyle());
            layoutPanel.RowStyles.Add(new RowStyle());
            layoutPanel.RowStyles.Add(new RowStyle());
            layoutPanel.RowStyles.Add(new RowStyle());
            layoutPanel.RowStyles.Add(new RowStyle());
            layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPanel.RowStyles.Add(new RowStyle());
            layoutPanel.RowStyles.Add(new RowStyle());
            layoutPanel.TabIndex = 0;
            // 
            // layoutPanelHeader  (أيقونة + Gemini description + الوصف المساند)
            // 
            layoutPanelHeader.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            layoutPanelHeader.AutoSize = true;
            layoutPanelHeader.ColumnCount = 2;
            layoutPanelHeader.ColumnStyles.Add(new ColumnStyle());
            layoutPanelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPanelHeader.Controls.Add(lblAiIcon, 0, 0);
            layoutPanelHeader.Controls.Add(lblGeminiHeading, 1, 0);
            layoutPanelHeader.Controls.Add(lblGeminiSub, 1, 1);
            layoutPanelHeader.Margin = new Padding(0, 0, 0, 16);
            layoutPanelHeader.Name = "layoutPanelHeader";
            layoutPanelHeader.RowCount = 2;
            layoutPanelHeader.RowStyles.Add(new RowStyle());
            layoutPanelHeader.RowStyles.Add(new RowStyle());
            layoutPanelHeader.TabIndex = 0;
            // 
            // lblAiIcon  (مربع بنفسجي فاتح بنجمة)
            // 
            lblAiIcon.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblAiIcon.BackColor = Color.FromArgb(243, 240, 252);
            lblAiIcon.Font = new Font("Segoe UI Symbol", 13F);
            lblAiIcon.ForeColor = Color.FromArgb(104, 81, 180);
            lblAiIcon.Margin = new Padding(0, 0, 14, 0);
            lblAiIcon.Name = "lblAiIcon";
            layoutPanelHeader.SetRowSpan(lblAiIcon, 2);
            lblAiIcon.Size = new Size(40, 40);
            lblAiIcon.TabIndex = 0;
            lblAiIcon.Text = "✦";
            lblAiIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGeminiHeading
            // 
            lblGeminiHeading.AutoSize = true;
            lblGeminiHeading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGeminiHeading.ForeColor = Color.FromArgb(31, 42, 56);
            lblGeminiHeading.Margin = new Padding(0);
            lblGeminiHeading.Name = "lblGeminiHeading";
            lblGeminiHeading.TabIndex = 1;
            lblGeminiHeading.Text = "Gemini description";
            // 
            // lblGeminiSub  (يلتف داخل العرض المتاح؛ MaximumSize يُضبط بالكود)
            // 
            lblGeminiSub.AutoSize = true;
            lblGeminiSub.Font = new Font("Segoe UI", 9F);
            lblGeminiSub.ForeColor = Color.FromArgb(110, 128, 149);
            lblGeminiSub.Margin = new Padding(0, 2, 0, 0);
            lblGeminiSub.Name = "lblGeminiSub";
            lblGeminiSub.TabIndex = 2;
            lblGeminiSub.Text = "Descriptions can improve searches for visual details that OCR misses.";
            // 
            // pnlConsentBorder  (إطار رفيع حول قسم الموافقة)
            // 
            pnlConsentBorder.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlConsentBorder.AutoSize = true;
            pnlConsentBorder.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlConsentBorder.BackColor = Color.FromArgb(216, 224, 235);
            pnlConsentBorder.Controls.Add(layoutConsent);
            pnlConsentBorder.Margin = new Padding(0, 0, 0, 14);
            pnlConsentBorder.Name = "pnlConsentBorder";
            pnlConsentBorder.Padding = new Padding(1);
            pnlConsentBorder.TabIndex = 1;
            // 
            // layoutConsent
            // 
            layoutConsent.AutoSize = true;
            layoutConsent.BackColor = Color.FromArgb(247, 249, 252);
            layoutConsent.ColumnCount = 1;
            layoutConsent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutConsent.Controls.Add(chkConsent, 0, 0);
            layoutConsent.Controls.Add(lblConsentNote, 0, 1);
            layoutConsent.Dock = DockStyle.Top;
            layoutConsent.Location = new Point(1, 1);
            layoutConsent.Margin = new Padding(0);
            layoutConsent.Name = "layoutConsent";
            layoutConsent.Padding = new Padding(14);
            layoutConsent.RowCount = 2;
            layoutConsent.RowStyles.Add(new RowStyle());
            layoutConsent.RowStyles.Add(new RowStyle());
            layoutConsent.TabIndex = 0;
            // 
            // chkConsent  (غير مفعّل افتراضيًا، ولا يرسل شيئًا بمجرد تحديده)
            // 
            chkConsent.AutoSize = true;
            chkConsent.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkConsent.ForeColor = Color.FromArgb(31, 42, 56);
            chkConsent.Margin = new Padding(0, 0, 0, 4);
            chkConsent.Name = "chkConsent";
            chkConsent.TabIndex = 0;
            chkConsent.Text = "I approve sending this screenshot to Gemini";
            chkConsent.UseVisualStyleBackColor = true;
            chkConsent.CheckedChanged += chkConsent_CheckedChanged;
            // 
            // lblConsentNote
            // 
            lblConsentNote.AutoSize = true;
            lblConsentNote.Font = new Font("Segoe UI", 9F);
            lblConsentNote.ForeColor = Color.FromArgb(110, 128, 149);
            lblConsentNote.Margin = new Padding(22, 0, 0, 0);
            lblConsentNote.Name = "lblConsentNote";
            lblConsentNote.TabIndex = 1;
            lblConsentNote.Text = "The image will leave this device for processing. This is optional and only happens when you click Generate.";
            // 
            // btnGenerate  (أزرق فاتح؛ لا يُفعَّل إلا بعد الموافقة)
            // 
            btnGenerate.Anchor = AnchorStyles.Left;
            btnGenerate.AutoSize = true;
            btnGenerate.BackColor = Color.FromArgb(170, 187, 225);
            btnGenerate.Enabled = false;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Margin = new Padding(0, 0, 0, 6);
            btnGenerate.MinimumSize = new Size(190, 40);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.TabIndex = 2;
            btnGenerate.Text = "✦  Generate description";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // prgGenerate  (شريط متحرك أثناء التوليد فقط)
            // 
            prgGenerate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            prgGenerate.Margin = new Padding(0, 0, 0, 6);
            prgGenerate.MarqueeAnimationSpeed = 30;
            prgGenerate.Name = "prgGenerate";
            prgGenerate.Size = new Size(100, 5);
            prgGenerate.Style = ProgressBarStyle.Marquee;
            prgGenerate.TabIndex = 3;
            prgGenerate.Visible = false;
            // 
            // lblGenerateNote  (يشرح لماذا الزر معطّل، مثل: Gemini غير مهيّأ)
            // 
            lblGenerateNote.AutoSize = true;
            lblGenerateNote.Font = new Font("Segoe UI", 9F);
            lblGenerateNote.ForeColor = Color.FromArgb(110, 128, 149);
            lblGenerateNote.Margin = new Padding(0);
            lblGenerateNote.Name = "lblGenerateNote";
            lblGenerateNote.TabIndex = 4;
            // 
            // pnlSeparator
            // 
            pnlSeparator.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlSeparator.BackColor = Color.FromArgb(225, 231, 239);
            pnlSeparator.Margin = new Padding(0, 10, 0, 14);
            pnlSeparator.MinimumSize = new Size(0, 1);
            pnlSeparator.Name = "pnlSeparator";
            pnlSeparator.Size = new Size(100, 1);
            pnlSeparator.TabIndex = 5;
            // 
            // lblDescriptionCaption
            // 
            lblDescriptionCaption.AutoSize = true;
            lblDescriptionCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDescriptionCaption.ForeColor = Color.FromArgb(51, 65, 85);
            lblDescriptionCaption.Margin = new Padding(0, 0, 0, 6);
            lblDescriptionCaption.Name = "lblDescriptionCaption";
            lblDescriptionCaption.TabIndex = 6;
            lblDescriptionCaption.Text = "Description";
            // 
            // pnlEditorBorder  (إطار رفيع حول محرر الوصف؛ يتمدد مع ارتفاع اللوحة)
            // 
            pnlEditorBorder.BackColor = Color.FromArgb(216, 224, 235);
            pnlEditorBorder.Controls.Add(pnlEditorInner);
            pnlEditorBorder.Dock = DockStyle.Fill;
            pnlEditorBorder.Margin = new Padding(0, 0, 0, 6);
            pnlEditorBorder.MinimumSize = new Size(0, 120);
            pnlEditorBorder.Name = "pnlEditorBorder";
            pnlEditorBorder.Padding = new Padding(1);
            pnlEditorBorder.TabIndex = 7;
            // 
            // pnlEditorInner  (lblPlaceholder أولًا ليبقى فوق مربع النص عندما يكون فاضيًا)
            // 
            pnlEditorInner.BackColor = Color.White;
            pnlEditorInner.Controls.Add(lblPlaceholder);
            pnlEditorInner.Controls.Add(txtDescription);
            pnlEditorInner.Dock = DockStyle.Fill;
            pnlEditorInner.Location = new Point(1, 1);
            pnlEditorInner.Name = "pnlEditorInner";
            pnlEditorInner.Padding = new Padding(10);
            pnlEditorInner.TabIndex = 0;
            // 
            // lblPlaceholder  (TextBox متعدد الأسطر لا يدعم PlaceholderText، فنستخدم تسمية فوقه)
            // 
            lblPlaceholder.AutoSize = true;
            lblPlaceholder.BackColor = Color.White;
            lblPlaceholder.Cursor = Cursors.IBeam;
            lblPlaceholder.Font = new Font("Segoe UI", 10F);
            lblPlaceholder.ForeColor = Color.FromArgb(150, 163, 180);
            lblPlaceholder.Location = new Point(10, 10);
            lblPlaceholder.Margin = new Padding(0);
            lblPlaceholder.Name = "lblPlaceholder";
            lblPlaceholder.TabIndex = 0;
            lblPlaceholder.Text = "No AI description yet. Approve and generate, or type your own description.";
            lblPlaceholder.Click += lblPlaceholder_Click;
            // 
            // txtDescription  (متعدد الأسطر، تمرير عمودي، يدعم العربية والإنجليزية)
            // 
            txtDescription.AcceptsReturn = true;
            txtDescription.BorderStyle = BorderStyle.None;
            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.ForeColor = Color.FromArgb(51, 65, 85);
            txtDescription.Location = new Point(10, 10);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.TabIndex = 1;
            txtDescription.WordWrap = true;
            txtDescription.TextChanged += txtDescription_TextChanged;
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 9F);
            lblHint.ForeColor = Color.FromArgb(110, 128, 149);
            lblHint.Margin = new Padding(0, 0, 0, 10);
            lblHint.Name = "lblHint";
            lblHint.TabIndex = 8;
            lblHint.Text = "You can also write this manually.";
            // 
            // layoutFooter  (رسالة الحالة + زر Save description)
            // 
            layoutFooter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            layoutFooter.AutoSize = true;
            layoutFooter.ColumnCount = 2;
            layoutFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutFooter.ColumnStyles.Add(new ColumnStyle());
            layoutFooter.Controls.Add(lblStatus, 0, 0);
            layoutFooter.Controls.Add(btnSave, 1, 0);
            layoutFooter.Margin = new Padding(0);
            layoutFooter.Name = "layoutFooter";
            layoutFooter.RowCount = 1;
            layoutFooter.RowStyles.Add(new RowStyle());
            layoutFooter.TabIndex = 9;
            // 
            // lblStatus  (نجاح/خطأ/تغييرات غير محفوظة؛ اللون يتغير بالكود)
            // 
            lblStatus.AutoEllipsis = true;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(110, 128, 149);
            lblStatus.Margin = new Padding(0, 0, 12, 0);
            lblStatus.MinimumSize = new Size(0, 40);
            lblStatus.Name = "lblStatus";
            lblStatus.TabIndex = 0;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSave
            // 
            btnSave.AutoSize = true;
            btnSave.BackColor = Color.FromArgb(69, 112, 188);
            btnSave.Enabled = false;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Margin = new Padding(0);
            btnSave.MinimumSize = new Size(140, 36);
            btnSave.Name = "btnSave";
            btnSave.TabIndex = 1;
            btnSave.Text = "Save description";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // AiDescriptionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1100, 640);
            Controls.Add(layoutMain);
            Name = "AiDescriptionForm";
            Text = "AI Description";
            Load += AiDescriptionForm_Load;
            layoutMain.ResumeLayout(false);
            layoutMain.PerformLayout();
            layoutHeader.ResumeLayout(false);
            layoutHeader.PerformLayout();
            pnlScroll.ResumeLayout(false);
            layoutContent.ResumeLayout(false);
            pnlPreviewCard.ResumeLayout(false);
            pnlPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            pnlPanelCard.ResumeLayout(false);
            layoutPanel.ResumeLayout(false);
            layoutPanel.PerformLayout();
            layoutPanelHeader.ResumeLayout(false);
            layoutPanelHeader.PerformLayout();
            pnlConsentBorder.ResumeLayout(false);
            pnlConsentBorder.PerformLayout();
            layoutConsent.ResumeLayout(false);
            layoutConsent.PerformLayout();
            pnlEditorBorder.ResumeLayout(false);
            pnlEditorInner.ResumeLayout(false);
            pnlEditorInner.PerformLayout();
            layoutFooter.ResumeLayout(false);
            layoutFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layoutMain;
        private TableLayoutPanel layoutHeader;
        private Button btnBack;
        private Label lblHeading;
        private Label lblSubtitle;
        private Panel pnlScroll;
        private TableLayoutPanel layoutContent;
        private Panel pnlPreviewCard;
        private Panel pnlPreview;
        private Label lblImageMissing;
        private PictureBox picPreview;
        private Panel pnlPanelCard;
        private TableLayoutPanel layoutPanel;
        private TableLayoutPanel layoutPanelHeader;
        private Label lblAiIcon;
        private Label lblGeminiHeading;
        private Label lblGeminiSub;
        private Panel pnlConsentBorder;
        private TableLayoutPanel layoutConsent;
        private CheckBox chkConsent;
        private Label lblConsentNote;
        private Button btnGenerate;
        private ProgressBar prgGenerate;
        private Label lblGenerateNote;
        private Panel pnlSeparator;
        private Label lblDescriptionCaption;
        private Panel pnlEditorBorder;
        private Panel pnlEditorInner;
        private Label lblPlaceholder;
        private TextBox txtDescription;
        private Label lblHint;
        private TableLayoutPanel layoutFooter;
        private Label lblStatus;
        private Button btnSave;
    }
}
