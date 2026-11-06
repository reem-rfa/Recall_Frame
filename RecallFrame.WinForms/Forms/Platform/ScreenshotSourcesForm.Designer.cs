namespace RecallFrame.WinForms.Forms.Platform
{
    partial class ScreenshotSourcesForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel viewportPanel;
        private Panel pagePanel;
        private Label workspaceLabel;
        private Label titleLabel;
        private Label subtitleLabel;
        private Panel cardFrame;
        private Panel cardPanel;
        private TableLayoutPanel contentLayout;
        private Label folderLabel;
        private TableLayoutPanel folderEntryRow;
        private TextBox folderPathTextBox;
        private Button browseButton;
        private Panel topDivider;
        private TableLayoutPanel monitorRow;
        private Panel monitorTextPanel;
        private CheckBox monitorCheckBox;
        private Label monitorTitleLabel;
        private Label monitorHintLabel;
        private TableLayoutPanel subfoldersRow;
        private Panel subfoldersTextPanel;
        private CheckBox subfoldersCheckBox;
        private Label subfoldersTitleLabel;
        private Label subfoldersHintLabel;
        private Panel bottomDivider;
        private TableLayoutPanel actionsRow;
        private Button saveSettingsButton;
        private Label statusLabel;
        private Panel scanFrame;
        private Panel scanPanel;
        private TableLayoutPanel scanLayout;
        private Panel scanTextPanel;
        private Label scanTitleLabel;
        private Label scanHintLabel;
        private Button scanNowButton;
        private Label footerHintLabel;
        private ToolTip toolTip;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            viewportPanel = new Panel();
            pagePanel = new Panel();
            workspaceLabel = new Label();
            titleLabel = new Label();
            subtitleLabel = new Label();
            cardFrame = new Panel();
            cardPanel = new Panel();
            contentLayout = new TableLayoutPanel();
            folderLabel = new Label();
            folderEntryRow = new TableLayoutPanel();
            folderPathTextBox = new TextBox();
            browseButton = new Button();
            topDivider = new Panel();
            monitorRow = new TableLayoutPanel();
            monitorTextPanel = new Panel();
            monitorCheckBox = new CheckBox();
            monitorTitleLabel = new Label();
            monitorHintLabel = new Label();
            subfoldersRow = new TableLayoutPanel();
            subfoldersTextPanel = new Panel();
            subfoldersCheckBox = new CheckBox();
            subfoldersTitleLabel = new Label();
            subfoldersHintLabel = new Label();
            bottomDivider = new Panel();
            actionsRow = new TableLayoutPanel();
            saveSettingsButton = new Button();
            statusLabel = new Label();
            scanFrame = new Panel();
            scanPanel = new Panel();
            scanLayout = new TableLayoutPanel();
            scanTextPanel = new Panel();
            scanTitleLabel = new Label();
            scanHintLabel = new Label();
            scanNowButton = new Button();
            footerHintLabel = new Label();
            toolTip = new ToolTip(components);

            viewportPanel.SuspendLayout();
            pagePanel.SuspendLayout();
            cardFrame.SuspendLayout();
            cardPanel.SuspendLayout();
            contentLayout.SuspendLayout();
            folderEntryRow.SuspendLayout();
            monitorRow.SuspendLayout();
            monitorTextPanel.SuspendLayout();
            subfoldersRow.SuspendLayout();
            subfoldersTextPanel.SuspendLayout();
            actionsRow.SuspendLayout();
            scanFrame.SuspendLayout();
            scanPanel.SuspendLayout();
            scanLayout.SuspendLayout();
            scanTextPanel.SuspendLayout();
            SuspendLayout();

            // Overall page follows MainForm's restrained green/neutral palette.
            viewportPanel.Name = "viewportPanel";
            viewportPanel.Dock = DockStyle.Fill;
            viewportPanel.AutoScroll = true;
            viewportPanel.BackColor = Color.FromArgb(247, 249, 248);
            viewportPanel.RightToLeft = RightToLeft.No;
            viewportPanel.Controls.Add(pagePanel);

            pagePanel.Name = "pagePanel";
            pagePanel.Dock = DockStyle.Top;
            pagePanel.Height = 735;
            pagePanel.BackColor = Color.FromArgb(247, 249, 248);
            pagePanel.Controls.Add(workspaceLabel);
            pagePanel.Controls.Add(titleLabel);
            pagePanel.Controls.Add(subtitleLabel);
            pagePanel.Controls.Add(cardFrame);
            pagePanel.Controls.Add(scanFrame);
            pagePanel.Controls.Add(footerHintLabel);

            workspaceLabel.Name = "workspaceLabel";
            workspaceLabel.Location = new Point(44, 30);
            workspaceLabel.Size = new Size(980, 22);
            workspaceLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            workspaceLabel.ForeColor = Color.FromArgb(65, 126, 104);
            workspaceLabel.Text = "RECALLFRAME WORKSPACE";
            workspaceLabel.TextAlign = ContentAlignment.MiddleLeft;

            titleLabel.Name = "titleLabel";
            titleLabel.Location = new Point(42, 55);
            titleLabel.Size = new Size(980, 50);
            titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(30, 42, 37);
            titleLabel.Text = "Screenshot Sources";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            titleLabel.AutoEllipsis = true;

            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Location = new Point(44, 111);
            subtitleLabel.Size = new Size(980, 27);
            subtitleLabel.Font = new Font("Segoe UI", 10F);
            subtitleLabel.ForeColor = Color.FromArgb(96, 111, 104);
            subtitleLabel.Text = "Choose where RecallFrame discovers and processes your screenshots.";
            subtitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            subtitleLabel.AutoEllipsis = true;

            // Main settings card. Width is also managed by FitWorkspaceWidth().
            cardFrame.Name = "cardFrame";
            cardFrame.Location = new Point(44, 165);
            cardFrame.Size = new Size(980, 371);
            cardFrame.Padding = new Padding(1);
            cardFrame.BackColor = Color.FromArgb(222, 230, 232);
            cardFrame.Controls.Add(cardPanel);

            cardPanel.Name = "cardPanel";
            cardPanel.Dock = DockStyle.Fill;
            cardPanel.BackColor = Color.White;
            cardPanel.Controls.Add(contentLayout);

            contentLayout.Name = "contentLayout";
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.AutoSize = false;
            contentLayout.ColumnCount = 1;
            contentLayout.RowCount = 8;
            contentLayout.Margin = Padding.Empty;
            contentLayout.Padding = new Padding(24, 18, 24, 12);
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentLayout.Controls.Add(folderLabel, 0, 0);
            contentLayout.Controls.Add(folderEntryRow, 0, 1);
            contentLayout.Controls.Add(topDivider, 0, 2);
            contentLayout.Controls.Add(monitorRow, 0, 3);
            contentLayout.Controls.Add(subfoldersRow, 0, 4);
            contentLayout.Controls.Add(bottomDivider, 0, 5);
            contentLayout.Controls.Add(actionsRow, 0, 6);
            contentLayout.Controls.Add(statusLabel, 0, 7);

            folderLabel.Name = "folderLabel";
            folderLabel.Dock = DockStyle.Fill;
            folderLabel.Margin = Padding.Empty;
            folderLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            folderLabel.ForeColor = Color.FromArgb(38, 55, 76);
            folderLabel.Text = "Screenshot folder";
            folderLabel.TextAlign = ContentAlignment.MiddleLeft;

            // Flexible path field plus a dedicated right-hand Browse column.
            folderEntryRow.Name = "folderEntryRow";
            folderEntryRow.Dock = DockStyle.Fill;
            folderEntryRow.Margin = Padding.Empty;
            folderEntryRow.Padding = Padding.Empty;
            folderEntryRow.ColumnCount = 2;
            folderEntryRow.RowCount = 1;
            folderEntryRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            folderEntryRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 122F));
            folderEntryRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            folderEntryRow.Controls.Add(folderPathTextBox, 0, 0);
            folderEntryRow.Controls.Add(browseButton, 1, 0);

            folderPathTextBox.Name = "folderPathTextBox";
            folderPathTextBox.Dock = DockStyle.Fill;
            folderPathTextBox.Margin = new Padding(0, 3, 0, 5);
            folderPathTextBox.AutoSize = false;
            folderPathTextBox.ReadOnly = true;
            folderPathTextBox.BorderStyle = BorderStyle.FixedSingle;
            folderPathTextBox.BackColor = Color.FromArgb(250, 251, 253);
            folderPathTextBox.ForeColor = Color.FromArgb(70, 83, 101);
            folderPathTextBox.Font = new Font("Segoe UI", 9.5F);
            folderPathTextBox.PlaceholderText = "No folder selected";
            folderPathTextBox.RightToLeft = RightToLeft.No;
            folderPathTextBox.TabStop = false;

            browseButton.Name = "browseButton";
            browseButton.Dock = DockStyle.Fill;
            browseButton.Margin = new Padding(10, 3, 0, 5);
            browseButton.Text = "Browse";
            browseButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            browseButton.BackColor = Color.FromArgb(250, 251, 253);
            browseButton.ForeColor = Color.FromArgb(45, 103, 176);
            browseButton.FlatStyle = FlatStyle.Flat;
            browseButton.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 232);
            browseButton.UseVisualStyleBackColor = false;
            browseButton.TabIndex = 0;

            topDivider.Name = "topDivider";
            topDivider.Dock = DockStyle.Top;
            topDivider.Height = 1;
            topDivider.Margin = new Padding(0, 12, 0, 0);
            topDivider.BackColor = Color.FromArgb(232, 236, 240);

            // Options follow the Figma reading order: description left, checkbox right.
            monitorRow.Name = "monitorRow";
            monitorRow.Dock = DockStyle.Fill;
            monitorRow.Margin = Padding.Empty;
            monitorRow.Padding = Padding.Empty;
            monitorRow.ColumnCount = 2;
            monitorRow.RowCount = 1;
            monitorRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            monitorRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
            monitorRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            monitorRow.Controls.Add(monitorTextPanel, 0, 0);
            monitorRow.Controls.Add(monitorCheckBox, 1, 0);

            monitorTextPanel.Name = "monitorTextPanel";
            monitorTextPanel.Dock = DockStyle.Fill;
            monitorTextPanel.Margin = Padding.Empty;
            monitorTextPanel.Controls.Add(monitorTitleLabel);
            monitorTextPanel.Controls.Add(monitorHintLabel);

            monitorTitleLabel.Name = "monitorTitleLabel";
            monitorTitleLabel.Location = new Point(0, 7);
            monitorTitleLabel.Size = new Size(650, 23);
            monitorTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            monitorTitleLabel.Text = "Automatic monitoring";
            monitorTitleLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            monitorTitleLabel.ForeColor = Color.FromArgb(38, 55, 76);
            monitorTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            monitorTitleLabel.AutoEllipsis = true;

            monitorHintLabel.Name = "monitorHintLabel";
            monitorHintLabel.Location = new Point(0, 31);
            monitorHintLabel.Size = new Size(650, 23);
            monitorHintLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            monitorHintLabel.Text = "Detect new screenshots automatically";
            monitorHintLabel.Font = new Font("Segoe UI", 9F);
            monitorHintLabel.ForeColor = Color.FromArgb(111, 126, 145);
            monitorHintLabel.TextAlign = ContentAlignment.MiddleLeft;
            monitorHintLabel.AutoEllipsis = true;

            monitorCheckBox.Name = "monitorCheckBox";
            monitorCheckBox.Dock = DockStyle.Fill;
            monitorCheckBox.Margin = Padding.Empty;
            monitorCheckBox.Text = "";
            monitorCheckBox.Checked = true;
            monitorCheckBox.CheckState = CheckState.Checked;
            monitorCheckBox.CheckAlign = ContentAlignment.MiddleRight;
            monitorCheckBox.AccessibleName = "Automatic monitoring";
            monitorCheckBox.TabIndex = 1;

            subfoldersRow.Name = "subfoldersRow";
            subfoldersRow.Dock = DockStyle.Fill;
            subfoldersRow.Margin = Padding.Empty;
            subfoldersRow.Padding = Padding.Empty;
            subfoldersRow.ColumnCount = 2;
            subfoldersRow.RowCount = 1;
            subfoldersRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            subfoldersRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
            subfoldersRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            subfoldersRow.Controls.Add(subfoldersTextPanel, 0, 0);
            subfoldersRow.Controls.Add(subfoldersCheckBox, 1, 0);

            subfoldersTextPanel.Name = "subfoldersTextPanel";
            subfoldersTextPanel.Dock = DockStyle.Fill;
            subfoldersTextPanel.Margin = Padding.Empty;
            subfoldersTextPanel.Controls.Add(subfoldersTitleLabel);
            subfoldersTextPanel.Controls.Add(subfoldersHintLabel);

            subfoldersTitleLabel.Name = "subfoldersTitleLabel";
            subfoldersTitleLabel.Location = new Point(0, 7);
            subfoldersTitleLabel.Size = new Size(650, 23);
            subfoldersTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            subfoldersTitleLabel.Text = "Include subfolders";
            subfoldersTitleLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            subfoldersTitleLabel.ForeColor = Color.FromArgb(38, 55, 76);
            subfoldersTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            subfoldersTitleLabel.AutoEllipsis = true;

            subfoldersHintLabel.Name = "subfoldersHintLabel";
            subfoldersHintLabel.Location = new Point(0, 31);
            subfoldersHintLabel.Size = new Size(650, 23);
            subfoldersHintLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            subfoldersHintLabel.Text = "Scan folders inside the selected directory";
            subfoldersHintLabel.Font = new Font("Segoe UI", 9F);
            subfoldersHintLabel.ForeColor = Color.FromArgb(111, 126, 145);
            subfoldersHintLabel.TextAlign = ContentAlignment.MiddleLeft;
            subfoldersHintLabel.AutoEllipsis = true;

            subfoldersCheckBox.Name = "subfoldersCheckBox";
            subfoldersCheckBox.Dock = DockStyle.Fill;
            subfoldersCheckBox.Margin = Padding.Empty;
            subfoldersCheckBox.Text = "";
            subfoldersCheckBox.CheckAlign = ContentAlignment.MiddleRight;
            subfoldersCheckBox.AccessibleName = "Include subfolders";
            subfoldersCheckBox.TabIndex = 2;

            bottomDivider.Name = "bottomDivider";
            bottomDivider.Dock = DockStyle.Top;
            bottomDivider.Height = 1;
            bottomDivider.Margin = new Padding(0, 10, 0, 0);
            bottomDivider.BackColor = Color.FromArgb(232, 236, 240);

            // Save Settings is right-aligned. Unused space stays LEFT.
            actionsRow.Name = "actionsRow";
            actionsRow.Dock = DockStyle.Fill;
            actionsRow.Margin = Padding.Empty;
            actionsRow.Padding = Padding.Empty;
            actionsRow.ColumnCount = 2;
            actionsRow.RowCount = 1;
            actionsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            actionsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 156F));
            actionsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            actionsRow.Controls.Add(saveSettingsButton, 1, 0);

            saveSettingsButton.Name = "saveSettingsButton";
            saveSettingsButton.Dock = DockStyle.Fill;
            saveSettingsButton.Margin = new Padding(10, 6, 0, 6);
            saveSettingsButton.Text = "Save Settings";
            saveSettingsButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            saveSettingsButton.BackColor = Color.FromArgb(45, 103, 176);
            saveSettingsButton.ForeColor = Color.White;
            saveSettingsButton.FlatStyle = FlatStyle.Flat;
            saveSettingsButton.FlatAppearance.BorderSize = 0;
            saveSettingsButton.UseVisualStyleBackColor = false;
            saveSettingsButton.TabIndex = 3;

            statusLabel.Name = "statusLabel";
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.Margin = Padding.Empty;
            statusLabel.Font = new Font("Segoe UI", 8.5F);
            statusLabel.ForeColor = Color.FromArgb(112, 126, 144);
            statusLabel.Text = "Not configured";
            statusLabel.TextAlign = ContentAlignment.MiddleRight;
            statusLabel.AutoEllipsis = true;

            // Separate scan action card, like the approved visual reference.
            scanFrame.Name = "scanFrame";
            scanFrame.Location = new Point(44, 552);
            scanFrame.Size = new Size(980, 106);
            scanFrame.Padding = new Padding(1);
            scanFrame.BackColor = Color.FromArgb(222, 230, 232);
            scanFrame.Controls.Add(scanPanel);

            scanPanel.Name = "scanPanel";
            scanPanel.Dock = DockStyle.Fill;
            scanPanel.BackColor = Color.White;
            scanPanel.Controls.Add(scanLayout);

            scanLayout.Name = "scanLayout";
            scanLayout.Dock = DockStyle.Fill;
            scanLayout.Margin = Padding.Empty;
            scanLayout.Padding = new Padding(24, 14, 24, 14);
            scanLayout.ColumnCount = 2;
            scanLayout.RowCount = 1;
            scanLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            scanLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            scanLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            scanLayout.Controls.Add(scanTextPanel, 0, 0);
            scanLayout.Controls.Add(scanNowButton, 1, 0);

            scanTextPanel.Name = "scanTextPanel";
            scanTextPanel.Dock = DockStyle.Fill;
            scanTextPanel.Margin = Padding.Empty;
            scanTextPanel.Controls.Add(scanTitleLabel);
            scanTextPanel.Controls.Add(scanHintLabel);

            scanTitleLabel.Name = "scanTitleLabel";
            scanTitleLabel.Location = new Point(0, 9);
            scanTitleLabel.Size = new Size(600, 25);
            scanTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            scanTitleLabel.Text = "Scan this folder";
            scanTitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            scanTitleLabel.ForeColor = Color.FromArgb(38, 55, 76);
            scanTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            scanTitleLabel.AutoEllipsis = true;

            scanHintLabel.Name = "scanHintLabel";
            scanHintLabel.Location = new Point(0, 37);
            scanHintLabel.Size = new Size(600, 23);
            scanHintLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            scanHintLabel.Text = "Check for screenshots that have not been indexed yet.";
            scanHintLabel.Font = new Font("Segoe UI", 9F);
            scanHintLabel.ForeColor = Color.FromArgb(111, 126, 145);
            scanHintLabel.TextAlign = ContentAlignment.MiddleLeft;
            scanHintLabel.AutoEllipsis = true;

            scanNowButton.Name = "scanNowButton";
            scanNowButton.Dock = DockStyle.Fill;
            scanNowButton.Margin = new Padding(8, 15, 0, 15);
            scanNowButton.Text = "Scan Now";
            scanNowButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            scanNowButton.BackColor = Color.FromArgb(45, 103, 176);
            scanNowButton.ForeColor = Color.White;
            scanNowButton.FlatStyle = FlatStyle.Flat;
            scanNowButton.FlatAppearance.BorderSize = 0;
            scanNowButton.UseVisualStyleBackColor = false;
            scanNowButton.TabIndex = 4;

            footerHintLabel.Name = "footerHintLabel";
            footerHintLabel.Location = new Point(44, 670);
            footerHintLabel.Size = new Size(980, 29);
            footerHintLabel.Font = new Font("Segoe UI", 8.5F);
            footerHintLabel.ForeColor = Color.FromArgb(111, 126, 145);
            footerHintLabel.Text = "Scanning will be available when the monitoring service is connected.";
            footerHintLabel.TextAlign = ContentAlignment.MiddleLeft;
            footerHintLabel.AutoEllipsis = true;

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1150, 745);
            MinimumSize = new Size(590, 440);
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.FromArgb(247, 249, 248);
            RightToLeft = RightToLeft.No;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = "Screenshot Sources";
            Controls.Add(viewportPanel);

            scanTextPanel.ResumeLayout(false);
            scanLayout.ResumeLayout(false);
            scanPanel.ResumeLayout(false);
            scanFrame.ResumeLayout(false);
            actionsRow.ResumeLayout(false);
            subfoldersTextPanel.ResumeLayout(false);
            subfoldersRow.ResumeLayout(false);
            monitorTextPanel.ResumeLayout(false);
            monitorRow.ResumeLayout(false);
            folderEntryRow.ResumeLayout(false);
            contentLayout.ResumeLayout(false);
            cardPanel.ResumeLayout(false);
            cardFrame.ResumeLayout(false);
            pagePanel.ResumeLayout(false);
            viewportPanel.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion
    }
}
