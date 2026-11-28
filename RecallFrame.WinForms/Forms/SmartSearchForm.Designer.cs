namespace RecallFrame.WinForms.Forms;

partial class SmartSearchForm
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

    // Main Content
    private System.Windows.Forms.Panel mainPanel;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSubTitle;

    // Search bar
    private System.Windows.Forms.Panel searchCard;
    private System.Windows.Forms.Label lblSearchIcon;
    private System.Windows.Forms.TextBox txtSearch;

    private System.Windows.Forms.Button btnSearch;

    // "Search in" section
    private System.Windows.Forms.Label lblSearchInTitle;
    private System.Windows.Forms.Label lblSearchInSub;
    private System.Windows.Forms.TableLayoutPanel searchInCardsLayout;

    // Card 0: Title
    private System.Windows.Forms.Panel cardTitle;
    private System.Windows.Forms.Label lblTitleIcon;
    private System.Windows.Forms.Label lblTitleField;
    private System.Windows.Forms.Label lblTitleDesc;
    private System.Windows.Forms.CheckBox chkTitle;

    // Card 1: OCR text
    private System.Windows.Forms.Panel cardOcr;
    private System.Windows.Forms.Label lblOcrIcon;
    private System.Windows.Forms.Label lblOcrTitle;
    private System.Windows.Forms.Label lblOcrDesc;
    private System.Windows.Forms.CheckBox chkOcrText;

    // Card 2: AI descriptions
    private System.Windows.Forms.Panel cardAi;
    private System.Windows.Forms.Label lblAiIcon;
    private System.Windows.Forms.Label lblAiTitle;
    private System.Windows.Forms.Label lblAiDesc;
    private System.Windows.Forms.CheckBox chkAiDesc;

    // Card 3: Tags
    private System.Windows.Forms.Panel cardTags;
    private System.Windows.Forms.Label lblTagsIcon;
    private System.Windows.Forms.Label lblTagsTitle;
    private System.Windows.Forms.Label lblTagsDesc;
    private System.Windows.Forms.CheckBox chkTags;

    // "Recent searches" section
    private System.Windows.Forms.Panel recentSearchesHeaderPanel;
    private System.Windows.Forms.Label lblRecentTitle;
    private System.Windows.Forms.LinkLabel lnkClearHistory;
    private System.Windows.Forms.Panel recentListPanel;

    // Recent items rows
    private System.Windows.Forms.Panel rowRecent1;
    private System.Windows.Forms.Label lblClock1;
    private System.Windows.Forms.Label lblRecentText1;
    private System.Windows.Forms.Label lblRecentCount1;

    private System.Windows.Forms.Panel rowRecent2;
    private System.Windows.Forms.Label lblClock2;
    private System.Windows.Forms.Label lblRecentText2;
    private System.Windows.Forms.Label lblRecentCount2;

    private System.Windows.Forms.Panel rowRecent3;
    private System.Windows.Forms.Label lblClock3;
    private System.Windows.Forms.Label lblRecentText3;
    private System.Windows.Forms.Label lblRecentCount3;

    // Privacy banner
    private System.Windows.Forms.Panel privacyBanner;
    private System.Windows.Forms.Label lblPrivacyCheck;
    private System.Windows.Forms.Label lblPrivacyTitle;
    private System.Windows.Forms.Label lblPrivacySub;

    // Search results container
    private System.Windows.Forms.Label lblResultsHeader;
    private System.Windows.Forms.FlowLayoutPanel resultsPanel;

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
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblSubTitle = new System.Windows.Forms.Label();

        this.searchCard = new System.Windows.Forms.Panel();
        this.lblSearchIcon = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.btnSearch = new System.Windows.Forms.Button();

        this.lblSearchInTitle = new System.Windows.Forms.Label();
        this.lblSearchInSub = new System.Windows.Forms.Label();
        this.searchInCardsLayout = new System.Windows.Forms.TableLayoutPanel();

        this.cardTitle = new System.Windows.Forms.Panel();
        this.lblTitleIcon = new System.Windows.Forms.Label();
        this.lblTitleField = new System.Windows.Forms.Label();
        this.lblTitleDesc = new System.Windows.Forms.Label();
        this.chkTitle = new System.Windows.Forms.CheckBox();

        this.cardOcr = new System.Windows.Forms.Panel();
        this.lblOcrIcon = new System.Windows.Forms.Label();
        this.lblOcrTitle = new System.Windows.Forms.Label();
        this.lblOcrDesc = new System.Windows.Forms.Label();
        this.chkOcrText = new System.Windows.Forms.CheckBox();

        this.cardAi = new System.Windows.Forms.Panel();
        this.lblAiIcon = new System.Windows.Forms.Label();
        this.lblAiTitle = new System.Windows.Forms.Label();
        this.lblAiDesc = new System.Windows.Forms.Label();
        this.chkAiDesc = new System.Windows.Forms.CheckBox();

        this.cardTags = new System.Windows.Forms.Panel();
        this.lblTagsIcon = new System.Windows.Forms.Label();
        this.lblTagsTitle = new System.Windows.Forms.Label();
        this.lblTagsDesc = new System.Windows.Forms.Label();
        this.chkTags = new System.Windows.Forms.CheckBox();

        this.recentSearchesHeaderPanel = new System.Windows.Forms.Panel();
        this.lblRecentTitle = new System.Windows.Forms.Label();
        this.lnkClearHistory = new System.Windows.Forms.LinkLabel();
        this.recentListPanel = new System.Windows.Forms.Panel();

        this.rowRecent1 = new System.Windows.Forms.Panel();
        this.lblClock1 = new System.Windows.Forms.Label();
        this.lblRecentText1 = new System.Windows.Forms.Label();
        this.lblRecentCount1 = new System.Windows.Forms.Label();

        this.rowRecent2 = new System.Windows.Forms.Panel();
        this.lblClock2 = new System.Windows.Forms.Label();
        this.lblRecentText2 = new System.Windows.Forms.Label();
        this.lblRecentCount2 = new System.Windows.Forms.Label();

        this.rowRecent3 = new System.Windows.Forms.Panel();
        this.lblClock3 = new System.Windows.Forms.Label();
        this.lblRecentText3 = new System.Windows.Forms.Label();
        this.lblRecentCount3 = new System.Windows.Forms.Label();

        this.privacyBanner = new System.Windows.Forms.Panel();
        this.lblPrivacyCheck = new System.Windows.Forms.Label();
        this.lblPrivacyTitle = new System.Windows.Forms.Label();
        this.lblPrivacySub = new System.Windows.Forms.Label();

        this.lblResultsHeader = new System.Windows.Forms.Label();
        this.resultsPanel = new System.Windows.Forms.FlowLayoutPanel();

        this.sidebarPanel.SuspendLayout();
        this.sidebarBottomPanel.SuspendLayout();
        this.mainPanel.SuspendLayout();
        this.searchCard.SuspendLayout();
        this.searchInCardsLayout.SuspendLayout();
        this.cardTitle.SuspendLayout();
        this.cardOcr.SuspendLayout();
        this.cardAi.SuspendLayout();
        this.cardTags.SuspendLayout();
        this.recentSearchesHeaderPanel.SuspendLayout();
        this.recentListPanel.SuspendLayout();
        this.rowRecent1.SuspendLayout();
        this.rowRecent2.SuspendLayout();
        this.rowRecent3.SuspendLayout();
        this.privacyBanner.SuspendLayout();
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
        // btnNavSearch (ACTIVE on SmartSearchForm!)
        // 
        this.btnNavSearch.BackColor = System.Drawing.Color.FromArgb(239, 246, 255); // #eff6ff active pill
        this.btnNavSearch.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavSearch.FlatAppearance.BorderSize = 0;
        this.btnNavSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnNavSearch.ForeColor = System.Drawing.Color.FromArgb(15, 98, 254); // #0f62fe
        this.btnNavSearch.Location = new System.Drawing.Point(12, 110);
        this.btnNavSearch.Name = "btnNavSearch";
        this.btnNavSearch.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
        this.btnNavSearch.Size = new System.Drawing.Size(186, 36);
        this.btnNavSearch.TabIndex = 4;
        this.btnNavSearch.Text = "🔍  Search";
        this.btnNavSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavSearch.UseVisualStyleBackColor = false;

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
        this.mainPanel.AutoScroll = true;
        this.mainPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.mainPanel.Controls.Add(this.lblTitle);
        this.mainPanel.Controls.Add(this.lblSubTitle);
        this.mainPanel.Controls.Add(this.searchCard);
        this.mainPanel.Controls.Add(this.lblSearchInTitle);
        this.mainPanel.Controls.Add(this.lblSearchInSub);
        this.mainPanel.Controls.Add(this.searchInCardsLayout);
        this.mainPanel.Controls.Add(this.recentSearchesHeaderPanel);
        this.mainPanel.Controls.Add(this.recentListPanel);
        this.mainPanel.Controls.Add(this.privacyBanner);
        this.mainPanel.Controls.Add(this.lblResultsHeader);
        this.mainPanel.Controls.Add(this.resultsPanel);
        this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.mainPanel.Location = new System.Drawing.Point(210, 0);
        this.mainPanel.Name = "mainPanel";
        this.mainPanel.Padding = new System.Windows.Forms.Padding(36, 28, 36, 28);
        this.mainPanel.Size = new System.Drawing.Size(1070, 768);
        this.mainPanel.TabIndex = 1;

        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblTitle.Location = new System.Drawing.Point(36, 24);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(186, 37);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Smart Search";

        // 
        // lblSubTitle
        // 
        this.lblSubTitle.AutoSize = true;
        this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblSubTitle.Location = new System.Drawing.Point(38, 65);
        this.lblSubTitle.Name = "lblSubTitle";
        this.lblSubTitle.Size = new System.Drawing.Size(264, 17);
        this.lblSubTitle.TabIndex = 1;
        this.lblSubTitle.Text = "Find screenshots by any text, description, or tag.";

        // 
        // searchCard
        // 
        this.searchCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.searchCard.BackColor = System.Drawing.Color.White;
        this.searchCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.searchCard.Controls.Add(this.lblSearchIcon);
        this.searchCard.Controls.Add(this.txtSearch);
        this.searchCard.Controls.Add(this.btnSearch);
        this.searchCard.Location = new System.Drawing.Point(38, 102);
        this.searchCard.Name = "searchCard";
        this.searchCard.Size = new System.Drawing.Size(994, 44);
        this.searchCard.TabIndex = 2;

        // 
        // lblSearchIcon
        // 
        this.lblSearchIcon.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.lblSearchIcon.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        this.lblSearchIcon.Location = new System.Drawing.Point(10, 8);
        this.lblSearchIcon.Name = "lblSearchIcon";
        this.lblSearchIcon.Size = new System.Drawing.Size(24, 24);
        this.lblSearchIcon.TabIndex = 0;
        this.lblSearchIcon.Text = "🔍";
        this.lblSearchIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // 
        // txtSearch
        // 
        this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.txtSearch.Location = new System.Drawing.Point(40, 11);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.PlaceholderText = "";
        this.txtSearch.Size = new System.Drawing.Size(868, 19);
        this.txtSearch.TabIndex = 1;
        this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);


        // 
        // btnSearch
        // 
        this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnSearch.BackColor = System.Drawing.Color.FromArgb(34, 105, 192);
        this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSearch.FlatAppearance.BorderSize = 0;
        this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnSearch.ForeColor = System.Drawing.Color.White;
        this.btnSearch.Location = new System.Drawing.Point(914, 3);
        this.btnSearch.Name = "btnSearch";
        this.btnSearch.Size = new System.Drawing.Size(74, 36);
        this.btnSearch.TabIndex = 3;
        this.btnSearch.Text = "Search";
        this.btnSearch.UseVisualStyleBackColor = false;
        this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

        // 
        // lblSearchInTitle
        // 
        this.lblSearchInTitle.AutoSize = true;
        this.lblSearchInTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblSearchInTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblSearchInTitle.Location = new System.Drawing.Point(36, 168);
        this.lblSearchInTitle.Name = "lblSearchInTitle";
        this.lblSearchInTitle.Size = new System.Drawing.Size(73, 20);
        this.lblSearchInTitle.TabIndex = 3;
        this.lblSearchInTitle.Text = "Search in";

        // 
        // lblSearchInSub
        // 
        this.lblSearchInSub.AutoSize = true;
        this.lblSearchInSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblSearchInSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblSearchInSub.Location = new System.Drawing.Point(38, 192);
        this.lblSearchInSub.Name = "lblSearchInSub";
        this.lblSearchInSub.Size = new System.Drawing.Size(199, 15);
        this.lblSearchInSub.TabIndex = 4;
        this.lblSearchInSub.Text = "Choose which indexed fields to include";

        // 
        // searchInCardsLayout
        // 
        this.searchInCardsLayout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.searchInCardsLayout.ColumnCount = 4;
        this.searchInCardsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.searchInCardsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.searchInCardsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.searchInCardsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.searchInCardsLayout.Controls.Add(this.cardTitle, 0, 0);
        this.searchInCardsLayout.Controls.Add(this.cardOcr, 1, 0);
        this.searchInCardsLayout.Controls.Add(this.cardAi, 2, 0);
        this.searchInCardsLayout.Controls.Add(this.cardTags, 3, 0);
        this.searchInCardsLayout.Location = new System.Drawing.Point(36, 218);
        this.searchInCardsLayout.Name = "searchInCardsLayout";
        this.searchInCardsLayout.RowCount = 1;
        this.searchInCardsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.searchInCardsLayout.Size = new System.Drawing.Size(996, 76);
        this.searchInCardsLayout.TabIndex = 5;

        // 
        // Title search card (the first, leftmost card)
        //
        this.cardTitle.BackColor = System.Drawing.Color.White;
        this.cardTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.cardTitle.Controls.Add(this.lblTitleIcon);
        this.cardTitle.Controls.Add(this.lblTitleField);
        this.cardTitle.Controls.Add(this.lblTitleDesc);
        this.cardTitle.Controls.Add(this.chkTitle);
        this.cardTitle.Cursor = System.Windows.Forms.Cursors.Hand;
        this.cardTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardTitle.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
        this.cardTitle.Name = "cardTitle";
        this.cardTitle.Size = new System.Drawing.Size(323, 76);
        this.cardTitle.TabIndex = 0;
        this.cardTitle.Click += new System.EventHandler(this.cardTitle_Click);

        this.lblTitleIcon.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.lblTitleIcon.ForeColor = System.Drawing.Color.FromArgb(15, 98, 254);
        this.lblTitleIcon.Location = new System.Drawing.Point(12, 22);
        this.lblTitleIcon.Name = "lblTitleIcon";
        this.lblTitleIcon.Size = new System.Drawing.Size(26, 26);
        this.lblTitleIcon.Text = "T";
        this.lblTitleIcon.Click += new System.EventHandler(this.cardTitle_Click);

        this.lblTitleField.AutoSize = true;
        this.lblTitleField.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblTitleField.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblTitleField.Location = new System.Drawing.Point(44, 16);
        this.lblTitleField.Name = "lblTitleField";
        this.lblTitleField.Text = "Title";
        this.lblTitleField.Click += new System.EventHandler(this.cardTitle_Click);

        this.lblTitleDesc.AutoSize = true;
        this.lblTitleDesc.Font = new System.Drawing.Font("Segoe UI", 8F);
        this.lblTitleDesc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblTitleDesc.Location = new System.Drawing.Point(44, 38);
        this.lblTitleDesc.Name = "lblTitleDesc";
        this.lblTitleDesc.Text = "Screenshot titles";
        this.lblTitleDesc.Click += new System.EventHandler(this.cardTitle_Click);

        this.chkTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.chkTitle.AutoSize = true;
        this.chkTitle.Location = new System.Drawing.Point(294, 26);
        this.chkTitle.Name = "chkTitle";
        this.chkTitle.Size = new System.Drawing.Size(15, 14);
        this.chkTitle.TabIndex = 3;
        this.chkTitle.UseVisualStyleBackColor = true;

        // cardOcr (Active Blue Border)
        // 
        this.cardOcr.BackColor = System.Drawing.Color.White;
        this.cardOcr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.cardOcr.Controls.Add(this.lblOcrIcon);
        this.cardOcr.Controls.Add(this.lblOcrTitle);
        this.cardOcr.Controls.Add(this.lblOcrDesc);
        this.cardOcr.Controls.Add(this.chkOcrText);
        this.cardOcr.Cursor = System.Windows.Forms.Cursors.Hand;
        this.cardOcr.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardOcr.Location = new System.Drawing.Point(0, 0);
        this.cardOcr.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.cardOcr.Name = "cardOcr";
        this.cardOcr.Size = new System.Drawing.Size(323, 76);
        this.cardOcr.TabIndex = 0;
        this.cardOcr.Click += new System.EventHandler(this.cardOcr_Click);

        // 
        // lblOcrIcon
        // 
        this.lblOcrIcon.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.lblOcrIcon.ForeColor = System.Drawing.Color.FromArgb(15, 98, 254);
        this.lblOcrIcon.Location = new System.Drawing.Point(12, 22);
        this.lblOcrIcon.Name = "lblOcrIcon";
        this.lblOcrIcon.Size = new System.Drawing.Size(26, 26);
        this.lblOcrIcon.TabIndex = 0;
        this.lblOcrIcon.Text = "⛶";

        // 
        // lblOcrTitle
        // 
        this.lblOcrTitle.AutoSize = true;
        this.lblOcrTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblOcrTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblOcrTitle.Location = new System.Drawing.Point(44, 16);
        this.lblOcrTitle.Name = "lblOcrTitle";
        this.lblOcrTitle.Size = new System.Drawing.Size(61, 17);
        this.lblOcrTitle.TabIndex = 1;
        this.lblOcrTitle.Text = "OCR text";

        // 
        // lblOcrDesc
        // 
        this.lblOcrDesc.AutoSize = true;
        this.lblOcrDesc.Font = new System.Drawing.Font("Segoe UI", 8F);
        this.lblOcrDesc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblOcrDesc.Location = new System.Drawing.Point(44, 38);
        this.lblOcrDesc.Name = "lblOcrDesc";
        this.lblOcrDesc.Size = new System.Drawing.Size(149, 13);
        this.lblOcrDesc.TabIndex = 2;
        this.lblOcrDesc.Text = "Text detected inside images";

        // 
        // chkOcrText
        // 
        this.chkOcrText.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.chkOcrText.AutoSize = true;
        this.chkOcrText.Location = new System.Drawing.Point(294, 26);
        this.chkOcrText.Name = "chkOcrText";
        this.chkOcrText.Size = new System.Drawing.Size(15, 14);
        this.chkOcrText.TabIndex = 3;
        this.chkOcrText.UseVisualStyleBackColor = true;

        // 
        // cardAi
        // 
        this.cardAi.BackColor = System.Drawing.Color.White;
        this.cardAi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.cardAi.Controls.Add(this.lblAiIcon);
        this.cardAi.Controls.Add(this.lblAiTitle);
        this.cardAi.Controls.Add(this.lblAiDesc);
        this.cardAi.Controls.Add(this.chkAiDesc);
        this.cardAi.Cursor = System.Windows.Forms.Cursors.Hand;
        this.cardAi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardAi.Location = new System.Drawing.Point(335, 0);
        this.cardAi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.cardAi.Name = "cardAi";
        this.cardAi.Size = new System.Drawing.Size(323, 76);
        this.cardAi.TabIndex = 1;
        this.cardAi.Click += new System.EventHandler(this.cardAi_Click);

        // 
        // lblAiIcon
        // 
        this.lblAiIcon.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.lblAiIcon.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblAiIcon.Location = new System.Drawing.Point(12, 22);
        this.lblAiIcon.Name = "lblAiIcon";
        this.lblAiIcon.Size = new System.Drawing.Size(26, 26);
        this.lblAiIcon.TabIndex = 0;
        this.lblAiIcon.Text = "✦";

        // 
        // lblAiTitle
        // 
        this.lblAiTitle.AutoSize = true;
        this.lblAiTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblAiTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblAiTitle.Location = new System.Drawing.Point(44, 16);
        this.lblAiTitle.Name = "lblAiTitle";
        this.lblAiTitle.Size = new System.Drawing.Size(99, 17);
        this.lblAiTitle.TabIndex = 1;
        this.lblAiTitle.Text = "AI descriptions";

        // 
        // lblAiDesc
        // 
        this.lblAiDesc.AutoSize = true;
        this.lblAiDesc.Font = new System.Drawing.Font("Segoe UI", 8F);
        this.lblAiDesc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblAiDesc.Location = new System.Drawing.Point(44, 38);
        this.lblAiDesc.Name = "lblAiDesc";
        this.lblAiDesc.Size = new System.Drawing.Size(149, 13);
        this.lblAiDesc.TabIndex = 2;
        this.lblAiDesc.Text = "Optional Gemini summaries";

        // 
        // chkAiDesc
        // 
        this.chkAiDesc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.chkAiDesc.AutoSize = true;
        this.chkAiDesc.Location = new System.Drawing.Point(294, 26);
        this.chkAiDesc.Name = "chkAiDesc";
        this.chkAiDesc.Size = new System.Drawing.Size(15, 14);
        this.chkAiDesc.TabIndex = 3;
        this.chkAiDesc.UseVisualStyleBackColor = true;

        // 
        // cardTags
        // 
        this.cardTags.BackColor = System.Drawing.Color.White;
        this.cardTags.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.cardTags.Controls.Add(this.lblTagsIcon);
        this.cardTags.Controls.Add(this.lblTagsTitle);
        this.cardTags.Controls.Add(this.lblTagsDesc);
        this.cardTags.Controls.Add(this.chkTags);
        this.cardTags.Cursor = System.Windows.Forms.Cursors.Hand;
        this.cardTags.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardTags.Location = new System.Drawing.Point(670, 0);
        this.cardTags.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.cardTags.Name = "cardTags";
        this.cardTags.Size = new System.Drawing.Size(326, 76);
        this.cardTags.TabIndex = 2;
        this.cardTags.Click += new System.EventHandler(this.cardTags_Click);

        // 
        // lblTagsIcon
        // 
        this.lblTagsIcon.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.lblTagsIcon.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblTagsIcon.Location = new System.Drawing.Point(12, 22);
        this.lblTagsIcon.Name = "lblTagsIcon";
        this.lblTagsIcon.Size = new System.Drawing.Size(26, 26);
        this.lblTagsIcon.TabIndex = 0;
        this.lblTagsIcon.Text = "📁";

        // 
        // lblTagsTitle
        // 
        this.lblTagsTitle.AutoSize = true;
        this.lblTagsTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblTagsTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblTagsTitle.Location = new System.Drawing.Point(44, 16);
        this.lblTagsTitle.Name = "lblTagsTitle";
        this.lblTagsTitle.Size = new System.Drawing.Size(35, 17);
        this.lblTagsTitle.TabIndex = 1;
        this.lblTagsTitle.Text = "Tags";

        // 
        // lblTagsDesc
        // 
        this.lblTagsDesc.AutoSize = true;
        this.lblTagsDesc.Font = new System.Drawing.Font("Segoe UI", 8F);
        this.lblTagsDesc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblTagsDesc.Location = new System.Drawing.Point(44, 38);
        this.lblTagsDesc.Name = "lblTagsDesc";
        this.lblTagsDesc.Size = new System.Drawing.Size(95, 13);
        this.lblTagsDesc.TabIndex = 2;
        this.lblTagsDesc.Text = "Labels you added";

        // 
        // chkTags
        // 
        this.chkTags.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.chkTags.AutoSize = true;
        this.chkTags.Location = new System.Drawing.Point(298, 26);
        this.chkTags.Name = "chkTags";
        this.chkTags.Size = new System.Drawing.Size(15, 14);
        this.chkTags.TabIndex = 3;
        this.chkTags.UseVisualStyleBackColor = true;

        // 
        // recentSearchesHeaderPanel
        // 
        this.recentSearchesHeaderPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.recentSearchesHeaderPanel.Controls.Add(this.lblRecentTitle);
        this.recentSearchesHeaderPanel.Controls.Add(this.lnkClearHistory);
        this.recentSearchesHeaderPanel.Location = new System.Drawing.Point(36, 318);
        this.recentSearchesHeaderPanel.Name = "recentSearchesHeaderPanel";
        this.recentSearchesHeaderPanel.Size = new System.Drawing.Size(996, 30);
        this.recentSearchesHeaderPanel.TabIndex = 6;

        // 
        // lblRecentTitle
        // 
        this.lblRecentTitle.AutoSize = true;
        this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblRecentTitle.Location = new System.Drawing.Point(0, 4);
        this.lblRecentTitle.Name = "lblRecentTitle";
        this.lblRecentTitle.Size = new System.Drawing.Size(120, 20);
        this.lblRecentTitle.TabIndex = 0;
        this.lblRecentTitle.Text = "Recent searches";

        // 
        // lnkClearHistory
        // 
        this.lnkClearHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lnkClearHistory.AutoSize = true;
        this.lnkClearHistory.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lnkClearHistory.LinkColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lnkClearHistory.Location = new System.Drawing.Point(920, 8);
        this.lnkClearHistory.Name = "lnkClearHistory";
        this.lnkClearHistory.Size = new System.Drawing.Size(73, 15);
        this.lnkClearHistory.TabIndex = 1;
        this.lnkClearHistory.TabStop = true;
        this.lnkClearHistory.Text = "Clear history";
        this.lnkClearHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkClearHistory_LinkClicked);

        // 
        // recentListPanel
        // 
        this.recentListPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.recentListPanel.BackColor = System.Drawing.Color.White;
        this.recentListPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.recentListPanel.Controls.Add(this.rowRecent1);
        this.recentListPanel.Controls.Add(this.rowRecent2);
        this.recentListPanel.Controls.Add(this.rowRecent3);
        this.recentListPanel.Location = new System.Drawing.Point(36, 352);
        this.recentListPanel.Name = "recentListPanel";
        this.recentListPanel.Size = new System.Drawing.Size(996, 126);
        this.recentListPanel.TabIndex = 7;

        // 
        // rowRecent1
        // 
        this.rowRecent1.Controls.Add(this.lblClock1);
        this.rowRecent1.Controls.Add(this.lblRecentText1);
        this.rowRecent1.Controls.Add(this.lblRecentCount1);
        this.rowRecent1.Cursor = System.Windows.Forms.Cursors.Hand;
        this.rowRecent1.Dock = System.Windows.Forms.DockStyle.Top;
        this.rowRecent1.Location = new System.Drawing.Point(0, 0);
        this.rowRecent1.Name = "rowRecent1";
        this.rowRecent1.Size = new System.Drawing.Size(994, 42);
        this.rowRecent1.TabIndex = 0;
        this.rowRecent1.Click += new System.EventHandler(this.rowRecent1_Click);

        // 
        // lblClock1
        // 
        this.lblClock1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblClock1.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        this.lblClock1.Location = new System.Drawing.Point(12, 11);
        this.lblClock1.Name = "lblClock1";
        this.lblClock1.Size = new System.Drawing.Size(20, 20);
        this.lblClock1.TabIndex = 0;
        this.lblClock1.Text = "🕒";

        // 
        // lblRecentText1
        // 
        this.lblRecentText1.AutoSize = true;
        this.lblRecentText1.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblRecentText1.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblRecentText1.Location = new System.Drawing.Point(38, 13);
        this.lblRecentText1.Name = "lblRecentText1";
        this.lblRecentText1.Size = new System.Drawing.Size(161, 15);
        this.lblRecentText1.TabIndex = 1;
        this.lblRecentText1.Text = "database normalization notes";

        // 
        // lblRecentCount1
        // 
        this.lblRecentCount1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblRecentCount1.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblRecentCount1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblRecentCount1.Location = new System.Drawing.Point(880, 12);
        this.lblRecentCount1.Name = "lblRecentCount1";
        this.lblRecentCount1.Size = new System.Drawing.Size(100, 18);
        this.lblRecentCount1.TabIndex = 2;
        this.lblRecentCount1.Text = "2 results  >";
        this.lblRecentCount1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // 
        // rowRecent2
        // 
        this.rowRecent2.Controls.Add(this.lblClock2);
        this.rowRecent2.Controls.Add(this.lblRecentText2);
        this.rowRecent2.Controls.Add(this.lblRecentCount2);
        this.rowRecent2.Cursor = System.Windows.Forms.Cursors.Hand;
        this.rowRecent2.Dock = System.Windows.Forms.DockStyle.Top;
        this.rowRecent2.Location = new System.Drawing.Point(0, 42);
        this.rowRecent2.Name = "rowRecent2";
        this.rowRecent2.Size = new System.Drawing.Size(994, 42);
        this.rowRecent2.TabIndex = 1;
        this.rowRecent2.Click += new System.EventHandler(this.rowRecent2_Click);

        // 
        // lblClock2
        // 
        this.lblClock2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblClock2.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        this.lblClock2.Location = new System.Drawing.Point(12, 11);
        this.lblClock2.Name = "lblClock2";
        this.lblClock2.Size = new System.Drawing.Size(20, 20);
        this.lblClock2.TabIndex = 0;
        this.lblClock2.Text = "🕒";

        // 
        // lblRecentText2
        // 
        this.lblRecentText2.AutoSize = true;
        this.lblRecentText2.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblRecentText2.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblRecentText2.Location = new System.Drawing.Point(38, 13);
        this.lblRecentText2.Name = "lblRecentText2";
        this.lblRecentText2.Size = new System.Drawing.Size(125, 15);
        this.lblRecentText2.TabIndex = 1;
        this.lblRecentText2.Text = "meeting Thursday 2pm";

        // 
        // lblRecentCount2
        // 
        this.lblRecentCount2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblRecentCount2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblRecentCount2.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblRecentCount2.Location = new System.Drawing.Point(880, 12);
        this.lblRecentCount2.Name = "lblRecentCount2";
        this.lblRecentCount2.Size = new System.Drawing.Size(100, 18);
        this.lblRecentCount2.TabIndex = 2;
        this.lblRecentCount2.Text = "3 results  >";
        this.lblRecentCount2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // 
        // rowRecent3
        // 
        this.rowRecent3.Controls.Add(this.lblClock3);
        this.rowRecent3.Controls.Add(this.lblRecentText3);
        this.rowRecent3.Controls.Add(this.lblRecentCount3);
        this.rowRecent3.Cursor = System.Windows.Forms.Cursors.Hand;
        this.rowRecent3.Dock = System.Windows.Forms.DockStyle.Top;
        this.rowRecent3.Location = new System.Drawing.Point(0, 84);
        this.rowRecent3.Name = "rowRecent3";
        this.rowRecent3.Size = new System.Drawing.Size(994, 42);
        this.rowRecent3.TabIndex = 2;
        this.rowRecent3.Click += new System.EventHandler(this.rowRecent3_Click);

        // 
        // lblClock3
        // 
        this.lblClock3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblClock3.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        this.lblClock3.Location = new System.Drawing.Point(12, 11);
        this.lblClock3.Name = "lblClock3";
        this.lblClock3.Size = new System.Drawing.Size(20, 20);
        this.lblClock3.TabIndex = 0;
        this.lblClock3.Text = "🕒";

        // 
        // lblRecentText3
        // 
        this.lblRecentText3.AutoSize = true;
        this.lblRecentText3.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblRecentText3.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblRecentText3.Location = new System.Drawing.Point(38, 13);
        this.lblRecentText3.Name = "lblRecentText3";
        this.lblRecentText3.Size = new System.Drawing.Size(101, 15);
        this.lblRecentText3.TabIndex = 1;
        this.lblRecentText3.Text = "blue login screen";

        // 
        // lblRecentCount3
        // 
        this.lblRecentCount3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblRecentCount3.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblRecentCount3.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblRecentCount3.Location = new System.Drawing.Point(880, 12);
        this.lblRecentCount3.Name = "lblRecentCount3";
        this.lblRecentCount3.Size = new System.Drawing.Size(100, 18);
        this.lblRecentCount3.TabIndex = 2;
        this.lblRecentCount3.Text = "4 results  >";
        this.lblRecentCount3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // 
        // privacyBanner
        // 
        this.privacyBanner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.privacyBanner.BackColor = System.Drawing.Color.FromArgb(240, 253, 244);
        this.privacyBanner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.privacyBanner.Controls.Add(this.lblPrivacyCheck);
        this.privacyBanner.Controls.Add(this.lblPrivacyTitle);
        this.privacyBanner.Controls.Add(this.lblPrivacySub);
        this.privacyBanner.Location = new System.Drawing.Point(36, 498);
        this.privacyBanner.Name = "privacyBanner";
        this.privacyBanner.Size = new System.Drawing.Size(996, 48);
        this.privacyBanner.TabIndex = 8;

        // 
        // lblPrivacyCheck
        // 
        this.lblPrivacyCheck.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblPrivacyCheck.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
        this.lblPrivacyCheck.Location = new System.Drawing.Point(12, 12);
        this.lblPrivacyCheck.Name = "lblPrivacyCheck";
        this.lblPrivacyCheck.Size = new System.Drawing.Size(20, 24);
        this.lblPrivacyCheck.TabIndex = 0;
        this.lblPrivacyCheck.Text = "✓";
        this.lblPrivacyCheck.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // 
        // lblPrivacyTitle
        // 
        this.lblPrivacyTitle.AutoSize = true;
        this.lblPrivacyTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblPrivacyTitle.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
        this.lblPrivacyTitle.Location = new System.Drawing.Point(36, 9);
        this.lblPrivacyTitle.Name = "lblPrivacyTitle";
        this.lblPrivacyTitle.Size = new System.Drawing.Size(168, 15);
        this.lblPrivacyTitle.TabIndex = 1;
        this.lblPrivacyTitle.Text = "OCR search is private by default";

        // 
        // lblPrivacySub
        // 
        this.lblPrivacySub.AutoSize = true;
        this.lblPrivacySub.Font = new System.Drawing.Font("Segoe UI", 8F);
        this.lblPrivacySub.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
        this.lblPrivacySub.Location = new System.Drawing.Point(36, 26);
        this.lblPrivacySub.Name = "lblPrivacySub";
        this.lblPrivacySub.Size = new System.Drawing.Size(222, 13);
        this.lblPrivacySub.TabIndex = 2;
        this.lblPrivacySub.Text = "Your index and searches stay on this computer.";

        // 
        // lblResultsHeader
        // 
        this.lblResultsHeader.AutoSize = true;
        this.lblResultsHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblResultsHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblResultsHeader.Location = new System.Drawing.Point(36, 564);
        this.lblResultsHeader.Name = "lblResultsHeader";
        this.lblResultsHeader.Size = new System.Drawing.Size(107, 20);
        this.lblResultsHeader.TabIndex = 9;
        this.lblResultsHeader.Text = "Search results";
        this.lblResultsHeader.Visible = false;

        // 
        // resultsPanel
        // 
        this.resultsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.resultsPanel.AutoSize = true;
        this.resultsPanel.Location = new System.Drawing.Point(36, 592);
        this.resultsPanel.Name = "resultsPanel";
        this.resultsPanel.Size = new System.Drawing.Size(996, 120);
        this.resultsPanel.TabIndex = 10;
        this.resultsPanel.Visible = false;

        // 
        // SmartSearchForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.ClientSize = new System.Drawing.Size(1280, 768);
        this.Controls.Add(this.mainPanel);
        this.Controls.Add(this.sidebarPanel);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize = new System.Drawing.Size(1024, 700);
        this.Name = "SmartSearchForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "RecallFrame - Smart Search";
        this.sidebarPanel.ResumeLayout(false);
        this.sidebarPanel.PerformLayout();
        this.sidebarBottomPanel.ResumeLayout(false);
        this.sidebarBottomPanel.PerformLayout();
        this.mainPanel.ResumeLayout(false);
        this.mainPanel.PerformLayout();
        this.searchCard.ResumeLayout(false);
        this.searchCard.PerformLayout();
        this.searchInCardsLayout.ResumeLayout(false);
        this.cardTitle.ResumeLayout(false);
        this.cardTitle.PerformLayout();
        this.cardOcr.ResumeLayout(false);
        this.cardOcr.PerformLayout();
        this.cardAi.ResumeLayout(false);
        this.cardAi.PerformLayout();
        this.cardTags.ResumeLayout(false);
        this.cardTags.PerformLayout();
        this.recentSearchesHeaderPanel.ResumeLayout(false);
        this.recentSearchesHeaderPanel.PerformLayout();
        this.recentListPanel.ResumeLayout(false);
        this.rowRecent1.ResumeLayout(false);
        this.rowRecent1.PerformLayout();
        this.rowRecent2.ResumeLayout(false);
        this.rowRecent2.PerformLayout();
        this.rowRecent3.ResumeLayout(false);
        this.rowRecent3.PerformLayout();
        this.privacyBanner.ResumeLayout(false);
        this.privacyBanner.PerformLayout();
        this.ResumeLayout(false);
    }
}
