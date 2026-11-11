namespace RecallFrame.WinForms.Forms;

partial class HomeForm
{
    private System.ComponentModel.IContainer components = null!;
    private System.Windows.Forms.Panel sidebarPanel;
    private System.Windows.Forms.Label lblBrand;
    private System.Windows.Forms.Label lblSubBrand;
    private System.Windows.Forms.Label lblLibraryHeader;
    private System.Windows.Forms.Button btnNavHome;
    private System.Windows.Forms.Button btnNavSearch;
    private System.Windows.Forms.Button btnNavSettings;
    private System.Windows.Forms.Label lblStatusReady;
    private System.Windows.Forms.Label lblStatusLocalLib;

    private System.Windows.Forms.Panel mainContentPanel;
    private System.Windows.Forms.Panel scrollableBody;
    private System.Windows.Forms.Label lblWorkspace;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSubTitle;
    private System.Windows.Forms.FlowLayoutPanel buttonsPanel;
    private System.Windows.Forms.Button btnSources;
    private System.Windows.Forms.Button btnSyncNow;
    private System.Windows.Forms.Panel searchContainer;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Panel pnlBanner;
    private System.Windows.Forms.Label lblBanner;
    private System.Windows.Forms.Label lblRecentHeader;
    private System.Windows.Forms.Label lblRecentCount;
    private System.Windows.Forms.TableLayoutPanel gridPanel;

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
        this.components = new System.ComponentModel.Container();
        this.sidebarPanel = new System.Windows.Forms.Panel();
        this.lblBrand = new System.Windows.Forms.Label();
        this.lblSubBrand = new System.Windows.Forms.Label();
        this.lblLibraryHeader = new System.Windows.Forms.Label();
        this.btnNavHome = new System.Windows.Forms.Button();
        this.btnNavSearch = new System.Windows.Forms.Button();
        this.btnNavSettings = new System.Windows.Forms.Button();
        this.lblStatusReady = new System.Windows.Forms.Label();
        this.lblStatusLocalLib = new System.Windows.Forms.Label();

        this.mainContentPanel = new System.Windows.Forms.Panel();
        this.scrollableBody = new System.Windows.Forms.Panel();
        this.lblWorkspace = new System.Windows.Forms.Label();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblSubTitle = new System.Windows.Forms.Label();
        this.buttonsPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.btnSources = new System.Windows.Forms.Button();
        this.btnSyncNow = new System.Windows.Forms.Button();
        this.searchContainer = new System.Windows.Forms.Panel();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.pnlBanner = new System.Windows.Forms.Panel();
        this.lblBanner = new System.Windows.Forms.Label();
        this.lblRecentHeader = new System.Windows.Forms.Label();
        this.lblRecentCount = new System.Windows.Forms.Label();
        this.gridPanel = new System.Windows.Forms.TableLayoutPanel();

        this.sidebarPanel.SuspendLayout();
        this.mainContentPanel.SuspendLayout();
        this.scrollableBody.SuspendLayout();
        this.buttonsPanel.SuspendLayout();
        this.searchContainer.SuspendLayout();
        this.pnlBanner.SuspendLayout();
        this.SuspendLayout();

        // 
        // sidebarPanel
        // 
        this.sidebarPanel.BackColor = System.Drawing.Color.White;
        this.sidebarPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.sidebarPanel.Controls.Add(this.lblBrand);
        this.sidebarPanel.Controls.Add(this.lblSubBrand);
        this.sidebarPanel.Controls.Add(this.lblLibraryHeader);
        this.sidebarPanel.Controls.Add(this.btnNavHome);
        this.sidebarPanel.Controls.Add(this.btnNavSearch);
        this.sidebarPanel.Controls.Add(this.btnNavSettings);
        this.sidebarPanel.Controls.Add(this.lblStatusReady);
        this.sidebarPanel.Controls.Add(this.lblStatusLocalLib);
        this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
        this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
        this.sidebarPanel.Name = "sidebarPanel";
        this.sidebarPanel.Padding = new System.Windows.Forms.Padding(16);
        this.sidebarPanel.Size = new System.Drawing.Size(220, 761);
        this.sidebarPanel.TabIndex = 0;

        // 
        // lblBrand
        // 
        this.lblBrand.AutoSize = true;
        this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(29, 78, 216);
        this.lblBrand.Location = new System.Drawing.Point(16, 16);
        this.lblBrand.Name = "lblBrand";
        this.lblBrand.Size = new System.Drawing.Size(130, 28);
        this.lblBrand.TabIndex = 0;
        this.lblBrand.Text = "RecallFrame";

        // 
        // lblSubBrand
        // 
        this.lblSubBrand.AutoSize = true;
        this.lblSubBrand.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblSubBrand.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblSubBrand.Location = new System.Drawing.Point(17, 44);
        this.lblSubBrand.Name = "lblSubBrand";
        this.lblSubBrand.Size = new System.Drawing.Size(139, 15);
        this.lblSubBrand.TabIndex = 1;
        this.lblSubBrand.Text = "Smart Screenshot Search";

        // 
        // lblLibraryHeader
        // 
        this.lblLibraryHeader.AutoSize = true;
        this.lblLibraryHeader.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
        this.lblLibraryHeader.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        this.lblLibraryHeader.Location = new System.Drawing.Point(16, 85);
        this.lblLibraryHeader.Name = "lblLibraryHeader";
        this.lblLibraryHeader.Size = new System.Drawing.Size(49, 12);
        this.lblLibraryHeader.TabIndex = 2;
        this.lblLibraryHeader.Text = "LIBRARY";

        // 
        // btnNavHome
        // 
        this.btnNavHome.BackColor = System.Drawing.Color.FromArgb(232, 240, 254);
        this.btnNavHome.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavHome.FlatAppearance.BorderSize = 0;
        this.btnNavHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavHome.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnNavHome.ForeColor = System.Drawing.Color.FromArgb(29, 78, 216);
        this.btnNavHome.Location = new System.Drawing.Point(12, 108);
        this.btnNavHome.Name = "btnNavHome";
        this.btnNavHome.Size = new System.Drawing.Size(196, 36);
        this.btnNavHome.TabIndex = 3;
        this.btnNavHome.Text = "⌂  Home";
        this.btnNavHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavHome.UseVisualStyleBackColor = false;

        // 
        // btnNavSearch
        // 
        this.btnNavSearch.BackColor = System.Drawing.Color.White;
        this.btnNavSearch.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavSearch.FlatAppearance.BorderSize = 0;
        this.btnNavSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.btnNavSearch.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.btnNavSearch.Location = new System.Drawing.Point(12, 148);
        this.btnNavSearch.Name = "btnNavSearch";
        this.btnNavSearch.Size = new System.Drawing.Size(196, 36);
        this.btnNavSearch.TabIndex = 4;
        this.btnNavSearch.Text = "🔍  Search";
        this.btnNavSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavSearch.UseVisualStyleBackColor = true;
        this.btnNavSearch.Click += new System.EventHandler(this.btnNavSearch_Click);

        // 
        // btnNavSettings
        // 
        this.btnNavSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.btnNavSettings.BackColor = System.Drawing.Color.White;
        this.btnNavSettings.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavSettings.FlatAppearance.BorderSize = 0;
        this.btnNavSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavSettings.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.btnNavSettings.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.btnNavSettings.Location = new System.Drawing.Point(12, 660);
        this.btnNavSettings.Name = "btnNavSettings";
        this.btnNavSettings.Size = new System.Drawing.Size(196, 36);
        this.btnNavSettings.TabIndex = 5;
        this.btnNavSettings.Text = "⚙  Settings";
        this.btnNavSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavSettings.UseVisualStyleBackColor = true;
        this.btnNavSettings.Click += new System.EventHandler(this.btnNavSettings_Click);

        // 
        // lblStatusReady
        // 
        this.lblStatusReady.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblStatusReady.AutoSize = true;
        this.lblStatusReady.Font = new System.Drawing.Font("Segoe UI", 8F);
        this.lblStatusReady.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        this.lblStatusReady.Location = new System.Drawing.Point(14, 706);
        this.lblStatusReady.Name = "lblStatusReady";
        this.lblStatusReady.Size = new System.Drawing.Size(112, 13);
        this.lblStatusReady.TabIndex = 6;
        this.lblStatusReady.Text = "Ready · 3 screenshots";

        // 
        // lblStatusLocalLib
        // 
        this.lblStatusLocalLib.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblStatusLocalLib.AutoSize = true;
        this.lblStatusLocalLib.Font = new System.Drawing.Font("Segoe UI", 7.5F);
        this.lblStatusLocalLib.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        this.lblStatusLocalLib.Location = new System.Drawing.Point(14, 724);
        this.lblStatusLocalLib.Name = "lblStatusLocalLib";
        this.lblStatusLocalLib.Size = new System.Drawing.Size(63, 12);
        this.lblStatusLocalLib.TabIndex = 7;
        this.lblStatusLocalLib.Text = "Local library";

        // 
        // mainContentPanel
        // 
        this.mainContentPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.mainContentPanel.Controls.Add(this.scrollableBody);
        this.mainContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.mainContentPanel.Location = new System.Drawing.Point(220, 0);
        this.mainContentPanel.Name = "mainContentPanel";
        this.mainContentPanel.Size = new System.Drawing.Size(1044, 761);
        this.mainContentPanel.TabIndex = 1;

        // 
        // scrollableBody
        // 
        this.scrollableBody.AutoScroll = true;
        this.scrollableBody.Controls.Add(this.lblWorkspace);
        this.scrollableBody.Controls.Add(this.lblTitle);
        this.scrollableBody.Controls.Add(this.lblSubTitle);
        this.scrollableBody.Controls.Add(this.buttonsPanel);
        this.scrollableBody.Controls.Add(this.searchContainer);
        this.scrollableBody.Controls.Add(this.pnlBanner);
        this.scrollableBody.Controls.Add(this.lblRecentHeader);
        this.scrollableBody.Controls.Add(this.lblRecentCount);
        this.scrollableBody.Controls.Add(this.gridPanel);
        this.scrollableBody.Dock = System.Windows.Forms.DockStyle.Fill;
        this.scrollableBody.Location = new System.Drawing.Point(0, 0);
        this.scrollableBody.Name = "scrollableBody";
        this.scrollableBody.Padding = new System.Windows.Forms.Padding(32, 24, 32, 24);
        this.scrollableBody.Size = new System.Drawing.Size(1044, 761);
        this.scrollableBody.TabIndex = 0;

        // 
        // lblWorkspace
        // 
        this.lblWorkspace.AutoSize = true;
        this.lblWorkspace.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        this.lblWorkspace.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
        this.lblWorkspace.Location = new System.Drawing.Point(32, 24);
        this.lblWorkspace.Name = "lblWorkspace";
        this.lblWorkspace.Size = new System.Drawing.Size(155, 13);
        this.lblWorkspace.TabIndex = 0;
        this.lblWorkspace.Text = "RECALLFRAME WORKSPACE";

        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblTitle.Location = new System.Drawing.Point(30, 44);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(110, 45);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Home";

        // 
        // lblSubTitle
        // 
        this.lblSubTitle.AutoSize = true;
        this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblSubTitle.Location = new System.Drawing.Point(34, 90);
        this.lblSubTitle.Name = "lblSubTitle";
        this.lblSubTitle.Size = new System.Drawing.Size(262, 17);
        this.lblSubTitle.TabIndex = 2;
        this.lblSubTitle.Text = "Your recent screenshots, searchable in seconds.";

        // 
        // buttonsPanel
        // 
        this.buttonsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.buttonsPanel.Controls.Add(this.btnSources);
        this.buttonsPanel.Controls.Add(this.btnSyncNow);
        this.buttonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.buttonsPanel.Location = new System.Drawing.Point(620, 48);
        this.buttonsPanel.Name = "buttonsPanel";
        this.buttonsPanel.Size = new System.Drawing.Size(380, 45);
        this.buttonsPanel.TabIndex = 3;

        // 
        // btnSources
        // 
        this.btnSources.BackColor = System.Drawing.Color.FromArgb(29, 78, 216);
        this.btnSources.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSources.FlatAppearance.BorderSize = 0;
        this.btnSources.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSources.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnSources.ForeColor = System.Drawing.Color.White;
        this.btnSources.Location = new System.Drawing.Point(262, 0);
        this.btnSources.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.btnSources.Name = "btnSources";
        this.btnSources.Size = new System.Drawing.Size(110, 36);
        this.btnSources.TabIndex = 0;
        this.btnSources.Text = "Screenshot";
        this.btnSources.UseVisualStyleBackColor = false;
        this.btnSources.Click += new System.EventHandler(this.btnSources_Click);

        // 
        // btnSyncNow
        // 
        this.btnSyncNow.BackColor = System.Drawing.Color.White;
        this.btnSyncNow.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSyncNow.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        this.btnSyncNow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSyncNow.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnSyncNow.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.btnSyncNow.Location = new System.Drawing.Point(159, 0);
        this.btnSyncNow.Margin = new System.Windows.Forms.Padding(0);
        this.btnSyncNow.Name = "btnSyncNow";
        this.btnSyncNow.Size = new System.Drawing.Size(95, 36);
        this.btnSyncNow.TabIndex = 1;
        this.btnSyncNow.Text = "Sync now";
        this.btnSyncNow.UseVisualStyleBackColor = false;
        this.btnSyncNow.Click += new System.EventHandler(this.btnSyncNow_Click);

        // 
        // searchContainer
        // 
        this.searchContainer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.searchContainer.BackColor = System.Drawing.Color.White;
        this.searchContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.searchContainer.Controls.Add(this.txtSearch);
        this.searchContainer.Location = new System.Drawing.Point(34, 126);
        this.searchContainer.Name = "searchContainer";
        this.searchContainer.Padding = new System.Windows.Forms.Padding(1);
        this.searchContainer.Size = new System.Drawing.Size(960, 38);
        this.searchContainer.TabIndex = 4;

        // 
        // txtSearch
        // 
        this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.txtSearch.Location = new System.Drawing.Point(12, 8);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.PlaceholderText = "Search recent screenshots...";
        this.txtSearch.Size = new System.Drawing.Size(936, 19);
        this.txtSearch.TabIndex = 0;
        this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);

        // 
        // pnlBanner
        // 
        this.pnlBanner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlBanner.BackColor = System.Drawing.Color.FromArgb(234, 250, 241);
        this.pnlBanner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlBanner.Controls.Add(this.lblBanner);
        this.pnlBanner.Location = new System.Drawing.Point(34, 180);
        this.pnlBanner.Name = "pnlBanner";
        this.pnlBanner.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
        this.pnlBanner.Size = new System.Drawing.Size(960, 36);
        this.pnlBanner.TabIndex = 5;

        // 
        // lblBanner
        // 
        this.lblBanner.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblBanner.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblBanner.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
        this.lblBanner.Location = new System.Drawing.Point(12, 8);
        this.lblBanner.Name = "lblBanner";
        this.lblBanner.Size = new System.Drawing.Size(934, 18);
        this.lblBanner.TabIndex = 0;
        this.lblBanner.Text = "Local library ready · Showing 4 recent screenshots";
        this.lblBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblRecentHeader
        // 
        this.lblRecentHeader.AutoSize = true;
        this.lblRecentHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.lblRecentHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.lblRecentHeader.Location = new System.Drawing.Point(34, 234);
        this.lblRecentHeader.Name = "lblRecentHeader";
        this.lblRecentHeader.Size = new System.Drawing.Size(152, 21);
        this.lblRecentHeader.TabIndex = 6;
        this.lblRecentHeader.Text = "Recent screenshots";

        // 
        // lblRecentCount
        // 
        this.lblRecentCount.AutoSize = true;
        this.lblRecentCount.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblRecentCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblRecentCount.Location = new System.Drawing.Point(34, 258);
        this.lblRecentCount.Name = "lblRecentCount";
        this.lblRecentCount.Size = new System.Drawing.Size(126, 15);
        this.lblRecentCount.TabIndex = 7;
        this.lblRecentCount.Text = "4 recent screenshot(s)";

        // 
        // gridPanel
        // 
        this.gridPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.gridPanel.AutoSize = true;
        this.gridPanel.ColumnCount = 3;
        this.gridPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
        this.gridPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
        this.gridPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
        this.gridPanel.Location = new System.Drawing.Point(34, 285);
        this.gridPanel.Name = "gridPanel";
        this.gridPanel.RowCount = 2;
        this.gridPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
        this.gridPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
        this.gridPanel.Size = new System.Drawing.Size(960, 420);
        this.gridPanel.TabIndex = 8;

        // 
        // HomeForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.ClientSize = new System.Drawing.Size(1264, 761);
        this.Controls.Add(this.mainContentPanel);
        this.Controls.Add(this.sidebarPanel);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize = new System.Drawing.Size(1024, 700);
        this.Name = "HomeForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "RecallFrame";
        this.sidebarPanel.ResumeLayout(false);
        this.sidebarPanel.PerformLayout();
        this.mainContentPanel.ResumeLayout(false);
        this.scrollableBody.ResumeLayout(false);
        this.scrollableBody.PerformLayout();
        this.buttonsPanel.ResumeLayout(false);
        this.searchContainer.ResumeLayout(false);
        this.searchContainer.PerformLayout();
        this.pnlBanner.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
