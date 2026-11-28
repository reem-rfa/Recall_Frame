namespace RecallFrame.WinForms.Forms;

partial class ImagePreviewForm
{
    private System.ComponentModel.IContainer components = null!;

    // Sidebar
    private System.Windows.Forms.Panel sidebarPanel;
    private System.Windows.Forms.Panel logoPanel;
    private System.Windows.Forms.Label lblBrand;
    private System.Windows.Forms.Label lblSubBrand;
    private System.Windows.Forms.Button btnNavHome;
    private System.Windows.Forms.Button btnNavSearch;
    private System.Windows.Forms.Button btnNavAiTools;
    private System.Windows.Forms.Button btnNavCollections;
    private System.Windows.Forms.Button btnNavFavorites;
    private System.Windows.Forms.Label lblFavoritesBadge;
    private System.Windows.Forms.Button btnNavStatistics;
    private System.Windows.Forms.Panel sidebarBottomPanel;
    private System.Windows.Forms.Button btnNavSettings;
    private System.Windows.Forms.Label lblStorageTitle;
    private System.Windows.Forms.Label lblStorageSize;
    private System.Windows.Forms.ProgressBar pbStorage;
    private System.Windows.Forms.Label lblStorageCount;

    // Main content
    private System.Windows.Forms.Panel mainPanel;
    private System.Windows.Forms.Panel topBarPanel;
    private System.Windows.Forms.Button btnBack;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSubTitle;
    private System.Windows.Forms.Button btnFavorite;
    private System.Windows.Forms.Button btnMore;

    // Content split
    private System.Windows.Forms.Panel contentSplitPanel;
    private System.Windows.Forms.Panel previewCard;
    private System.Windows.Forms.Panel previewWindowHeader;
    private System.Windows.Forms.Label lblWinDot;
    private System.Windows.Forms.Label lblWinTitle;
    private System.Windows.Forms.Label lblWinControls;
    private System.Windows.Forms.PictureBox picPreview;

    // Details sidebar panel
    private System.Windows.Forms.Panel detailsPanel;
    private System.Windows.Forms.Label lblFieldTitle;
    private System.Windows.Forms.Panel titleBoxPanel;
    private System.Windows.Forms.TextBox txtTitleEdit;
    private System.Windows.Forms.Label lblEditIcon;

    private System.Windows.Forms.Label lblFieldTags;
    private System.Windows.Forms.FlowLayoutPanel tagsContainer;
    private System.Windows.Forms.Label tag1;
    private System.Windows.Forms.Label tag2;
    private System.Windows.Forms.Button btnAddTag;

    private System.Windows.Forms.TableLayoutPanel metadataTable;
    private System.Windows.Forms.Label lblMetaCapturedKey;
    private System.Windows.Forms.Label lblMetaCapturedVal;
    private System.Windows.Forms.Label lblMetaDimKey;
    private System.Windows.Forms.Label lblMetaDimVal;
    private System.Windows.Forms.Label lblMetaSizeKey;
    private System.Windows.Forms.Label lblMetaSizeVal;
    private System.Windows.Forms.Label lblMetaLocKey;
    private System.Windows.Forms.LinkLabel lnkMetaLocVal;
    private System.Windows.Forms.Label lblMetaOcrKey;
    private System.Windows.Forms.Label lblOcrBadge;

    private System.Windows.Forms.TableLayoutPanel actionButtonsPanel;
    private System.Windows.Forms.Button btnOpenOcrText;
    private System.Windows.Forms.Button btnAiDescription;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.sidebarPanel = new System.Windows.Forms.Panel();
        this.logoPanel = new System.Windows.Forms.Panel();
        this.lblBrand = new System.Windows.Forms.Label();
        this.lblSubBrand = new System.Windows.Forms.Label();
        this.btnNavHome = new System.Windows.Forms.Button();
        this.btnNavSearch = new System.Windows.Forms.Button();
        this.btnNavAiTools = new System.Windows.Forms.Button();
        this.btnNavCollections = new System.Windows.Forms.Button();
        this.btnNavFavorites = new System.Windows.Forms.Button();
        this.lblFavoritesBadge = new System.Windows.Forms.Label();
        this.btnNavStatistics = new System.Windows.Forms.Button();
        this.sidebarBottomPanel = new System.Windows.Forms.Panel();
        this.btnNavSettings = new System.Windows.Forms.Button();
        this.lblStorageTitle = new System.Windows.Forms.Label();
        this.lblStorageSize = new System.Windows.Forms.Label();
        this.pbStorage = new System.Windows.Forms.ProgressBar();
        this.lblStorageCount = new System.Windows.Forms.Label();

        this.mainPanel = new System.Windows.Forms.Panel();
        this.topBarPanel = new System.Windows.Forms.Panel();
        this.btnBack = new System.Windows.Forms.Button();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblSubTitle = new System.Windows.Forms.Label();
        this.btnFavorite = new System.Windows.Forms.Button();
        this.btnMore = new System.Windows.Forms.Button();

        this.contentSplitPanel = new System.Windows.Forms.Panel();
        this.previewCard = new System.Windows.Forms.Panel();
        this.previewWindowHeader = new System.Windows.Forms.Panel();
        this.lblWinDot = new System.Windows.Forms.Label();
        this.lblWinTitle = new System.Windows.Forms.Label();
        this.lblWinControls = new System.Windows.Forms.Label();
        this.picPreview = new System.Windows.Forms.PictureBox();

        this.detailsPanel = new System.Windows.Forms.Panel();
        this.lblFieldTitle = new System.Windows.Forms.Label();
        this.titleBoxPanel = new System.Windows.Forms.Panel();
        this.txtTitleEdit = new System.Windows.Forms.TextBox();
        this.lblEditIcon = new System.Windows.Forms.Label();

        this.lblFieldTags = new System.Windows.Forms.Label();
        this.tagsContainer = new System.Windows.Forms.FlowLayoutPanel();
        this.tag1 = new System.Windows.Forms.Label();
        this.tag2 = new System.Windows.Forms.Label();
        this.btnAddTag = new System.Windows.Forms.Button();

        this.metadataTable = new System.Windows.Forms.TableLayoutPanel();
        this.lblMetaCapturedKey = new System.Windows.Forms.Label();
        this.lblMetaCapturedVal = new System.Windows.Forms.Label();
        this.lblMetaDimKey = new System.Windows.Forms.Label();
        this.lblMetaDimVal = new System.Windows.Forms.Label();
        this.lblMetaSizeKey = new System.Windows.Forms.Label();
        this.lblMetaSizeVal = new System.Windows.Forms.Label();
        this.lblMetaLocKey = new System.Windows.Forms.Label();
        this.lnkMetaLocVal = new System.Windows.Forms.LinkLabel();
        this.lblMetaOcrKey = new System.Windows.Forms.Label();
        this.lblOcrBadge = new System.Windows.Forms.Label();

        this.actionButtonsPanel = new System.Windows.Forms.TableLayoutPanel();
        this.btnOpenOcrText = new System.Windows.Forms.Button();
        this.btnAiDescription = new System.Windows.Forms.Button();

        this.sidebarPanel.SuspendLayout();
        this.sidebarBottomPanel.SuspendLayout();
        this.mainPanel.SuspendLayout();
        this.topBarPanel.SuspendLayout();
        this.contentSplitPanel.SuspendLayout();
        this.previewCard.SuspendLayout();
        this.previewWindowHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
        this.detailsPanel.SuspendLayout();
        this.titleBoxPanel.SuspendLayout();
        this.tagsContainer.SuspendLayout();
        this.metadataTable.SuspendLayout();
        this.actionButtonsPanel.SuspendLayout();
        this.SuspendLayout();

        // 
        // sidebarPanel
        // 
        this.sidebarPanel.BackColor = System.Drawing.Color.White;
        this.sidebarPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.sidebarPanel.Controls.Add(this.logoPanel);
        this.sidebarPanel.Controls.Add(this.lblBrand);
        this.sidebarPanel.Controls.Add(this.lblSubBrand);
        this.sidebarPanel.Controls.Add(this.btnNavHome);
        this.sidebarPanel.Controls.Add(this.btnNavSearch);
        this.sidebarPanel.Controls.Add(this.btnNavAiTools);
        this.sidebarPanel.Controls.Add(this.btnNavCollections);
        this.sidebarPanel.Controls.Add(this.btnNavFavorites);
        this.sidebarPanel.Controls.Add(this.lblFavoritesBadge);
        this.sidebarPanel.Controls.Add(this.btnNavStatistics);
        this.sidebarPanel.Controls.Add(this.sidebarBottomPanel);
        this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
        this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
        this.sidebarPanel.Name = "sidebarPanel";
        this.sidebarPanel.Size = new System.Drawing.Size(210, 768);
        this.sidebarPanel.TabIndex = 0;

        // 
        // logoPanel
        // 
        this.logoPanel.BackColor = System.Drawing.Color.FromArgb(15, 98, 254);
        this.logoPanel.Location = new System.Drawing.Point(16, 16);
        this.logoPanel.Name = "logoPanel";
        this.logoPanel.Size = new System.Drawing.Size(32, 32);
        this.logoPanel.TabIndex = 0;
        this.logoPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.logoPanel_Paint);

        // 
        // lblBrand
        // 
        this.lblBrand.AutoSize = true;
        this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblBrand.Location = new System.Drawing.Point(54, 16);
        this.lblBrand.Name = "lblBrand";
        this.lblBrand.Size = new System.Drawing.Size(103, 21);
        this.lblBrand.TabIndex = 1;
        this.lblBrand.Text = "RecallFrame";

        // 
        // lblSubBrand
        // 
        this.lblSubBrand.AutoSize = true;
        this.lblSubBrand.Font = new System.Drawing.Font("Segoe UI", 7F);
        this.lblSubBrand.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblSubBrand.Location = new System.Drawing.Point(55, 37);
        this.lblSubBrand.Name = "lblSubBrand";
        this.lblSubBrand.Size = new System.Drawing.Size(109, 12);
        this.lblSubBrand.TabIndex = 2;
        this.lblSubBrand.Text = "Smart Screenshot Search";

        // 
        // btnNavHome
        // 
        this.btnNavHome.BackColor = System.Drawing.Color.Transparent;
        this.btnNavHome.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavHome.FlatAppearance.BorderSize = 0;
        this.btnNavHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavHome.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnNavHome.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
        this.btnNavHome.Location = new System.Drawing.Point(12, 70);
        this.btnNavHome.Name = "btnNavHome";
        this.btnNavHome.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.btnNavHome.Size = new System.Drawing.Size(186, 36);
        this.btnNavHome.TabIndex = 3;
        this.btnNavHome.Text = "🏠  Home";
        this.btnNavHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavHome.UseVisualStyleBackColor = false;
        this.btnNavHome.Click += new System.EventHandler(this.btnNavHome_Click);

        // 
        // btnNavSearch
        // 
        this.btnNavSearch.BackColor = System.Drawing.Color.Transparent;
        this.btnNavSearch.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavSearch.FlatAppearance.BorderSize = 0;
        this.btnNavSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnNavSearch.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
        this.btnNavSearch.Location = new System.Drawing.Point(12, 110);
        this.btnNavSearch.Name = "btnNavSearch";
        this.btnNavSearch.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.btnNavSearch.Size = new System.Drawing.Size(186, 36);
        this.btnNavSearch.TabIndex = 4;
        this.btnNavSearch.Text = "🔍  Search";
        this.btnNavSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavSearch.UseVisualStyleBackColor = false;
        this.btnNavSearch.Click += new System.EventHandler(this.btnNavSearch_Click);

        // 
        // btnNavAiTools
        // 
        this.btnNavAiTools.BackColor = System.Drawing.Color.Transparent;
        this.btnNavAiTools.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavAiTools.FlatAppearance.BorderSize = 0;
        this.btnNavAiTools.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavAiTools.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnNavAiTools.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
        this.btnNavAiTools.Location = new System.Drawing.Point(12, 150);
        this.btnNavAiTools.Name = "btnNavAiTools";
        this.btnNavAiTools.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.btnNavAiTools.Size = new System.Drawing.Size(186, 36);
        this.btnNavAiTools.TabIndex = 5;
        this.btnNavAiTools.Text = "✦  AI Tools";
        this.btnNavAiTools.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavAiTools.UseVisualStyleBackColor = false;

        // 
        // btnNavCollections
        // 
        this.btnNavCollections.BackColor = System.Drawing.Color.Transparent;
        this.btnNavCollections.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavCollections.FlatAppearance.BorderSize = 0;
        this.btnNavCollections.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavCollections.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnNavCollections.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
        this.btnNavCollections.Location = new System.Drawing.Point(12, 190);
        this.btnNavCollections.Name = "btnNavCollections";
        this.btnNavCollections.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.btnNavCollections.Size = new System.Drawing.Size(186, 36);
        this.btnNavCollections.TabIndex = 6;
        this.btnNavCollections.Text = "📁  Collections";
        this.btnNavCollections.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavCollections.UseVisualStyleBackColor = false;

        // 
        // btnNavFavorites
        // 
        this.btnNavFavorites.BackColor = System.Drawing.Color.Transparent;
        this.btnNavFavorites.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavFavorites.FlatAppearance.BorderSize = 0;
        this.btnNavFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavFavorites.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnNavFavorites.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
        this.btnNavFavorites.Location = new System.Drawing.Point(12, 230);
        this.btnNavFavorites.Name = "btnNavFavorites";
        this.btnNavFavorites.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.btnNavFavorites.Size = new System.Drawing.Size(186, 36);
        this.btnNavFavorites.TabIndex = 7;
        this.btnNavFavorites.Text = "☆  Favorites";
        this.btnNavFavorites.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavFavorites.UseVisualStyleBackColor = false;

        // 
        // lblFavoritesBadge
        // 
        this.lblFavoritesBadge.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        this.lblFavoritesBadge.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
        this.lblFavoritesBadge.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblFavoritesBadge.Location = new System.Drawing.Point(164, 239);
        this.lblFavoritesBadge.Name = "lblFavoritesBadge";
        this.lblFavoritesBadge.Size = new System.Drawing.Size(22, 18);
        this.lblFavoritesBadge.TabIndex = 8;
        this.lblFavoritesBadge.Text = "8";
        this.lblFavoritesBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // 
        // btnNavStatistics
        // 
        this.btnNavStatistics.BackColor = System.Drawing.Color.Transparent;
        this.btnNavStatistics.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavStatistics.FlatAppearance.BorderSize = 0;
        this.btnNavStatistics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavStatistics.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnNavStatistics.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
        this.btnNavStatistics.Location = new System.Drawing.Point(12, 270);
        this.btnNavStatistics.Name = "btnNavStatistics";
        this.btnNavStatistics.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.btnNavStatistics.Size = new System.Drawing.Size(186, 36);
        this.btnNavStatistics.TabIndex = 9;
        this.btnNavStatistics.Text = "📊  Statistics";
        this.btnNavStatistics.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavStatistics.UseVisualStyleBackColor = false;

        // 
        // sidebarBottomPanel
        // 
        this.sidebarBottomPanel.Controls.Add(this.btnNavSettings);
        this.sidebarBottomPanel.Controls.Add(this.lblStorageTitle);
        this.sidebarBottomPanel.Controls.Add(this.lblStorageSize);
        this.sidebarBottomPanel.Controls.Add(this.pbStorage);
        this.sidebarBottomPanel.Controls.Add(this.lblStorageCount);
        this.sidebarBottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.sidebarBottomPanel.Location = new System.Drawing.Point(0, 626);
        this.sidebarBottomPanel.Name = "sidebarBottomPanel";
        this.sidebarBottomPanel.Size = new System.Drawing.Size(208, 140);
        this.sidebarBottomPanel.TabIndex = 10;

        // 
        // btnNavSettings
        // 
        this.btnNavSettings.BackColor = System.Drawing.Color.Transparent;
        this.btnNavSettings.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavSettings.FlatAppearance.BorderSize = 0;
        this.btnNavSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavSettings.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnNavSettings.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
        this.btnNavSettings.Location = new System.Drawing.Point(12, 12);
        this.btnNavSettings.Name = "btnNavSettings";
        this.btnNavSettings.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.btnNavSettings.Size = new System.Drawing.Size(186, 36);
        this.btnNavSettings.TabIndex = 0;
        this.btnNavSettings.Text = "⚙  Settings";
        this.btnNavSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavSettings.UseVisualStyleBackColor = false;

        // 
        // lblStorageTitle
        // 
        this.lblStorageTitle.AutoSize = true;
        this.lblStorageTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
        this.lblStorageTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblStorageTitle.Location = new System.Drawing.Point(16, 62);
        this.lblStorageTitle.Name = "lblStorageTitle";
        this.lblStorageTitle.Size = new System.Drawing.Size(69, 13);
        this.lblStorageTitle.TabIndex = 1;
        this.lblStorageTitle.Text = "Local library";

        // 
        // lblStorageSize
        // 
        this.lblStorageSize.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        this.lblStorageSize.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
        this.lblStorageSize.Location = new System.Drawing.Point(130, 62);
        this.lblStorageSize.Name = "lblStorageSize";
        this.lblStorageSize.Size = new System.Drawing.Size(65, 13);
        this.lblStorageSize.TabIndex = 2;
        this.lblStorageSize.Text = "1.2 GB";
        this.lblStorageSize.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // 
        // pbStorage
        // 
        this.pbStorage.ForeColor = System.Drawing.Color.FromArgb(15, 98, 254);
        this.pbStorage.Location = new System.Drawing.Point(16, 82);
        this.pbStorage.Name = "pbStorage";
        this.pbStorage.Size = new System.Drawing.Size(176, 5);
        this.pbStorage.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
        this.pbStorage.TabIndex = 3;
        this.pbStorage.Value = 42;

        // 
        // lblStorageCount
        // 
        this.lblStorageCount.AutoSize = true;
        this.lblStorageCount.Font = new System.Drawing.Font("Segoe UI", 7.5F);
        this.lblStorageCount.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        this.lblStorageCount.Location = new System.Drawing.Point(16, 96);
        this.lblStorageCount.Name = "lblStorageCount";
        this.lblStorageCount.Size = new System.Drawing.Size(79, 12);
        this.lblStorageCount.TabIndex = 4;
        this.lblStorageCount.Text = "248 screenshots";

        // 
        // mainPanel
        // 
        this.mainPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.mainPanel.Controls.Add(this.topBarPanel);
        this.mainPanel.Controls.Add(this.contentSplitPanel);
        this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.mainPanel.Location = new System.Drawing.Point(210, 0);
        this.mainPanel.Name = "mainPanel";
        this.mainPanel.Padding = new System.Windows.Forms.Padding(28, 20, 28, 24);
        this.mainPanel.Size = new System.Drawing.Size(1070, 768);
        this.mainPanel.TabIndex = 1;

        // 
        // topBarPanel
        // 
        this.topBarPanel.Controls.Add(this.btnBack);
        this.topBarPanel.Controls.Add(this.lblTitle);
        this.topBarPanel.Controls.Add(this.lblSubTitle);
        this.topBarPanel.Controls.Add(this.btnFavorite);
        this.topBarPanel.Controls.Add(this.btnMore);
        this.topBarPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.topBarPanel.Location = new System.Drawing.Point(28, 20);
        this.topBarPanel.Name = "topBarPanel";
        this.topBarPanel.Size = new System.Drawing.Size(1014, 56);
        this.topBarPanel.TabIndex = 0;

        // 
        // btnBack
        // 
        this.btnBack.BackColor = System.Drawing.Color.White;
        this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.btnBack.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.btnBack.Location = new System.Drawing.Point(0, 8);
        this.btnBack.Name = "btnBack";
        this.btnBack.Size = new System.Drawing.Size(36, 36);
        this.btnBack.TabIndex = 0;
        this.btnBack.AccessibleName = "Back";
        this.btnBack.UseVisualStyleBackColor = false;
        this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblTitle.Location = new System.Drawing.Point(48, 5);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(199, 30);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Screenshot Details";

        // 
        // lblSubTitle
        // 
        this.lblSubTitle.AutoSize = true;
        this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblSubTitle.Location = new System.Drawing.Point(50, 34);
        this.lblSubTitle.Name = "lblSubTitle";
        this.lblSubTitle.Size = new System.Drawing.Size(215, 15);
        this.lblSubTitle.TabIndex = 2;
        this.lblSubTitle.Text = "Review and organize this screenshot.";

        // 
        // btnFavorite
        // 
        this.btnFavorite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnFavorite.BackColor = System.Drawing.Color.White;
        this.btnFavorite.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnFavorite.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnFavorite.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnFavorite.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.btnFavorite.Location = new System.Drawing.Point(868, 8);
        this.btnFavorite.Name = "btnFavorite";
        this.btnFavorite.Size = new System.Drawing.Size(96, 36);
        this.btnFavorite.TabIndex = 3;
        this.btnFavorite.Text = "☆ Favorite";
        this.btnFavorite.UseVisualStyleBackColor = false;
        this.btnFavorite.Click += new System.EventHandler(this.btnFavorite_Click);

        // 
        // btnMore
        // 
        this.btnMore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnMore.BackColor = System.Drawing.Color.White;
        this.btnMore.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnMore.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnMore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnMore.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnMore.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.btnMore.Location = new System.Drawing.Point(972, 8);
        this.btnMore.Name = "btnMore";
        this.btnMore.Size = new System.Drawing.Size(42, 36);
        this.btnMore.TabIndex = 4;
        this.btnMore.Text = "•••";
        this.btnMore.UseVisualStyleBackColor = false;

        // 
        // contentSplitPanel
        // 
        this.contentSplitPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.contentSplitPanel.Controls.Add(this.previewCard);
        this.contentSplitPanel.Controls.Add(this.detailsPanel);
        this.contentSplitPanel.Location = new System.Drawing.Point(28, 90);
        this.contentSplitPanel.Name = "contentSplitPanel";
        this.contentSplitPanel.Size = new System.Drawing.Size(1014, 646);
        this.contentSplitPanel.TabIndex = 1;

        // 
        // previewCard
        // 
        this.previewCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.previewCard.BackColor = System.Drawing.Color.White;
        this.previewCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.previewCard.Controls.Add(this.previewWindowHeader);
        this.previewCard.Controls.Add(this.picPreview);
        this.previewCard.Location = new System.Drawing.Point(0, 0);
        this.previewCard.Name = "previewCard";
        this.previewCard.Size = new System.Drawing.Size(650, 646);
        this.previewCard.TabIndex = 0;

        // 
        // previewWindowHeader
        // 
        this.previewWindowHeader.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.previewWindowHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.previewWindowHeader.Controls.Add(this.lblWinDot);
        this.previewWindowHeader.Controls.Add(this.lblWinTitle);
        this.previewWindowHeader.Controls.Add(this.lblWinControls);
        this.previewWindowHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.previewWindowHeader.Location = new System.Drawing.Point(0, 0);
        this.previewWindowHeader.Name = "previewWindowHeader";
        this.previewWindowHeader.Size = new System.Drawing.Size(648, 30);
        this.previewWindowHeader.TabIndex = 0;

        // 
        // lblWinDot
        // 
        this.lblWinDot.Font = new System.Drawing.Font("Segoe UI", 7F);
        this.lblWinDot.ForeColor = System.Drawing.Color.FromArgb(15, 98, 254);
        this.lblWinDot.Location = new System.Drawing.Point(8, 7);
        this.lblWinDot.Name = "lblWinDot";
        this.lblWinDot.Size = new System.Drawing.Size(14, 16);
        this.lblWinDot.TabIndex = 0;
        this.lblWinDot.Text = "●";

        // 
        // lblWinTitle
        // 
        this.lblWinTitle.AutoSize = true;
        this.lblWinTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
        this.lblWinTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblWinTitle.Location = new System.Drawing.Point(24, 7);
        this.lblWinTitle.Name = "lblWinTitle";
        this.lblWinTitle.Size = new System.Drawing.Size(225, 13);
        this.lblWinTitle.TabIndex = 1;
        this.lblWinTitle.Text = "Microsoft Edge — Group project plan";

        // 
        // lblWinControls
        // 
        this.lblWinControls.Dock = System.Windows.Forms.DockStyle.Right;
        this.lblWinControls.Font = new System.Drawing.Font("Segoe UI", 7.5F);
        this.lblWinControls.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        this.lblWinControls.Location = new System.Drawing.Point(566, 0);
        this.lblWinControls.Name = "lblWinControls";
        this.lblWinControls.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.lblWinControls.Size = new System.Drawing.Size(80, 28);
        this.lblWinControls.TabIndex = 2;
        this.lblWinControls.Text = "—  □  ✕";
        this.lblWinControls.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // 
        // picPreview
        // 
        this.picPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.picPreview.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        this.picPreview.Location = new System.Drawing.Point(0, 30);
        this.picPreview.Name = "picPreview";
        this.picPreview.Size = new System.Drawing.Size(648, 614);
        this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picPreview.TabIndex = 1;
        this.picPreview.TabStop = false;

        // 
        // detailsPanel
        // 
        this.detailsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.detailsPanel.BackColor = System.Drawing.Color.Transparent;
        this.detailsPanel.Controls.Add(this.lblFieldTitle);
        this.detailsPanel.Controls.Add(this.titleBoxPanel);
        this.detailsPanel.Controls.Add(this.lblFieldTags);
        this.detailsPanel.Controls.Add(this.tagsContainer);
        this.detailsPanel.Controls.Add(this.metadataTable);
        this.detailsPanel.Controls.Add(this.actionButtonsPanel);
        this.detailsPanel.Location = new System.Drawing.Point(670, 0);
        this.detailsPanel.Name = "detailsPanel";
        this.detailsPanel.Size = new System.Drawing.Size(344, 646);
        this.detailsPanel.TabIndex = 1;

        // 
        // lblFieldTitle
        // 
        this.lblFieldTitle.AutoSize = true;
        this.lblFieldTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblFieldTitle.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.lblFieldTitle.Location = new System.Drawing.Point(0, 4);
        this.lblFieldTitle.Name = "lblFieldTitle";
        this.lblFieldTitle.Size = new System.Drawing.Size(32, 15);
        this.lblFieldTitle.TabIndex = 0;
        this.lblFieldTitle.Text = "Title";

        // 
        // titleBoxPanel
        // 
        this.titleBoxPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.titleBoxPanel.BackColor = System.Drawing.Color.White;
        this.titleBoxPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.titleBoxPanel.Controls.Add(this.txtTitleEdit);
        this.titleBoxPanel.Controls.Add(this.lblEditIcon);
        this.titleBoxPanel.Location = new System.Drawing.Point(0, 24);
        this.titleBoxPanel.Name = "titleBoxPanel";
        this.titleBoxPanel.Size = new System.Drawing.Size(344, 38);
        this.titleBoxPanel.TabIndex = 1;

        // 
        // txtTitleEdit
        // 
        this.txtTitleEdit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.txtTitleEdit.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.txtTitleEdit.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.txtTitleEdit.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.txtTitleEdit.Location = new System.Drawing.Point(10, 9);
        this.txtTitleEdit.Name = "txtTitleEdit";
        this.txtTitleEdit.Size = new System.Drawing.Size(296, 17);
        this.txtTitleEdit.TabIndex = 0;
        this.txtTitleEdit.Text = "Project planning board";

        // 
        // lblEditIcon
        // 
        this.lblEditIcon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblEditIcon.Cursor = System.Windows.Forms.Cursors.Hand;
        this.lblEditIcon.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblEditIcon.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblEditIcon.Location = new System.Drawing.Point(312, 8);
        this.lblEditIcon.Name = "lblEditIcon";
        this.lblEditIcon.Size = new System.Drawing.Size(24, 20);
        this.lblEditIcon.TabIndex = 1;
        this.lblEditIcon.Text = "✎";
        this.lblEditIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // 
        // lblFieldTags
        // 
        this.lblFieldTags.AutoSize = true;
        this.lblFieldTags.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblFieldTags.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.lblFieldTags.Location = new System.Drawing.Point(0, 80);
        this.lblFieldTags.Name = "lblFieldTags";
        this.lblFieldTags.Size = new System.Drawing.Size(32, 15);
        this.lblFieldTags.TabIndex = 2;
        this.lblFieldTags.Text = "Tags";

        // 
        // tagsContainer
        // 
        this.tagsContainer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.tagsContainer.BackColor = System.Drawing.Color.White;
        this.tagsContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.tagsContainer.Controls.Add(this.tag1);
        this.tagsContainer.Controls.Add(this.tag2);
        this.tagsContainer.Controls.Add(this.btnAddTag);
        this.tagsContainer.Location = new System.Drawing.Point(0, 100);
        this.tagsContainer.Name = "tagsContainer";
        this.tagsContainer.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
        this.tagsContainer.Size = new System.Drawing.Size(344, 46);
        this.tagsContainer.TabIndex = 3;

        // 
        // tag1
        // 
        this.tag1.AutoSize = true;
        this.tag1.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
        this.tag1.Font = new System.Drawing.Font("Segoe UI", 8F);
        this.tag1.ForeColor = System.Drawing.Color.FromArgb(3, 105, 161);
        this.tag1.Location = new System.Drawing.Point(9, 9);
        this.tag1.Margin = new System.Windows.Forms.Padding(3, 3, 4, 3);
        this.tag1.Name = "tag1";
        this.tag1.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
        this.tag1.Size = new System.Drawing.Size(83, 19);
        this.tag1.TabIndex = 0;
        this.tag1.Text = "university  ✕";

        // 
        // tag2
        // 
        this.tag2.AutoSize = true;
        this.tag2.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
        this.tag2.Font = new System.Drawing.Font("Segoe UI", 8F);
        this.tag2.ForeColor = System.Drawing.Color.FromArgb(3, 105, 161);
        this.tag2.Location = new System.Drawing.Point(99, 9);
        this.tag2.Margin = new System.Windows.Forms.Padding(3, 3, 4, 3);
        this.tag2.Name = "tag2";
        this.tag2.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
        this.tag2.Size = new System.Drawing.Size(80, 19);
        this.tag2.TabIndex = 1;
        this.tag2.Text = "planning  ✕";

        // 
        // btnAddTag
        // 
        this.btnAddTag.BackColor = System.Drawing.Color.Transparent;
        this.btnAddTag.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAddTag.FlatAppearance.BorderSize = 0;
        this.btnAddTag.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAddTag.Font = new System.Drawing.Font("Segoe UI", 8F);
        this.btnAddTag.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.btnAddTag.Location = new System.Drawing.Point(186, 7);
        this.btnAddTag.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
        this.btnAddTag.Name = "btnAddTag";
        this.btnAddTag.Size = new System.Drawing.Size(80, 24);
        this.btnAddTag.TabIndex = 2;
        this.btnAddTag.Text = "+ Add tag";
        this.btnAddTag.UseVisualStyleBackColor = false;
        this.btnAddTag.Click += new System.EventHandler(this.btnAddTag_Click);

        // 
        // metadataTable
        // 
        this.metadataTable.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.metadataTable.ColumnCount = 2;
        this.metadataTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
        this.metadataTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
        this.metadataTable.Controls.Add(this.lblMetaCapturedKey, 0, 0);
        this.metadataTable.Controls.Add(this.lblMetaCapturedVal, 1, 0);
        this.metadataTable.Controls.Add(this.lblMetaDimKey, 0, 1);
        this.metadataTable.Controls.Add(this.lblMetaDimVal, 1, 1);
        this.metadataTable.Controls.Add(this.lblMetaSizeKey, 0, 2);
        this.metadataTable.Controls.Add(this.lblMetaSizeVal, 1, 2);
        this.metadataTable.Controls.Add(this.lblMetaLocKey, 0, 3);
        this.metadataTable.Controls.Add(this.lnkMetaLocVal, 1, 3);
        this.metadataTable.Controls.Add(this.lblMetaOcrKey, 0, 4);
        this.metadataTable.Controls.Add(this.lblOcrBadge, 1, 4);
        this.metadataTable.Location = new System.Drawing.Point(0, 170);
        this.metadataTable.Name = "metadataTable";
        this.metadataTable.RowCount = 5;
        this.metadataTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
        this.metadataTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
        this.metadataTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
        this.metadataTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
        this.metadataTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        this.metadataTable.Size = new System.Drawing.Size(344, 162);
        this.metadataTable.TabIndex = 4;

        // 
        // lblMetaCapturedKey
        // 
        this.lblMetaCapturedKey.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMetaCapturedKey.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblMetaCapturedKey.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblMetaCapturedKey.Location = new System.Drawing.Point(3, 0);
        this.lblMetaCapturedKey.Name = "lblMetaCapturedKey";
        this.lblMetaCapturedKey.Size = new System.Drawing.Size(114, 32);
        this.lblMetaCapturedKey.TabIndex = 0;
        this.lblMetaCapturedKey.Text = "Captured";
        this.lblMetaCapturedKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblMetaCapturedVal
        // 
        this.lblMetaCapturedVal.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMetaCapturedVal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblMetaCapturedVal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblMetaCapturedVal.Location = new System.Drawing.Point(123, 0);
        this.lblMetaCapturedVal.Name = "lblMetaCapturedVal";
        this.lblMetaCapturedVal.Size = new System.Drawing.Size(218, 32);
        this.lblMetaCapturedVal.TabIndex = 1;
        this.lblMetaCapturedVal.Text = "May 20, 2025 at 10:42 AM";
        this.lblMetaCapturedVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // 
        // lblMetaDimKey
        // 
        this.lblMetaDimKey.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMetaDimKey.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblMetaDimKey.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblMetaDimKey.Location = new System.Drawing.Point(3, 32);
        this.lblMetaDimKey.Name = "lblMetaDimKey";
        this.lblMetaDimKey.Size = new System.Drawing.Size(114, 32);
        this.lblMetaDimKey.TabIndex = 2;
        this.lblMetaDimKey.Text = "Dimensions";
        this.lblMetaDimKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblMetaDimVal
        // 
        this.lblMetaDimVal.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMetaDimVal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblMetaDimVal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblMetaDimVal.Location = new System.Drawing.Point(123, 32);
        this.lblMetaDimVal.Name = "lblMetaDimVal";
        this.lblMetaDimVal.Size = new System.Drawing.Size(218, 32);
        this.lblMetaDimVal.TabIndex = 3;
        this.lblMetaDimVal.Text = "1920 × 1080";
        this.lblMetaDimVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // 
        // lblMetaSizeKey
        // 
        this.lblMetaSizeKey.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMetaSizeKey.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblMetaSizeKey.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblMetaSizeKey.Location = new System.Drawing.Point(3, 64);
        this.lblMetaSizeKey.Name = "lblMetaSizeKey";
        this.lblMetaSizeKey.Size = new System.Drawing.Size(114, 32);
        this.lblMetaSizeKey.TabIndex = 4;
        this.lblMetaSizeKey.Text = "File size";
        this.lblMetaSizeKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblMetaSizeVal
        // 
        this.lblMetaSizeVal.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMetaSizeVal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblMetaSizeVal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblMetaSizeVal.Location = new System.Drawing.Point(123, 64);
        this.lblMetaSizeVal.Name = "lblMetaSizeVal";
        this.lblMetaSizeVal.Size = new System.Drawing.Size(218, 32);
        this.lblMetaSizeVal.TabIndex = 5;
        this.lblMetaSizeVal.Text = "684 KB";
        this.lblMetaSizeVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // 
        // lblMetaLocKey
        // 
        this.lblMetaLocKey.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMetaLocKey.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblMetaLocKey.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblMetaLocKey.Location = new System.Drawing.Point(3, 96);
        this.lblMetaLocKey.Name = "lblMetaLocKey";
        this.lblMetaLocKey.Size = new System.Drawing.Size(114, 32);
        this.lblMetaLocKey.TabIndex = 6;
        this.lblMetaLocKey.Text = "Location";
        this.lblMetaLocKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lnkMetaLocVal
        // 
        this.lnkMetaLocVal.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lnkMetaLocVal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lnkMetaLocVal.LinkColor = System.Drawing.Color.FromArgb(15, 98, 254);
        this.lnkMetaLocVal.Location = new System.Drawing.Point(123, 96);
        this.lnkMetaLocVal.Name = "lnkMetaLocVal";
        this.lnkMetaLocVal.Size = new System.Drawing.Size(218, 32);
        this.lnkMetaLocVal.TabIndex = 7;
        this.lnkMetaLocVal.TabStop = true;
        this.lnkMetaLocVal.Text = "...\\Pictures\\Screenshots";
        this.lnkMetaLocVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lnkMetaLocVal.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkMetaLocVal_LinkClicked);

        // 
        // lblMetaOcrKey
        // 
        this.lblMetaOcrKey.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMetaOcrKey.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblMetaOcrKey.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblMetaOcrKey.Location = new System.Drawing.Point(3, 128);
        this.lblMetaOcrKey.Name = "lblMetaOcrKey";
        this.lblMetaOcrKey.Size = new System.Drawing.Size(114, 34);
        this.lblMetaOcrKey.TabIndex = 8;
        this.lblMetaOcrKey.Text = "OCR status";
        this.lblMetaOcrKey.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblOcrBadge
        // 
        this.lblOcrBadge.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.lblOcrBadge.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
        this.lblOcrBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        this.lblOcrBadge.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
        this.lblOcrBadge.Location = new System.Drawing.Point(244, 133);
        this.lblOcrBadge.Name = "lblOcrBadge";
        this.lblOcrBadge.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        this.lblOcrBadge.Size = new System.Drawing.Size(97, 24);
        this.lblOcrBadge.TabIndex = 9;
        this.lblOcrBadge.Text = "✓ Complete";
        this.lblOcrBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // 
        // actionButtonsPanel
        // 
        this.actionButtonsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.actionButtonsPanel.ColumnCount = 2;
        this.actionButtonsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.actionButtonsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.actionButtonsPanel.Controls.Add(this.btnOpenOcrText, 0, 0);
        this.actionButtonsPanel.Controls.Add(this.btnAiDescription, 1, 0);
        this.actionButtonsPanel.Location = new System.Drawing.Point(0, 350);
        this.actionButtonsPanel.Name = "actionButtonsPanel";
        this.actionButtonsPanel.RowCount = 1;
        this.actionButtonsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.actionButtonsPanel.Size = new System.Drawing.Size(344, 44);
        this.actionButtonsPanel.TabIndex = 5;

        // 
        // btnOpenOcrText
        // 
        this.btnOpenOcrText.BackColor = System.Drawing.Color.White;
        this.btnOpenOcrText.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnOpenOcrText.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnOpenOcrText.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        this.btnOpenOcrText.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOpenOcrText.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.btnOpenOcrText.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.btnOpenOcrText.Location = new System.Drawing.Point(0, 0);
        this.btnOpenOcrText.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
        this.btnOpenOcrText.Name = "btnOpenOcrText";
        this.btnOpenOcrText.Size = new System.Drawing.Size(168, 44);
        this.btnOpenOcrText.TabIndex = 0;
        this.btnOpenOcrText.Text = "⛶ Open OCR text";
        this.btnOpenOcrText.UseVisualStyleBackColor = false;
        this.btnOpenOcrText.Click += new System.EventHandler(this.btnOpenOcrText_Click);

        // 
        // btnAiDescription
        // 
        this.btnAiDescription.BackColor = System.Drawing.Color.White;
        this.btnAiDescription.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAiDescription.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnAiDescription.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        this.btnAiDescription.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAiDescription.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.btnAiDescription.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.btnAiDescription.Location = new System.Drawing.Point(176, 0);
        this.btnAiDescription.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
        this.btnAiDescription.Name = "btnAiDescription";
        this.btnAiDescription.Size = new System.Drawing.Size(168, 44);
        this.btnAiDescription.TabIndex = 1;
        this.btnAiDescription.Text = "✦ AI description";
        this.btnAiDescription.UseVisualStyleBackColor = false;
        this.btnAiDescription.Click += new System.EventHandler(this.btnAiDescription_Click);

        // 
        // ImagePreviewForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.ClientSize = new System.Drawing.Size(1280, 768);
        this.Controls.Add(this.mainPanel);
        this.Controls.Add(this.sidebarPanel);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize = new System.Drawing.Size(1024, 700);
        this.Name = "ImagePreviewForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "RecallFrame - Screenshot Details";
        this.sidebarPanel.ResumeLayout(false);
        this.sidebarPanel.PerformLayout();
        this.sidebarBottomPanel.ResumeLayout(false);
        this.sidebarBottomPanel.PerformLayout();
        this.mainPanel.ResumeLayout(false);
        this.topBarPanel.ResumeLayout(false);
        this.topBarPanel.PerformLayout();
        this.contentSplitPanel.ResumeLayout(false);
        this.previewCard.ResumeLayout(false);
        this.previewWindowHeader.ResumeLayout(false);
        this.previewWindowHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
        this.detailsPanel.ResumeLayout(false);
        this.detailsPanel.PerformLayout();
        this.titleBoxPanel.ResumeLayout(false);
        this.titleBoxPanel.PerformLayout();
        this.tagsContainer.ResumeLayout(false);
        this.tagsContainer.PerformLayout();
        this.metadataTable.ResumeLayout(false);
        this.actionButtonsPanel.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
