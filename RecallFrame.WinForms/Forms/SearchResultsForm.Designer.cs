namespace RecallFrame.WinForms.Forms;

partial class SearchResultsForm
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

    // Main Panel
    private System.Windows.Forms.Panel mainPanel;
    private System.Windows.Forms.Panel topBarPanel;
    private System.Windows.Forms.Button btnBack;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSubTitle;

    // Filter & Search bar
    private System.Windows.Forms.Panel filterBarPanel;
    private System.Windows.Forms.Panel searchInputCard;
    private System.Windows.Forms.Label lblSearchIcon;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.Label chipOcrFilter;
    private System.Windows.Forms.Label chipDateFilter;
    private System.Windows.Forms.Label lblSortRelevance;

    // Results container
    private System.Windows.Forms.FlowLayoutPanel resultsListPanel;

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

        this.filterBarPanel = new System.Windows.Forms.Panel();
        this.searchInputCard = new System.Windows.Forms.Panel();
        this.lblSearchIcon = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.btnSearch = new System.Windows.Forms.Button();
        this.chipOcrFilter = new System.Windows.Forms.Label();
        this.chipDateFilter = new System.Windows.Forms.Label();
        this.lblSortRelevance = new System.Windows.Forms.Label();

        this.resultsListPanel = new System.Windows.Forms.FlowLayoutPanel();

        this.sidebarPanel.SuspendLayout();
        this.sidebarBottomPanel.SuspendLayout();
        this.mainPanel.SuspendLayout();
        this.topBarPanel.SuspendLayout();
        this.filterBarPanel.SuspendLayout();
        this.searchInputCard.SuspendLayout();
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
        // btnNavSearch (Active on Search Results)
        // 
        this.btnNavSearch.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
        this.btnNavSearch.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavSearch.FlatAppearance.BorderSize = 0;
        this.btnNavSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnNavSearch.ForeColor = System.Drawing.Color.FromArgb(15, 98, 254);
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
        this.mainPanel.AutoScroll = true;
        this.mainPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.mainPanel.Controls.Add(this.topBarPanel);
        this.mainPanel.Controls.Add(this.filterBarPanel);
        this.mainPanel.Controls.Add(this.resultsListPanel);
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
        this.btnBack.AccessibleName = "Return to previous page";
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
        this.lblTitle.Size = new System.Drawing.Size(161, 30);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Search Results";

        // 
        // lblSubTitle
        // 
        this.lblSubTitle.AutoSize = true;
        this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblSubTitle.Location = new System.Drawing.Point(50, 34);
        this.lblSubTitle.Name = "lblSubTitle";
        this.lblSubTitle.Size = new System.Drawing.Size(176, 15);
        this.lblSubTitle.TabIndex = 2;
        this.lblSubTitle.Text = "4 matches for \"project meeting\"";

        // 
        // filterBarPanel
        // 
        this.filterBarPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.filterBarPanel.Controls.Add(this.searchInputCard);
        this.filterBarPanel.Controls.Add(this.chipOcrFilter);
        this.filterBarPanel.Controls.Add(this.chipDateFilter);
        this.filterBarPanel.Controls.Add(this.lblSortRelevance);
        this.filterBarPanel.Location = new System.Drawing.Point(28, 86);
        this.filterBarPanel.Name = "filterBarPanel";
        this.filterBarPanel.Size = new System.Drawing.Size(1014, 44);
        this.filterBarPanel.TabIndex = 1;

        // 
        // searchInputCard
        // 
        this.searchInputCard.BackColor = System.Drawing.Color.White;
        this.searchInputCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.searchInputCard.Controls.Add(this.lblSearchIcon);
        this.searchInputCard.Controls.Add(this.txtSearch);
        this.searchInputCard.Controls.Add(this.btnSearch);
        this.searchInputCard.Location = new System.Drawing.Point(0, 0);
        this.searchInputCard.Name = "searchInputCard";
        this.searchInputCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.searchInputCard.Size = new System.Drawing.Size(1014, 44);
        this.searchInputCard.TabIndex = 0;

        // 
        // lblSearchIcon
        // 
        this.lblSearchIcon.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.lblSearchIcon.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        this.lblSearchIcon.Location = new System.Drawing.Point(10, 8);
        this.lblSearchIcon.Name = "lblSearchIcon";
        this.lblSearchIcon.Size = new System.Drawing.Size(24, 24);
        this.lblSearchIcon.TabIndex = 0;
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
        this.txtSearch.Size = new System.Drawing.Size(888, 19);
        this.txtSearch.TabIndex = 1;
        this.txtSearch.PlaceholderText = "";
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
        this.btnSearch.Location = new System.Drawing.Point(934, 3);
        this.btnSearch.Name = "btnSearch";
        this.btnSearch.Size = new System.Drawing.Size(74, 36);
        this.btnSearch.TabIndex = 2;
        this.btnSearch.Text = "Search";
        this.btnSearch.UseVisualStyleBackColor = false;
        this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

        //
        // chipOcrFilter
        // 
        this.chipOcrFilter.AutoSize = true;
        this.chipOcrFilter.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
        this.chipOcrFilter.Cursor = System.Windows.Forms.Cursors.Hand;
        this.chipOcrFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.chipOcrFilter.ForeColor = System.Drawing.Color.FromArgb(3, 105, 161);
        this.chipOcrFilter.Location = new System.Drawing.Point(395, 10);
        this.chipOcrFilter.Name = "chipOcrFilter";
        this.chipOcrFilter.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.chipOcrFilter.Size = new System.Drawing.Size(76, 23);
        this.chipOcrFilter.TabIndex = 1;
        this.chipOcrFilter.Text = "OCR text  ✕";

        // 
        // chipDateFilter
        // 
        this.chipDateFilter.AutoSize = true;
        this.chipDateFilter.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        this.chipDateFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.chipDateFilter.Cursor = System.Windows.Forms.Cursors.Hand;
        this.chipDateFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.chipDateFilter.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
        this.chipDateFilter.Location = new System.Drawing.Point(480, 10);
        this.chipDateFilter.Name = "chipDateFilter";
        this.chipDateFilter.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.chipDateFilter.Size = new System.Drawing.Size(75, 25);
        this.chipDateFilter.TabIndex = 2;
        this.chipDateFilter.Text = "Any date  >";

        // 
        // lblSortRelevance
        // 
        this.lblSortRelevance.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblSortRelevance.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblSortRelevance.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblSortRelevance.Location = new System.Drawing.Point(860, 12);
        this.lblSortRelevance.Name = "lblSortRelevance";
        this.lblSortRelevance.Size = new System.Drawing.Size(150, 18);
        this.lblSortRelevance.TabIndex = 3;
        this.lblSortRelevance.Text = "Sorted by relevance";
        this.lblSortRelevance.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // 
        // resultsListPanel
        // 
        this.resultsListPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.resultsListPanel.AutoScroll = true;
        this.resultsListPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.resultsListPanel.Location = new System.Drawing.Point(28, 142);
        this.resultsListPanel.Name = "resultsListPanel";
        this.resultsListPanel.Size = new System.Drawing.Size(1014, 602);
        this.resultsListPanel.TabIndex = 2;
        this.resultsListPanel.WrapContents = false;

        // 
        // SearchResultsForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.ClientSize = new System.Drawing.Size(1280, 768);
        this.Controls.Add(this.mainPanel);
        this.Controls.Add(this.sidebarPanel);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.Name = "SearchResultsForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "RecallFrame - Search Results";
        this.sidebarPanel.ResumeLayout(false);
        this.sidebarPanel.PerformLayout();
        this.sidebarBottomPanel.ResumeLayout(false);
        this.sidebarBottomPanel.PerformLayout();
        this.mainPanel.ResumeLayout(false);
        this.topBarPanel.ResumeLayout(false);
        this.topBarPanel.PerformLayout();
        this.filterBarPanel.ResumeLayout(false);
        this.filterBarPanel.PerformLayout();
        this.searchInputCard.ResumeLayout(false);
        this.searchInputCard.PerformLayout();
        this.ResumeLayout(false);
    }
}
