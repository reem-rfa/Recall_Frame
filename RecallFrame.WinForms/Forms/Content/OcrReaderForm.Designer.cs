namespace RecallFrame.WinForms.Forms.Content
{
    partial class OcrReaderForm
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

        // تصميم فقط: لا بيانات ولا OCR ولا أحداث هنا. القياسات على أساس 96 DPI وتتكبر تلقائيًا.
        // الألوان والخطوط من ScreenshotDetailsForm: نص غامق (31,42,56)، نص عادي (51,65,85)،
        // رمادي (110,128,149)، حدود (216,224,235)، خلفية فاتحة (247,249,252)، أزرق (69,112,188).
        private void InitializeComponent()
        {
            layoutMain = new TableLayoutPanel();
            layoutHeader = new TableLayoutPanel();
            btnBack = new Button();
            lblHeading = new Label();
            lblSubtitle = new Label();
            layoutInfo = new TableLayoutPanel();
            lblFileNameCaption = new Label();
            lblOcrStatusCaption = new Label();
            lblLanguageCaption = new Label();
            lblConfidenceCaption = new Label();
            lblFileName = new Label();
            lblOcrStatus = new Label();
            lblLanguage = new Label();
            lblConfidence = new Label();
            layoutContent = new TableLayoutPanel();
            pnlOriginalCard = new Panel();
            layoutOriginal = new TableLayoutPanel();
            lblOriginalHeading = new Label();
            pnlImage = new Panel();
            lblImageMissing = new Label();
            picOriginal = new PictureBox();
            pnlTextCard = new Panel();
            layoutText = new TableLayoutPanel();
            layoutTextHeader = new TableLayoutPanel();
            lblTextHeading = new Label();
            btnCopyText = new Button();
            btnRerunOcr = new Button();
            pnlTextHost = new Panel();
            lblEmptyState = new Label();
            txtExtractedText = new TextBox();
            layoutStatus = new TableLayoutPanel();
            prgLoading = new ProgressBar();
            lblStatusMessage = new Label();
            lblCharCount = new Label();
            layoutMain.SuspendLayout();
            layoutHeader.SuspendLayout();
            layoutInfo.SuspendLayout();
            layoutContent.SuspendLayout();
            pnlOriginalCard.SuspendLayout();
            layoutOriginal.SuspendLayout();
            pnlImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picOriginal).BeginInit();
            pnlTextCard.SuspendLayout();
            layoutText.SuspendLayout();
            layoutTextHeader.SuspendLayout();
            pnlTextHost.SuspendLayout();
            layoutStatus.SuspendLayout();
            SuspendLayout();
            // 
            // layoutMain  (الرأس / شريط المعلومات / المحتوى / شريط الحالة)
            // 
            layoutMain.BackColor = Color.White;
            layoutMain.ColumnCount = 1;
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutMain.Controls.Add(layoutHeader, 0, 0);
            layoutMain.Controls.Add(layoutInfo, 0, 1);
            layoutMain.Controls.Add(layoutContent, 0, 2);
            layoutMain.Controls.Add(layoutStatus, 0, 3);
            layoutMain.Dock = DockStyle.Fill;
            layoutMain.Location = new Point(0, 0);
            layoutMain.Margin = new Padding(0);
            layoutMain.Name = "layoutMain";
            layoutMain.Padding = new Padding(24, 20, 24, 20);
            layoutMain.RowCount = 4;
            layoutMain.RowStyles.Add(new RowStyle());
            layoutMain.RowStyles.Add(new RowStyle());
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMain.RowStyles.Add(new RowStyle());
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
            // btnBack  (شكل فقط ومعطّل لين يتوفر "رجوع" بالتنقل)
            // 
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnBack.BackColor = Color.White;
            btnBack.Enabled = false;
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
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(31, 42, 56);
            lblHeading.Margin = new Padding(0);
            lblHeading.Name = "lblHeading";
            lblHeading.TabIndex = 1;
            lblHeading.Text = "OCR Reader";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(110, 128, 149);
            lblSubtitle.Margin = new Padding(0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Review, copy, or re-run the text extracted from this screenshot.";
            // 
            // layoutInfo  (اسم الملف | حالة OCR | اللغة | الثقة)
            // 
            layoutInfo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            layoutInfo.AutoSize = true;
            layoutInfo.BackColor = Color.FromArgb(247, 249, 252);
            layoutInfo.ColumnCount = 4;
            layoutInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            layoutInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            layoutInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            layoutInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            layoutInfo.Controls.Add(lblFileNameCaption, 0, 0);
            layoutInfo.Controls.Add(lblOcrStatusCaption, 1, 0);
            layoutInfo.Controls.Add(lblLanguageCaption, 2, 0);
            layoutInfo.Controls.Add(lblConfidenceCaption, 3, 0);
            layoutInfo.Controls.Add(lblFileName, 0, 1);
            layoutInfo.Controls.Add(lblOcrStatus, 1, 1);
            layoutInfo.Controls.Add(lblLanguage, 2, 1);
            layoutInfo.Controls.Add(lblConfidence, 3, 1);
            layoutInfo.Margin = new Padding(0, 0, 0, 16);
            layoutInfo.Name = "layoutInfo";
            layoutInfo.Padding = new Padding(16, 12, 16, 12);
            layoutInfo.RowCount = 2;
            layoutInfo.RowStyles.Add(new RowStyle());
            layoutInfo.RowStyles.Add(new RowStyle());
            layoutInfo.TabIndex = 1;
            // 
            // أسماء الحقول (رمادي صغير)
            // 
            lblFileNameCaption.AutoSize = true;
            lblFileNameCaption.Font = new Font("Segoe UI", 8.5F);
            lblFileNameCaption.ForeColor = Color.FromArgb(110, 128, 149);
            lblFileNameCaption.Margin = new Padding(0, 0, 0, 3);
            lblFileNameCaption.Name = "lblFileNameCaption";
            lblFileNameCaption.TabIndex = 0;
            lblFileNameCaption.Text = "File name";
            lblOcrStatusCaption.AutoSize = true;
            lblOcrStatusCaption.Font = new Font("Segoe UI", 8.5F);
            lblOcrStatusCaption.ForeColor = Color.FromArgb(110, 128, 149);
            lblOcrStatusCaption.Margin = new Padding(0, 0, 0, 3);
            lblOcrStatusCaption.Name = "lblOcrStatusCaption";
            lblOcrStatusCaption.TabIndex = 1;
            lblOcrStatusCaption.Text = "OCR status";
            lblLanguageCaption.AutoSize = true;
            lblLanguageCaption.Font = new Font("Segoe UI", 8.5F);
            lblLanguageCaption.ForeColor = Color.FromArgb(110, 128, 149);
            lblLanguageCaption.Margin = new Padding(0, 0, 0, 3);
            lblLanguageCaption.Name = "lblLanguageCaption";
            lblLanguageCaption.TabIndex = 2;
            lblLanguageCaption.Text = "Language";
            lblConfidenceCaption.AutoSize = true;
            lblConfidenceCaption.Font = new Font("Segoe UI", 8.5F);
            lblConfidenceCaption.ForeColor = Color.FromArgb(110, 128, 149);
            lblConfidenceCaption.Margin = new Padding(0, 0, 0, 3);
            lblConfidenceCaption.Name = "lblConfidenceCaption";
            lblConfidenceCaption.TabIndex = 3;
            lblConfidenceCaption.Text = "Confidence";
            // 
            // القيم (تُعبّأ لاحقًا بالربط؛ الشرطة "-" تعني غير متوفر)
            // 
            lblFileName.AutoEllipsis = true;
            lblFileName.Dock = DockStyle.Fill;
            lblFileName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFileName.ForeColor = Color.FromArgb(51, 65, 85);
            lblFileName.Margin = new Padding(0, 0, 12, 0);
            lblFileName.MinimumSize = new Size(0, 22);
            lblFileName.Name = "lblFileName";
            lblFileName.TabIndex = 4;
            lblFileName.Text = "-";
            lblFileName.TextAlign = ContentAlignment.MiddleLeft;
            lblOcrStatus.Anchor = AnchorStyles.Left;
            lblOcrStatus.AutoSize = true;
            lblOcrStatus.BackColor = Color.FromArgb(252, 247, 226);
            lblOcrStatus.Font = new Font("Segoe UI", 9F);
            lblOcrStatus.ForeColor = Color.FromArgb(51, 65, 85);
            lblOcrStatus.Margin = new Padding(0);
            lblOcrStatus.Name = "lblOcrStatus";
            lblOcrStatus.Padding = new Padding(8, 2, 8, 2);
            lblOcrStatus.TabIndex = 5;
            lblOcrStatus.Text = "-";
            lblLanguage.Anchor = AnchorStyles.Left;
            lblLanguage.AutoSize = true;
            lblLanguage.Font = new Font("Segoe UI", 9.5F);
            lblLanguage.ForeColor = Color.FromArgb(51, 65, 85);
            lblLanguage.Margin = new Padding(0);
            lblLanguage.Name = "lblLanguage";
            lblLanguage.TabIndex = 6;
            lblLanguage.Text = "-";
            lblConfidence.Anchor = AnchorStyles.Left;
            lblConfidence.AutoSize = true;
            lblConfidence.Font = new Font("Segoe UI", 9.5F);
            lblConfidence.ForeColor = Color.FromArgb(51, 65, 85);
            lblConfidence.Margin = new Padding(0);
            lblConfidence.Name = "lblConfidence";
            lblConfidence.TabIndex = 7;
            lblConfidence.Text = "-";
            // 
            // layoutContent  (الصورة الأصلية يسار، النص المستخرج يمين)
            // 
            layoutContent.ColumnCount = 2;
            layoutContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            layoutContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            layoutContent.Controls.Add(pnlOriginalCard, 0, 0);
            layoutContent.Controls.Add(pnlTextCard, 1, 0);
            layoutContent.Dock = DockStyle.Fill;
            layoutContent.Margin = new Padding(0, 0, 0, 12);
            layoutContent.Name = "layoutContent";
            layoutContent.RowCount = 1;
            layoutContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutContent.TabIndex = 2;
            // 
            // pnlOriginalCard  (إطار رفيع حول البطاقة البيضاء)
            // 
            pnlOriginalCard.BackColor = Color.FromArgb(216, 224, 235);
            pnlOriginalCard.Controls.Add(layoutOriginal);
            pnlOriginalCard.Dock = DockStyle.Fill;
            pnlOriginalCard.Margin = new Padding(0, 0, 14, 0);
            pnlOriginalCard.Name = "pnlOriginalCard";
            pnlOriginalCard.Padding = new Padding(1);
            pnlOriginalCard.TabIndex = 0;
            // 
            // layoutOriginal
            // 
            layoutOriginal.BackColor = Color.White;
            layoutOriginal.ColumnCount = 1;
            layoutOriginal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutOriginal.Controls.Add(lblOriginalHeading, 0, 0);
            layoutOriginal.Controls.Add(pnlImage, 0, 1);
            layoutOriginal.Dock = DockStyle.Fill;
            layoutOriginal.Location = new Point(1, 1);
            layoutOriginal.Margin = new Padding(0);
            layoutOriginal.Name = "layoutOriginal";
            layoutOriginal.Padding = new Padding(16);
            layoutOriginal.RowCount = 2;
            layoutOriginal.RowStyles.Add(new RowStyle());
            layoutOriginal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutOriginal.TabIndex = 0;
            // 
            // lblOriginalHeading
            // 
            lblOriginalHeading.AutoSize = true;
            lblOriginalHeading.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblOriginalHeading.ForeColor = Color.FromArgb(31, 42, 56);
            lblOriginalHeading.Margin = new Padding(0, 0, 0, 10);
            lblOriginalHeading.Name = "lblOriginalHeading";
            lblOriginalHeading.TabIndex = 0;
            lblOriginalHeading.Text = "Original Screenshot";
            // 
            // pnlImage  (lblImageMissing أولًا ليبقى فوق الصورة عند ظهوره)
            // 
            pnlImage.BackColor = Color.FromArgb(247, 249, 252);
            pnlImage.Controls.Add(lblImageMissing);
            pnlImage.Controls.Add(picOriginal);
            pnlImage.Dock = DockStyle.Fill;
            pnlImage.Margin = new Padding(0);
            pnlImage.Name = "pnlImage";
            pnlImage.TabIndex = 1;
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
            // picOriginal
            // 
            picOriginal.Dock = DockStyle.Fill;
            picOriginal.Location = new Point(0, 0);
            picOriginal.Name = "picOriginal";
            picOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            picOriginal.TabIndex = 1;
            picOriginal.TabStop = false;
            // 
            // pnlTextCard
            // 
            pnlTextCard.BackColor = Color.FromArgb(216, 224, 235);
            pnlTextCard.Controls.Add(layoutText);
            pnlTextCard.Dock = DockStyle.Fill;
            pnlTextCard.Margin = new Padding(0);
            pnlTextCard.Name = "pnlTextCard";
            pnlTextCard.Padding = new Padding(1);
            pnlTextCard.TabIndex = 1;
            // 
            // layoutText  (رأس البطاقة + منطقة النص)
            // 
            layoutText.BackColor = Color.White;
            layoutText.ColumnCount = 1;
            layoutText.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutText.Controls.Add(layoutTextHeader, 0, 0);
            layoutText.Controls.Add(pnlTextHost, 0, 1);
            layoutText.Dock = DockStyle.Fill;
            layoutText.Location = new Point(1, 1);
            layoutText.Margin = new Padding(0);
            layoutText.Name = "layoutText";
            layoutText.Padding = new Padding(16);
            layoutText.RowCount = 2;
            layoutText.RowStyles.Add(new RowStyle());
            layoutText.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutText.TabIndex = 0;
            // 
            // layoutTextHeader  (Extracted Text | Copy Text | Re-run OCR)
            // 
            layoutTextHeader.AutoSize = true;
            layoutTextHeader.ColumnCount = 3;
            layoutTextHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutTextHeader.ColumnStyles.Add(new ColumnStyle());
            layoutTextHeader.ColumnStyles.Add(new ColumnStyle());
            layoutTextHeader.Controls.Add(lblTextHeading, 0, 0);
            layoutTextHeader.Controls.Add(btnCopyText, 1, 0);
            layoutTextHeader.Controls.Add(btnRerunOcr, 2, 0);
            layoutTextHeader.Dock = DockStyle.Top;
            layoutTextHeader.Margin = new Padding(0, 0, 0, 10);
            layoutTextHeader.Name = "layoutTextHeader";
            layoutTextHeader.RowCount = 1;
            layoutTextHeader.RowStyles.Add(new RowStyle());
            layoutTextHeader.TabIndex = 0;
            // 
            // lblTextHeading
            // 
            lblTextHeading.Anchor = AnchorStyles.Left;
            lblTextHeading.AutoSize = true;
            lblTextHeading.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTextHeading.ForeColor = Color.FromArgb(31, 42, 56);
            lblTextHeading.Margin = new Padding(0);
            lblTextHeading.Name = "lblTextHeading";
            lblTextHeading.TabIndex = 0;
            lblTextHeading.Text = "Extracted Text";
            // 
            // btnCopyText
            // 
            btnCopyText.AutoSize = true;
            btnCopyText.BackColor = Color.White;
            btnCopyText.FlatAppearance.BorderColor = Color.FromArgb(216, 224, 235);
            btnCopyText.FlatStyle = FlatStyle.Flat;
            btnCopyText.Font = new Font("Segoe UI", 9F);
            btnCopyText.ForeColor = Color.FromArgb(51, 65, 85);
            btnCopyText.Margin = new Padding(0, 0, 8, 0);
            btnCopyText.MinimumSize = new Size(96, 32);
            btnCopyText.Name = "btnCopyText";
            btnCopyText.TabIndex = 1;
            btnCopyText.Text = "Copy Text";
            btnCopyText.UseVisualStyleBackColor = false;
            // 
            // btnRerunOcr
            // 
            btnRerunOcr.AutoSize = true;
            btnRerunOcr.BackColor = Color.FromArgb(69, 112, 188);
            btnRerunOcr.FlatAppearance.BorderSize = 0;
            btnRerunOcr.FlatStyle = FlatStyle.Flat;
            btnRerunOcr.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRerunOcr.ForeColor = Color.White;
            btnRerunOcr.Margin = new Padding(0);
            btnRerunOcr.MinimumSize = new Size(96, 32);
            btnRerunOcr.Name = "btnRerunOcr";
            btnRerunOcr.TabIndex = 2;
            btnRerunOcr.Text = "Re-run OCR";
            btnRerunOcr.UseVisualStyleBackColor = false;
            // 
            // pnlTextHost  (lblEmptyState أولًا ليبقى فوق مربع النص عند ظهوره)
            // 
            pnlTextHost.Controls.Add(lblEmptyState);
            pnlTextHost.Controls.Add(txtExtractedText);
            pnlTextHost.Dock = DockStyle.Fill;
            pnlTextHost.Margin = new Padding(0);
            pnlTextHost.Name = "pnlTextHost";
            pnlTextHost.TabIndex = 1;
            // 
            // lblEmptyState
            // 
            lblEmptyState.BackColor = Color.FromArgb(247, 249, 252);
            lblEmptyState.Dock = DockStyle.Fill;
            lblEmptyState.Font = new Font("Segoe UI", 10F);
            lblEmptyState.ForeColor = Color.FromArgb(110, 128, 149);
            lblEmptyState.Location = new Point(0, 0);
            lblEmptyState.Name = "lblEmptyState";
            lblEmptyState.TabIndex = 0;
            lblEmptyState.Text = "No text was extracted from this screenshot.";
            lblEmptyState.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyState.Visible = false;
            // 
            // txtExtractedText  (متعدد الأسطر، تمرير عمودي، يدعم العربية والإنجليزية)
            // 
            txtExtractedText.AcceptsReturn = true;
            txtExtractedText.BackColor = Color.White;
            txtExtractedText.BorderStyle = BorderStyle.FixedSingle;
            txtExtractedText.Dock = DockStyle.Fill;
            txtExtractedText.Font = new Font("Segoe UI", 10.5F);
            txtExtractedText.ForeColor = Color.FromArgb(51, 65, 85);
            txtExtractedText.Location = new Point(0, 0);
            txtExtractedText.Multiline = true;
            txtExtractedText.Name = "txtExtractedText";
            txtExtractedText.ReadOnly = true;
            txtExtractedText.ScrollBars = ScrollBars.Vertical;
            txtExtractedText.TabIndex = 1;
            txtExtractedText.WordWrap = true;
            // 
            // layoutStatus  (Loading / Success / Error + عدّاد الأحرف)
            // 
            layoutStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            layoutStatus.AutoSize = true;
            layoutStatus.ColumnCount = 2;
            layoutStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutStatus.ColumnStyles.Add(new ColumnStyle());
            layoutStatus.Controls.Add(prgLoading, 0, 0);
            layoutStatus.Controls.Add(lblStatusMessage, 0, 1);
            layoutStatus.Controls.Add(lblCharCount, 1, 1);
            layoutStatus.Margin = new Padding(0);
            layoutStatus.Name = "layoutStatus";
            layoutStatus.RowCount = 2;
            layoutStatus.RowStyles.Add(new RowStyle());
            layoutStatus.RowStyles.Add(new RowStyle());
            layoutStatus.TabIndex = 3;
            // 
            // prgLoading  (شريط تحميل متحرك، يظهر أثناء Loading فقط)
            // 
            prgLoading.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            layoutStatus.SetColumnSpan(prgLoading, 2);
            prgLoading.Margin = new Padding(0, 0, 0, 6);
            prgLoading.MarqueeAnimationSpeed = 30;
            prgLoading.Name = "prgLoading";
            prgLoading.Size = new Size(100, 5);
            prgLoading.Style = ProgressBarStyle.Marquee;
            prgLoading.TabIndex = 0;
            prgLoading.Visible = false;
            // 
            // lblStatusMessage  (اللون يتغير بالكود: رمادي/أخضر/أحمر)
            // 
            lblStatusMessage.AutoEllipsis = true;
            lblStatusMessage.Dock = DockStyle.Fill;
            lblStatusMessage.Font = new Font("Segoe UI", 9F);
            lblStatusMessage.ForeColor = Color.FromArgb(110, 128, 149);
            lblStatusMessage.Margin = new Padding(0);
            lblStatusMessage.MinimumSize = new Size(0, 22);
            lblStatusMessage.Name = "lblStatusMessage";
            lblStatusMessage.TabIndex = 1;
            lblStatusMessage.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCharCount
            // 
            lblCharCount.Anchor = AnchorStyles.Right;
            lblCharCount.AutoSize = true;
            lblCharCount.Font = new Font("Segoe UI", 9F);
            lblCharCount.ForeColor = Color.FromArgb(110, 128, 149);
            lblCharCount.Margin = new Padding(12, 0, 0, 0);
            lblCharCount.Name = "lblCharCount";
            lblCharCount.TabIndex = 2;
            lblCharCount.Text = "0 characters";
            // 
            // OcrReaderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1000, 600);
            Controls.Add(layoutMain);
            Name = "OcrReaderForm";
            Text = "OCR Reader";
            layoutMain.ResumeLayout(false);
            layoutMain.PerformLayout();
            layoutHeader.ResumeLayout(false);
            layoutHeader.PerformLayout();
            layoutInfo.ResumeLayout(false);
            layoutInfo.PerformLayout();
            layoutContent.ResumeLayout(false);
            pnlOriginalCard.ResumeLayout(false);
            layoutOriginal.ResumeLayout(false);
            layoutOriginal.PerformLayout();
            pnlImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picOriginal).EndInit();
            pnlTextCard.ResumeLayout(false);
            layoutText.ResumeLayout(false);
            layoutText.PerformLayout();
            layoutTextHeader.ResumeLayout(false);
            layoutTextHeader.PerformLayout();
            pnlTextHost.ResumeLayout(false);
            pnlTextHost.PerformLayout();
            layoutStatus.ResumeLayout(false);
            layoutStatus.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layoutMain;
        private TableLayoutPanel layoutHeader;
        private Button btnBack;
        private Label lblHeading;
        private Label lblSubtitle;
        private TableLayoutPanel layoutInfo;
        private Label lblFileNameCaption;
        private Label lblOcrStatusCaption;
        private Label lblLanguageCaption;
        private Label lblConfidenceCaption;
        private Label lblFileName;
        private Label lblOcrStatus;
        private Label lblLanguage;
        private Label lblConfidence;
        private TableLayoutPanel layoutContent;
        private Panel pnlOriginalCard;
        private TableLayoutPanel layoutOriginal;
        private Label lblOriginalHeading;
        private Panel pnlImage;
        private Label lblImageMissing;
        private PictureBox picOriginal;
        private Panel pnlTextCard;
        private TableLayoutPanel layoutText;
        private TableLayoutPanel layoutTextHeader;
        private Label lblTextHeading;
        private Button btnCopyText;
        private Button btnRerunOcr;
        private Panel pnlTextHost;
        private Label lblEmptyState;
        private TextBox txtExtractedText;
        private TableLayoutPanel layoutStatus;
        private ProgressBar prgLoading;
        private Label lblStatusMessage;
        private Label lblCharCount;
    }
}
