namespace RecallFrame.WinForms.Forms.Platform
{
    partial class MainForm
    {

        private System.ComponentModel.IContainer components = null;
        private MenuStrip mainMenuStrip;
        private ToolStripMenuItem fileMenuItem;
        private ToolStripMenuItem closePageMenuItem;
        private ToolStripMenuItem navigateMenuItem;
        private ToolStripMenuItem screenshotSourcesMenuItem;
        private ToolStripMenuItem processingStatusMenuItem;
        private ToolStripMenuItem windowMenuItem;
        private ToolStripMenuItem cascadeWindowsMenuItem;
        private ToolStripMenuItem tileWindowsMenuItem;
        private ToolStripMenuItem helpMenuItem;
        private Panel sidebarPanel;
        private Panel sidebarLayout;
        private Splitter sidebarSplitter;//هذي تستخدم عشان السحب
        private Panel brandingPanel;
        private Panel navigationPanel;
        private Panel sidebarFooterPanel;
        private Label logoLabel;
        private Label taglineLabel;
        private Label librarySectionLabel;
        private Button homeButton;
        private Button searchButton;
        private Button processingButton;
        private Button collectionsButton;
        private Button favoritesButton;
        private Button statisticsButton;
        private Button sidebarCollapseButton;
        private Label statusLabel;
        private Label libraryStatusLabel;
        private Button sourcesButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }



        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            mainMenuStrip = new MenuStrip();
            fileMenuItem = new ToolStripMenuItem("File");
            closePageMenuItem = new ToolStripMenuItem("Close page", null, closePageMenuItem_Click) { ShortcutKeys = Keys.Control | Keys.W };
            navigateMenuItem = new ToolStripMenuItem("Navigate");
            screenshotSourcesMenuItem = new ToolStripMenuItem("Screenshot sources", null, screenshotSourcesMenuItem_Click);
            processingStatusMenuItem = new ToolStripMenuItem("Processing status", null, processingStatusMenuItem_Click);
            windowMenuItem = new ToolStripMenuItem("Window");
            cascadeWindowsMenuItem = new ToolStripMenuItem("Cascade", null, cascadeWindowsMenuItem_Click);
            tileWindowsMenuItem = new ToolStripMenuItem("Tile horizontally", null, tileWindowsMenuItem_Click);
            helpMenuItem = new ToolStripMenuItem("Help", null, helpMenuItem_Click);
            sidebarPanel = new Panel();
            sidebarLayout = new Panel();
            sidebarSplitter = new Splitter();
            brandingPanel = new Panel();
            navigationPanel = new Panel();
            sidebarFooterPanel = new Panel();
            logoLabel = new Label();
            taglineLabel = new Label();
            librarySectionLabel = new Label();
            homeButton = new Button { Name = "homeButton" };
            searchButton = new Button { Name = "searchButton" };
            processingButton = new Button { Name = "processingButton" };
            collectionsButton = new Button { Name = "collectionsButton" };

            favoritesButton = new Button { Name = "favoritesButton" };
            statisticsButton = new Button { Name = "statisticsButton" };
            sidebarCollapseButton = new Button { Name = "sidebarCollapseButton" };
            statusLabel = new Label();
            libraryStatusLabel = new Label();
            sourcesButton = new Button { Name = "sourcesButton" };

            mainMenuStrip.Items.AddRange(new ToolStripItem[] { fileMenuItem, navigateMenuItem, windowMenuItem, helpMenuItem });
            fileMenuItem.DropDownItems.Add(closePageMenuItem);
            navigateMenuItem.DropDownItems.AddRange(new ToolStripItem[] { screenshotSourcesMenuItem, processingStatusMenuItem });
            windowMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cascadeWindowsMenuItem, tileWindowsMenuItem });
            mainMenuStrip.Dock = DockStyle.Top;
            mainMenuStrip.Location = new Point(0, 0);
            mainMenuStrip.Size = new Size(1280, 25);
            mainMenuStrip.TabIndex = 0;

            sidebarPanel.BackColor = Color.FromArgb(245, 247, 250);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Padding = new Padding(0);
            sidebarPanel.AutoSize = false;
            sidebarPanel.Size = new Size(225, 742);
            sidebarPanel.TabIndex = 1;
            //تعديلات السحبة
            // Sidebar resize handle
            sidebarSplitter.Name = "sidebarSplitter";
            sidebarSplitter.Dock = DockStyle.Left;
            sidebarSplitter.Width = 8;
            sidebarSplitter.MinSize = 180;
            sidebarSplitter.MinExtra = 400;
            sidebarSplitter.BackColor = Color.FromArgb(204, 216, 233);
            sidebarSplitter.Cursor = Cursors.VSplit;
            sidebarSplitter.Visible = true;
            sidebarSplitter.SplitterMoving += SidebarSplitter_SplitterMoving;

            // Simple, explicit panel layout: positions are assigned in LayoutSidebarContents.
            sidebarLayout.Dock = DockStyle.Fill;
            sidebarLayout.Margin = Padding.Empty;
            sidebarLayout.Padding = Padding.Empty;
            sidebarPanel.Controls.Add(sidebarLayout);
            sidebarLayout.Controls.Add(brandingPanel);
            sidebarLayout.Controls.Add(navigationPanel);
            sidebarLayout.Controls.Add(sidebarFooterPanel);

            brandingPanel.Dock = DockStyle.None;
            brandingPanel.Margin = new Padding(0);
            brandingPanel.Padding = Padding.Empty;
            brandingPanel.Controls.Add(taglineLabel);
            brandingPanel.Controls.Add(logoLabel);
            logoLabel.AutoSize = false;
            logoLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            logoLabel.ForeColor = Color.FromArgb(36, 76, 128);
            logoLabel.Location = new Point(8, 5);
            logoLabel.Text = "RecallFrame";
            taglineLabel.AutoSize = false;
            taglineLabel.Font = new Font("Segoe UI", 8F);
            taglineLabel.ForeColor = Color.FromArgb(111, 126, 145);
            taglineLabel.Location = new Point(9, 34);
            taglineLabel.Text = "Smart Screenshot Search";

            navigationPanel.Dock = DockStyle.None;
            navigationPanel.Padding = Padding.Empty;
            navigationPanel.AutoScroll = false;
            navigationPanel.Controls.Add(librarySectionLabel);
            navigationPanel.Controls.Add(homeButton);
            navigationPanel.Controls.Add(searchButton);
            navigationPanel.Controls.Add(processingButton);
            navigationPanel.Controls.Add(collectionsButton);
            navigationPanel.Controls.Add(favoritesButton);
            navigationPanel.Controls.Add(statisticsButton);
            librarySectionLabel.AutoSize = false;
            librarySectionLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            librarySectionLabel.ForeColor = Color.FromArgb(139, 151, 166);
            librarySectionLabel.Margin = new Padding(8, 0, 0, 7);
            librarySectionLabel.Text = "LIBRARY";
            ConfigureNavButton(homeButton, "⌂   Home");
            ConfigureNavButton(searchButton, "⌕   Search");
            ConfigureNavButton(processingButton, "✦   AI Tools");
            ConfigureNavButton(collectionsButton, "□   Collections");
            ConfigureNavButton(favoritesButton, "☆   Favorites");
            ConfigureNavButton(statisticsButton, "▥   Statistics");

            sidebarFooterPanel.Dock = DockStyle.None;
            sidebarFooterPanel.Padding = Padding.Empty;
            sidebarFooterPanel.Controls.Add(libraryStatusLabel);
            sidebarFooterPanel.Controls.Add(statusLabel);
            sidebarFooterPanel.Controls.Add(sidebarCollapseButton);
            sidebarCollapseButton.Dock = DockStyle.None;
            sidebarCollapseButton.FlatStyle = FlatStyle.Flat;
            sidebarCollapseButton.FlatAppearance.BorderSize = 0;
            sidebarCollapseButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 240, 252);
            sidebarCollapseButton.BackColor = Color.Transparent;
            sidebarCollapseButton.ForeColor = Color.FromArgb(77, 91, 109);
            sidebarCollapseButton.Font = new Font("Segoe UI", 9F);
            sidebarCollapseButton.Height = 34;
            sidebarCollapseButton.Text = "⚙   Settings";
            sidebarCollapseButton.TextAlign = ContentAlignment.MiddleLeft;
            sidebarCollapseButton.Padding = new Padding(8, 0, 0, 0);
            statusLabel.AutoSize = false;
            statusLabel.Dock = DockStyle.None;
            statusLabel.Font = new Font("Segoe UI", 8F);
            statusLabel.ForeColor = Color.FromArgb(126, 140, 158);
            statusLabel.Height = 19;
            statusLabel.Text = "Local library";
            libraryStatusLabel.AutoSize = false;
            libraryStatusLabel.Dock = DockStyle.None;
            libraryStatusLabel.Font = new Font("Segoe UI", 8F);
            libraryStatusLabel.ForeColor = Color.FromArgb(126, 140, 158);
            libraryStatusLabel.Height = 19;
            libraryStatusLabel.Text = "Ready  •  248 screenshots";

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1280, 742);
            // The shell controls are inserted once below.
            IsMdiContainer = true;
            MainMenuStrip = mainMenuStrip;
            MinimumSize = new Size(960, 620);
            Name = "MainForm";
            Text = "RecallFrame";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;
            Controls.Add(sidebarPanel);
            Controls.Add(sidebarSplitter);
            Controls.Add(mainMenuStrip);
            ResumeLayout(false);
            PerformLayout();
        }

        private static void ConfigureNavButton(Button button, string text)
        {
            button.AutoSize = false;
            button.BackColor = Color.Transparent;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 240, 252);
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 9.5F);
            button.ForeColor = Color.FromArgb(70, 83, 101);
            button.Margin = new Padding(0, 0, 0, 3);
            button.Padding = new Padding(8, 0, 4, 0);
            button.Size = new Size(201, 34);
            button.TabStop = false;
            button.Text = text;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.UseVisualStyleBackColor = false;
        }
        private void SidebarSplitter_SplitterMoving(
      object? sender,
      SplitterEventArgs e)
        {
            int minimumWidth = (int)Math.Round(
                180F * DeviceDpi / 96F);

            int maximumWidth = (int)Math.Round(
                340F * DeviceDpi / 96F);

            int proposedWidth = e.SplitX;

            // تحديد أقل وأكبر عرض مسموح للـ Sidebar
            e.SplitX = Math.Clamp(
                proposedWidth,
                minimumWidth,
                maximumWidth);
        }




    }

}
