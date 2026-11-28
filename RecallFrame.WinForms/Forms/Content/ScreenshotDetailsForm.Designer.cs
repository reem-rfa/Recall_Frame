namespace RecallFrame.WinForms.Forms.Content
{
    partial class ScreenshotDetailsForm
    {
        private System.ComponentModel.IContainer components = null;
        private ToolTip toolTip1 = null!;
        private TableLayoutPanel layoutMain = null!;
        private TableLayoutPanel layoutHeader = null!;
        private TableLayoutPanel layoutDetails = null!;
        private TableLayoutPanel layoutTitle = null!;
        private TableLayoutPanel layoutInfo = null!;
        private TableLayoutPanel layoutActions = null!;
        private Panel pnlImage = null!;
        private Panel pnlCard = null!;
        private Panel pnlSeparator = null!;
        private PictureBox picScreenshot = null!;
        private Label lblImageMissing = null!;
        private Label lblHeading = null!;
        private Label lblSubtitle = null!;
        private Label lblTitleCaption = null!;
        private Label lblTagsCaption = null!;
        private Label lblCapturedCaption = null!;
        private Label lblCaptured = null!;
        private Label lblDimensionsCaption = null!;
        private Label lblDimensions = null!;
        private Label lblSizeCaption = null!;
        private Label lblFileSize = null!;
        private Label lblLocationCaption = null!;
        private Label lblLocation = null!;
        private Label lblOcrStatusCaption = null!;
        private Label lblOcrStatus = null!;
        private Label lblFeedback = null!;
        private Button btnBack = null!;
        private Button btnFavorite = null!;
        private Button btnSaveTitle = null!;
        private Button btnOpenOcr = null!;
        private Button btnAiDescription = null!;
        private TextBox txtTitle = null!;
        private FlowLayoutPanel pnlTags = null!;
        private LinkLabel lnkAddTag = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (picScreenshot != null)
                {
                    picScreenshot.Image?.Dispose();
                    picScreenshot.Image = null;
                }
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTip1 = new ToolTip(components);
            layoutMain = new TableLayoutPanel();
            layoutHeader = new TableLayoutPanel();
            btnBack = new Button();
            lblHeading = new Label();
            lblSubtitle = new Label();
            btnFavorite = new Button();
            pnlImage = new Panel();
            lblImageMissing = new Label();
            picScreenshot = new PictureBox();
            pnlCard = new Panel();
            layoutDetails = new TableLayoutPanel();
            lblTitleCaption = new Label();
            layoutTitle = new TableLayoutPanel();
            txtTitle = new TextBox();
            btnSaveTitle = new Button();
            lblTagsCaption = new Label();
            pnlTags = new FlowLayoutPanel();
            lnkAddTag = new LinkLabel();
            pnlSeparator = new Panel();
            layoutInfo = new TableLayoutPanel();
            lblCapturedCaption = new Label();
            lblCaptured = new Label();
            lblDimensionsCaption = new Label();
            lblDimensions = new Label();
            lblSizeCaption = new Label();
            lblFileSize = new Label();
            lblLocationCaption = new Label();
            lblLocation = new Label();
            lblOcrStatusCaption = new Label();
            lblOcrStatus = new Label();
            layoutActions = new TableLayoutPanel();
            btnOpenOcr = new Button();
            btnAiDescription = new Button();
            lblFeedback = new Label();
            layoutMain.SuspendLayout();
            layoutHeader.SuspendLayout();
            pnlImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picScreenshot).BeginInit();
            pnlCard.SuspendLayout();
            layoutDetails.SuspendLayout();
            layoutTitle.SuspendLayout();
            pnlTags.SuspendLayout();
            layoutInfo.SuspendLayout();
            layoutActions.SuspendLayout();
            SuspendLayout();
            // 
            // layoutMain
            // 
            layoutMain.BackColor = Color.White;
            layoutMain.ColumnCount = 2;
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61F));
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
            layoutMain.Controls.Add(layoutHeader, 0, 0);
            layoutMain.Controls.Add(pnlImage, 0, 1);
            layoutMain.Controls.Add(pnlCard, 1, 1);
            layoutMain.Dock = DockStyle.Fill;
            layoutMain.Location = new Point(0, 0);
            layoutMain.Margin = new Padding(0);
            layoutMain.Name = "layoutMain";
            layoutMain.Padding = new Padding(23, 21, 23, 24);
            layoutMain.RowCount = 2;
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 111F));
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMain.Size = new Size(1184, 659);
            layoutMain.TabIndex = 0;
            // 
            // layoutHeader
            // 
            layoutHeader.ColumnCount = 3;
            layoutMain.SetColumnSpan(layoutHeader, 2);
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 66F));
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 158F));
            layoutHeader.Controls.Add(btnBack, 0, 0);
            layoutHeader.Controls.Add(lblHeading, 1, 0);
            layoutHeader.Controls.Add(lblSubtitle, 1, 1);
            layoutHeader.Controls.Add(btnFavorite, 2, 0);
            layoutHeader.Dock = DockStyle.Fill;
            layoutHeader.Location = new Point(23, 21);
            layoutHeader.Margin = new Padding(0, 0, 0, 19);
            layoutHeader.Name = "layoutHeader";
            layoutHeader.RowCount = 2;
            layoutHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 57F));
            layoutHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 43F));
            layoutHeader.Size = new Size(1138, 92);
            layoutHeader.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.White;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Dock = DockStyle.Fill;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 244, 252);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 16F);
            btnBack.ForeColor = Color.FromArgb(51, 65, 85);
            btnBack.Location = new Point(2, 12);
            btnBack.Margin = new Padding(2, 12, 14, 12);
            btnBack.Name = "btnBack";
            layoutHeader.SetRowSpan(btnBack, 2);
            btnBack.Size = new Size(50, 68);
            btnBack.TabIndex = 0;
            btnBack.AccessibleName = "Return to previous page";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblHeading
            // 
            lblHeading.AutoEllipsis = true;
            lblHeading.Dock = DockStyle.Fill;
            lblHeading.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(31, 42, 56);
            lblHeading.Location = new Point(66, 0);
            lblHeading.Margin = new Padding(0);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(914, 52);
            lblHeading.TabIndex = 1;
            lblHeading.Text = "Screenshot Details";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoEllipsis = true;
            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(110, 128, 149);
            lblSubtitle.Location = new Point(66, 52);
            lblSubtitle.Margin = new Padding(0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(914, 40);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Review and organize this screenshot.";
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnFavorite
            // 
            btnFavorite.BackColor = Color.White;
            btnFavorite.Cursor = Cursors.Hand;
            btnFavorite.Dock = DockStyle.Fill;
            btnFavorite.FlatAppearance.BorderColor = Color.FromArgb(216, 225, 238);
            btnFavorite.FlatStyle = FlatStyle.Flat;
            btnFavorite.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFavorite.ForeColor = Color.FromArgb(51, 65, 85);
            btnFavorite.Location = new Point(984, 12);
            btnFavorite.Margin = new Padding(4, 12, 0, 12);
            btnFavorite.Name = "btnFavorite";
            layoutHeader.SetRowSpan(btnFavorite, 2);
            btnFavorite.Size = new Size(154, 68);
            btnFavorite.TabIndex = 3;
            btnFavorite.Text = "☆  Favorite";
            btnFavorite.UseVisualStyleBackColor = false;
            btnFavorite.Click += btnFavorite_Click;
            // 
            // pnlImage
            // 
            pnlImage.BackColor = Color.FromArgb(247, 249, 252);
            pnlImage.BorderStyle = BorderStyle.FixedSingle;
            pnlImage.Controls.Add(lblImageMissing);
            pnlImage.Controls.Add(picScreenshot);
            pnlImage.Dock = DockStyle.Fill;
            pnlImage.Location = new Point(23, 132);
            pnlImage.Margin = new Padding(0, 0, 18, 0);
            pnlImage.Name = "pnlImage";
            pnlImage.Size = new Size(676, 503);
            pnlImage.TabIndex = 1;
            // 
            // lblImageMissing
            // 
            lblImageMissing.BackColor = Color.FromArgb(247, 249, 252);
            lblImageMissing.Dock = DockStyle.Fill;
            lblImageMissing.ForeColor = Color.FromArgb(111, 126, 145);
            lblImageMissing.Location = new Point(0, 0);
            lblImageMissing.Margin = new Padding(4, 0, 4, 0);
            lblImageMissing.Name = "lblImageMissing";
            lblImageMissing.Size = new Size(674, 501);
            lblImageMissing.TabIndex = 0;
            lblImageMissing.Text = "Image unavailable";
            lblImageMissing.TextAlign = ContentAlignment.MiddleCenter;
            lblImageMissing.Visible = false;
            // 
            // picScreenshot
            // 
            picScreenshot.BackColor = Color.FromArgb(247, 249, 252);
            picScreenshot.Dock = DockStyle.Fill;
            picScreenshot.Location = new Point(0, 0);
            picScreenshot.Margin = new Padding(0);
            picScreenshot.Name = "picScreenshot";
            picScreenshot.Size = new Size(674, 501);
            picScreenshot.SizeMode = PictureBoxSizeMode.Zoom;
            picScreenshot.TabIndex = 1;
            picScreenshot.TabStop = false;
            // 
            // pnlCard
            // 
            pnlCard.AutoScroll = true;
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(layoutDetails);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(717, 132);
            pnlCard.Margin = new Padding(0);
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(20, 24, 20, 24);
            pnlCard.Size = new Size(444, 503);
            pnlCard.TabIndex = 2;
            // 
            // layoutDetails
            // 
            layoutDetails.AutoSize = true;
            layoutDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layoutDetails.ColumnCount = 1;
            layoutDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutDetails.Controls.Add(lblTitleCaption, 0, 0);
            layoutDetails.Controls.Add(layoutTitle, 0, 1);
            layoutDetails.Controls.Add(lblTagsCaption, 0, 2);
            layoutDetails.Controls.Add(pnlTags, 0, 3);
            layoutDetails.Controls.Add(pnlSeparator, 0, 4);
            layoutDetails.Controls.Add(layoutInfo, 0, 5);
            layoutDetails.Controls.Add(layoutActions, 0, 6);
            layoutDetails.Controls.Add(lblFeedback, 0, 7);
            layoutDetails.Dock = DockStyle.Top;
            layoutDetails.Location = new Point(20, 24);
            layoutDetails.Margin = new Padding(0);
            layoutDetails.Name = "layoutDetails";
            layoutDetails.RowCount = 8;
            layoutDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            layoutDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
            layoutDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layoutDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 99F));
            layoutDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            layoutDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 273F));
            layoutDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            layoutDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 61F));
            layoutDetails.Size = new Size(381, 670);
            layoutDetails.TabIndex = 0;
            // 
            // lblTitleCaption
            // 
            lblTitleCaption.Dock = DockStyle.Fill;
            lblTitleCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleCaption.ForeColor = Color.FromArgb(58, 74, 94);
            lblTitleCaption.Location = new Point(0, 0);
            lblTitleCaption.Margin = new Padding(0);
            lblTitleCaption.Name = "lblTitleCaption";
            lblTitleCaption.Size = new Size(381, 33);
            lblTitleCaption.TabIndex = 0;
            lblTitleCaption.Text = "Title";
            lblTitleCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // layoutTitle
            // 
            layoutTitle.ColumnCount = 2;
            layoutTitle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutTitle.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            layoutTitle.Controls.Add(txtTitle, 0, 0);
            layoutTitle.Controls.Add(btnSaveTitle, 1, 0);
            layoutTitle.Dock = DockStyle.Fill;
            layoutTitle.Location = new Point(0, 33);
            layoutTitle.Margin = new Padding(0, 0, 0, 13);
            layoutTitle.Name = "layoutTitle";
            layoutTitle.RowCount = 1;
            layoutTitle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutTitle.Size = new Size(381, 54);
            layoutTitle.TabIndex = 1;
            // 
            // txtTitle
            // 
            txtTitle.Dock = DockStyle.Fill;
            txtTitle.Font = new Font("Segoe UI", 9.5F);
            txtTitle.Location = new Point(0, 7);
            txtTitle.Margin = new Padding(0, 7, 9, 7);
            txtTitle.MaxLength = 200;
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(272, 29);
            txtTitle.TabIndex = 0;
            // 
            // btnSaveTitle
            // 
            btnSaveTitle.BackColor = Color.FromArgb(61, 101, 178);
            btnSaveTitle.Cursor = Cursors.Hand;
            btnSaveTitle.Dock = DockStyle.Fill;
            btnSaveTitle.FlatAppearance.BorderSize = 0;
            btnSaveTitle.FlatStyle = FlatStyle.Flat;
            btnSaveTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveTitle.ForeColor = Color.White;
            btnSaveTitle.Location = new Point(281, 4);
            btnSaveTitle.Margin = new Padding(0, 4, 0, 7);
            btnSaveTitle.Name = "btnSaveTitle";
            btnSaveTitle.Size = new Size(100, 43);
            btnSaveTitle.TabIndex = 1;
            btnSaveTitle.Text = "✓  Save";
            btnSaveTitle.UseVisualStyleBackColor = false;
            btnSaveTitle.Click += btnSaveTitle_Click;
            // 
            // lblTagsCaption
            // 
            lblTagsCaption.Dock = DockStyle.Fill;
            lblTagsCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTagsCaption.ForeColor = Color.FromArgb(58, 74, 94);
            lblTagsCaption.Location = new Point(0, 100);
            lblTagsCaption.Margin = new Padding(0);
            lblTagsCaption.Name = "lblTagsCaption";
            lblTagsCaption.Size = new Size(381, 38);
            lblTagsCaption.TabIndex = 2;
            lblTagsCaption.Text = "Tags";
            lblTagsCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTags
            // 
            pnlTags.AutoScroll = true;
            pnlTags.BackColor = Color.FromArgb(251, 252, 254);
            pnlTags.BorderStyle = BorderStyle.FixedSingle;
            pnlTags.Controls.Add(lnkAddTag);
            pnlTags.Dock = DockStyle.Fill;
            pnlTags.Location = new Point(0, 138);
            pnlTags.Margin = new Padding(0, 0, 0, 7);
            pnlTags.Name = "pnlTags";
            pnlTags.Padding = new Padding(10, 13, 10, 4);
            pnlTags.Size = new Size(381, 92);
            pnlTags.TabIndex = 3;
            // 
            // lnkAddTag
            // 
            lnkAddTag.ActiveLinkColor = Color.FromArgb(41, 76, 148);
            lnkAddTag.AutoSize = true;
            lnkAddTag.Cursor = Cursors.Hand;
            lnkAddTag.Font = new Font("Segoe UI", 9F);
            lnkAddTag.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkAddTag.LinkColor = Color.FromArgb(61, 101, 178);
            lnkAddTag.Location = new Point(16, 20);
            lnkAddTag.Margin = new Padding(6, 7, 12, 7);
            lnkAddTag.Name = "lnkAddTag";
            lnkAddTag.Size = new Size(77, 20);
            lnkAddTag.TabIndex = 0;
            lnkAddTag.TabStop = true;
            lnkAddTag.Text = "+ Add tag";
            lnkAddTag.LinkClicked += lnkAddTag_LinkClicked;
            // 
            // pnlSeparator
            // 
            pnlSeparator.BackColor = Color.FromArgb(229, 235, 242);
            pnlSeparator.Dock = DockStyle.Fill;
            pnlSeparator.Location = new Point(0, 246);
            pnlSeparator.Margin = new Padding(0, 9, 0, 11);
            pnlSeparator.Name = "pnlSeparator";
            pnlSeparator.Size = new Size(381, 1);
            pnlSeparator.TabIndex = 4;
            // 
            // layoutInfo
            // 
            layoutInfo.ColumnCount = 2;
            layoutInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            layoutInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            layoutInfo.Controls.Add(lblCapturedCaption, 0, 0);
            layoutInfo.Controls.Add(lblCaptured, 1, 0);
            layoutInfo.Controls.Add(lblDimensionsCaption, 0, 1);
            layoutInfo.Controls.Add(lblDimensions, 1, 1);
            layoutInfo.Controls.Add(lblSizeCaption, 0, 2);
            layoutInfo.Controls.Add(lblFileSize, 1, 2);
            layoutInfo.Controls.Add(lblLocationCaption, 0, 3);
            layoutInfo.Controls.Add(lblLocation, 1, 3);
            layoutInfo.Controls.Add(lblOcrStatusCaption, 0, 4);
            layoutInfo.Controls.Add(lblOcrStatus, 1, 4);
            layoutInfo.Dock = DockStyle.Fill;
            layoutInfo.Location = new Point(0, 258);
            layoutInfo.Margin = new Padding(0);
            layoutInfo.Name = "layoutInfo";
            layoutInfo.RowCount = 5;
            layoutInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            layoutInfo.Size = new Size(381, 273);
            layoutInfo.TabIndex = 5;
            // 
            // lblCapturedCaption
            // 
            lblCapturedCaption.Dock = DockStyle.Fill;
            lblCapturedCaption.Font = new Font("Segoe UI", 8.5F);
            lblCapturedCaption.ForeColor = Color.FromArgb(115, 132, 153);
            lblCapturedCaption.Location = new Point(0, 0);
            lblCapturedCaption.Margin = new Padding(0);
            lblCapturedCaption.Name = "lblCapturedCaption";
            lblCapturedCaption.Size = new Size(152, 54);
            lblCapturedCaption.TabIndex = 0;
            lblCapturedCaption.Text = "Captured";
            lblCapturedCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCaptured
            // 
            lblCaptured.AutoEllipsis = true;
            lblCaptured.Dock = DockStyle.Fill;
            lblCaptured.Font = new Font("Segoe UI", 8.5F);
            lblCaptured.ForeColor = Color.FromArgb(51, 65, 85);
            lblCaptured.Location = new Point(152, 0);
            lblCaptured.Margin = new Padding(0);
            lblCaptured.Name = "lblCaptured";
            lblCaptured.Size = new Size(229, 54);
            lblCaptured.TabIndex = 1;
            lblCaptured.Text = "-";
            lblCaptured.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDimensionsCaption
            // 
            lblDimensionsCaption.Dock = DockStyle.Fill;
            lblDimensionsCaption.Font = new Font("Segoe UI", 8.5F);
            lblDimensionsCaption.ForeColor = Color.FromArgb(115, 132, 153);
            lblDimensionsCaption.Location = new Point(0, 54);
            lblDimensionsCaption.Margin = new Padding(0);
            lblDimensionsCaption.Name = "lblDimensionsCaption";
            lblDimensionsCaption.Size = new Size(152, 54);
            lblDimensionsCaption.TabIndex = 2;
            lblDimensionsCaption.Text = "Dimensions";
            lblDimensionsCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDimensions
            // 
            lblDimensions.AutoEllipsis = true;
            lblDimensions.Dock = DockStyle.Fill;
            lblDimensions.Font = new Font("Segoe UI", 8.5F);
            lblDimensions.ForeColor = Color.FromArgb(51, 65, 85);
            lblDimensions.Location = new Point(152, 54);
            lblDimensions.Margin = new Padding(0);
            lblDimensions.Name = "lblDimensions";
            lblDimensions.Size = new Size(229, 54);
            lblDimensions.TabIndex = 3;
            lblDimensions.Text = "-";
            lblDimensions.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSizeCaption
            // 
            lblSizeCaption.Dock = DockStyle.Fill;
            lblSizeCaption.Font = new Font("Segoe UI", 8.5F);
            lblSizeCaption.ForeColor = Color.FromArgb(115, 132, 153);
            lblSizeCaption.Location = new Point(0, 108);
            lblSizeCaption.Margin = new Padding(0);
            lblSizeCaption.Name = "lblSizeCaption";
            lblSizeCaption.Size = new Size(152, 54);
            lblSizeCaption.TabIndex = 4;
            lblSizeCaption.Text = "File size";
            lblSizeCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFileSize
            // 
            lblFileSize.AutoEllipsis = true;
            lblFileSize.Dock = DockStyle.Fill;
            lblFileSize.Font = new Font("Segoe UI", 8.5F);
            lblFileSize.ForeColor = Color.FromArgb(51, 65, 85);
            lblFileSize.Location = new Point(152, 108);
            lblFileSize.Margin = new Padding(0);
            lblFileSize.Name = "lblFileSize";
            lblFileSize.Size = new Size(229, 54);
            lblFileSize.TabIndex = 5;
            lblFileSize.Text = "-";
            lblFileSize.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblLocationCaption
            // 
            lblLocationCaption.Dock = DockStyle.Fill;
            lblLocationCaption.Font = new Font("Segoe UI", 8.5F);
            lblLocationCaption.ForeColor = Color.FromArgb(115, 132, 153);
            lblLocationCaption.Location = new Point(0, 162);
            lblLocationCaption.Margin = new Padding(0);
            lblLocationCaption.Name = "lblLocationCaption";
            lblLocationCaption.Size = new Size(152, 54);
            lblLocationCaption.TabIndex = 6;
            lblLocationCaption.Text = "Location";
            lblLocationCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLocation
            // 
            lblLocation.AutoEllipsis = true;
            lblLocation.Dock = DockStyle.Fill;
            lblLocation.Font = new Font("Segoe UI", 8.5F);
            lblLocation.ForeColor = Color.FromArgb(51, 65, 85);
            lblLocation.Location = new Point(152, 162);
            lblLocation.Margin = new Padding(0);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(229, 54);
            lblLocation.TabIndex = 7;
            lblLocation.Text = "-";
            lblLocation.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblOcrStatusCaption
            // 
            lblOcrStatusCaption.Dock = DockStyle.Fill;
            lblOcrStatusCaption.Font = new Font("Segoe UI", 8.5F);
            lblOcrStatusCaption.ForeColor = Color.FromArgb(115, 132, 153);
            lblOcrStatusCaption.Location = new Point(0, 216);
            lblOcrStatusCaption.Margin = new Padding(0);
            lblOcrStatusCaption.Name = "lblOcrStatusCaption";
            lblOcrStatusCaption.Size = new Size(152, 57);
            lblOcrStatusCaption.TabIndex = 8;
            lblOcrStatusCaption.Text = "OCR status";
            lblOcrStatusCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblOcrStatus
            // 
            lblOcrStatus.AutoEllipsis = true;
            lblOcrStatus.Dock = DockStyle.Fill;
            lblOcrStatus.Font = new Font("Segoe UI", 8.5F);
            lblOcrStatus.ForeColor = Color.FromArgb(51, 65, 85);
            lblOcrStatus.Location = new Point(152, 216);
            lblOcrStatus.Margin = new Padding(0);
            lblOcrStatus.Name = "lblOcrStatus";
            lblOcrStatus.Size = new Size(229, 57);
            lblOcrStatus.TabIndex = 9;
            lblOcrStatus.Text = "-";
            lblOcrStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // layoutActions
            // 
            layoutActions.ColumnCount = 2;
            layoutActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutActions.Controls.Add(btnOpenOcr, 0, 0);
            layoutActions.Controls.Add(btnAiDescription, 1, 0);
            layoutActions.Dock = DockStyle.Fill;
            layoutActions.Location = new Point(0, 540);
            layoutActions.Margin = new Padding(0, 9, 0, 0);
            layoutActions.Name = "layoutActions";
            layoutActions.RowCount = 1;
            layoutActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutActions.Size = new Size(381, 69);
            layoutActions.TabIndex = 6;
            // 
            // btnOpenOcr
            // 
            btnOpenOcr.BackColor = Color.FromArgb(246, 249, 254);
            btnOpenOcr.Cursor = Cursors.Hand;
            btnOpenOcr.Dock = DockStyle.Fill;
            btnOpenOcr.FlatAppearance.BorderColor = Color.FromArgb(215, 226, 242);
            btnOpenOcr.FlatStyle = FlatStyle.Flat;
            btnOpenOcr.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOpenOcr.ForeColor = Color.FromArgb(51, 65, 85);
            btnOpenOcr.Location = new Point(0, 6);
            btnOpenOcr.Margin = new Padding(0, 6, 6, 6);
            btnOpenOcr.Name = "btnOpenOcr";
            btnOpenOcr.Size = new Size(184, 57);
            btnOpenOcr.TabIndex = 0;
            btnOpenOcr.Text = "▤  OCR Reader";
            btnOpenOcr.UseVisualStyleBackColor = false;
            btnOpenOcr.Click += btnOpenOcr_Click;
            // 
            // btnAiDescription
            // 
            btnAiDescription.BackColor = Color.FromArgb(246, 249, 254);
            btnAiDescription.Cursor = Cursors.Hand;
            btnAiDescription.Dock = DockStyle.Fill;
            btnAiDescription.FlatAppearance.BorderColor = Color.FromArgb(215, 226, 242);
            btnAiDescription.FlatStyle = FlatStyle.Flat;
            btnAiDescription.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAiDescription.ForeColor = Color.FromArgb(51, 65, 85);
            btnAiDescription.Location = new Point(196, 6);
            btnAiDescription.Margin = new Padding(6, 6, 0, 6);
            btnAiDescription.Name = "btnAiDescription";
            btnAiDescription.Size = new Size(185, 57);
            btnAiDescription.TabIndex = 1;
            btnAiDescription.Text = "✦  AI Description";
            btnAiDescription.UseVisualStyleBackColor = false;
            btnAiDescription.Click += btnAiDescription_Click;
            // 
            // lblFeedback
            // 
            lblFeedback.AutoEllipsis = true;
            lblFeedback.Dock = DockStyle.Fill;
            lblFeedback.Font = new Font("Segoe UI", 8F);
            lblFeedback.ForeColor = Color.FromArgb(46, 125, 80);
            lblFeedback.Location = new Point(0, 609);
            lblFeedback.Margin = new Padding(0);
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Size = new Size(381, 61);
            lblFeedback.TabIndex = 7;
            lblFeedback.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ScreenshotDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1184, 659);
            Controls.Add(layoutMain);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4);
            Name = "ScreenshotDetailsForm";
            StartPosition = FormStartPosition.Manual;
            Text = "Screenshot Details";
            Load += ScreenshotDetailsForm_Load;
            layoutMain.ResumeLayout(false);
            layoutHeader.ResumeLayout(false);
            pnlImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picScreenshot).EndInit();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            layoutDetails.ResumeLayout(false);
            layoutTitle.ResumeLayout(false);
            layoutTitle.PerformLayout();
            pnlTags.ResumeLayout(false);
            pnlTags.PerformLayout();
            layoutInfo.ResumeLayout(false);
            layoutActions.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion
    }
}
