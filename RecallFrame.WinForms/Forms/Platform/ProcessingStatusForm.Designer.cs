namespace RecallFrame.WinForms.Forms.Platform
{
    partial class ProcessingStatusForm
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel viewportPanel;
        private Panel contentPanel;
        private Label eyebrowLabel;
        private Label titleLabel;
        private Label subtitleLabel;
        private Button refreshButton;
        private TableLayoutPanel countersLayout;
        private Panel pendingPanel;
        private Panel completedPanel;
        private Panel failedPanel;
        private Label pendingTitleLabel;
        private Label completedTitleLabel;
        private Label failedTitleLabel;
        private Label pendingCountLabel;
        private Label completedCountLabel;
        private Label failedCountLabel;
        private Panel gridFrame;
        private DataGridView jobsGrid;
        private DataGridViewTextBoxColumn screenshotColumn;
        private DataGridViewTextBoxColumn statusColumn;
        private DataGridViewTextBoxColumn addedColumn;
        private DataGridViewButtonColumn openColumn;
        private DataGridViewButtonColumn retryColumn;
        private Label emptyLabel;
        private Label infoLabel;
        private Label footerLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            viewportPanel = new Panel();
            contentPanel = new Panel();
            eyebrowLabel = new Label();
            titleLabel = new Label();
            subtitleLabel = new Label();
            refreshButton = new Button();
            countersLayout = new TableLayoutPanel();
            pendingPanel = new Panel();
            completedPanel = new Panel();
            failedPanel = new Panel();
            pendingTitleLabel = new Label();
            completedTitleLabel = new Label();
            failedTitleLabel = new Label();
            pendingCountLabel = new Label();
            completedCountLabel = new Label();
            failedCountLabel = new Label();
            gridFrame = new Panel();
            jobsGrid = new DataGridView();
            screenshotColumn = new DataGridViewTextBoxColumn();
            statusColumn = new DataGridViewTextBoxColumn();
            addedColumn = new DataGridViewTextBoxColumn();
            openColumn = new DataGridViewButtonColumn();
            retryColumn = new DataGridViewButtonColumn();
            emptyLabel = new Label();
            infoLabel = new Label();
            footerLabel = new Label();

            SuspendLayout();
            viewportPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            countersLayout.SuspendLayout();
            pendingPanel.SuspendLayout();
            completedPanel.SuspendLayout();
            failedPanel.SuspendLayout();
            gridFrame.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)jobsGrid).BeginInit();

            // MDI workspace: same light palette and left margin as the team's MainForm.
            viewportPanel.Name = "viewportPanel";
            viewportPanel.Dock = DockStyle.Fill;
            viewportPanel.AutoScroll = true;
            viewportPanel.BackColor = Color.FromArgb(247, 249, 248);
            viewportPanel.RightToLeft = RightToLeft.No;
            viewportPanel.Controls.Add(contentPanel);

            contentPanel.Name = "contentPanel";
            contentPanel.Location = new Point(44, 30);
            contentPanel.Size = new Size(1050, 690);
            contentPanel.BackColor = Color.FromArgb(247, 249, 248);
            contentPanel.Controls.Add(eyebrowLabel);
            contentPanel.Controls.Add(titleLabel);
            contentPanel.Controls.Add(subtitleLabel);
            contentPanel.Controls.Add(refreshButton);
            contentPanel.Controls.Add(countersLayout);
            contentPanel.Controls.Add(gridFrame);
            contentPanel.Controls.Add(infoLabel);
            contentPanel.Controls.Add(footerLabel);

            eyebrowLabel.Name = "eyebrowLabel";
            eyebrowLabel.Location = new Point(0, 0);
            eyebrowLabel.Size = new Size(620, 21);
            eyebrowLabel.Text = "RECALLFRAME WORKSPACE";
            eyebrowLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            eyebrowLabel.ForeColor = Color.FromArgb(65, 126, 104);
            eyebrowLabel.TextAlign = ContentAlignment.MiddleLeft;

            titleLabel.Name = "titleLabel";
            titleLabel.Location = new Point(0, 26);
            titleLabel.Size = new Size(650, 48);
            titleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            titleLabel.Text = "Processing Status";
            titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(30, 42, 37);
            titleLabel.AutoEllipsis = true;

            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Location = new Point(1, 83);
            subtitleLabel.Size = new Size(750, 26);
            subtitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            subtitleLabel.Text = "Local OCR jobs from your monitored screenshot folders.";
            subtitleLabel.Font = new Font("Segoe UI", 10F);
            subtitleLabel.ForeColor = Color.FromArgb(96, 111, 104);
            subtitleLabel.AutoEllipsis = true;

            refreshButton.Name = "refreshButton";
            refreshButton.Text = "Refresh";
            refreshButton.Size = new Size(116, 40);
            refreshButton.Location = new Point(934, 32);
            refreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            refreshButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 228);
            refreshButton.BackColor = Color.White;
            refreshButton.ForeColor = Color.FromArgb(45, 103, 176);
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.TabIndex = 0;

            countersLayout.Name = "countersLayout";
            countersLayout.Location = new Point(0, 135);
            countersLayout.Size = new Size(1050, 108);
            countersLayout.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            countersLayout.Margin = Padding.Empty;
            countersLayout.Padding = Padding.Empty;
            countersLayout.ColumnCount = 3;
            countersLayout.RowCount = 1;
            countersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            countersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            countersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334F));
            countersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            countersLayout.Controls.Add(pendingPanel, 0, 0);
            countersLayout.Controls.Add(completedPanel, 1, 0);
            countersLayout.Controls.Add(failedPanel, 2, 0);

            pendingPanel.Name = "pendingPanel";
            pendingPanel.Margin = new Padding(0, 0, 8, 0);
            pendingPanel.Dock = DockStyle.Fill;
            pendingPanel.BackColor = Color.White;
            pendingPanel.BorderStyle = BorderStyle.FixedSingle;
            pendingPanel.Controls.Add(pendingCountLabel);
            pendingPanel.Controls.Add(pendingTitleLabel);

            completedPanel.Name = "completedPanel";
            completedPanel.Margin = new Padding(4, 0, 4, 0);
            completedPanel.Dock = DockStyle.Fill;
            completedPanel.BackColor = Color.White;
            completedPanel.BorderStyle = BorderStyle.FixedSingle;
            completedPanel.Controls.Add(completedCountLabel);
            completedPanel.Controls.Add(completedTitleLabel);

            failedPanel.Name = "failedPanel";
            failedPanel.Margin = new Padding(8, 0, 0, 0);
            failedPanel.Dock = DockStyle.Fill;
            failedPanel.BackColor = Color.White;
            failedPanel.BorderStyle = BorderStyle.FixedSingle;
            failedPanel.Controls.Add(failedCountLabel);
            failedPanel.Controls.Add(failedTitleLabel);

            pendingCountLabel.Name = "pendingCountLabel";
            pendingCountLabel.Location = new Point(22, 12);
            pendingCountLabel.Size = new Size(260, 48);
            pendingCountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pendingCountLabel.Text = "—";
            pendingCountLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            pendingCountLabel.ForeColor = Color.FromArgb(152, 104, 33);
            pendingTitleLabel.Name = "pendingTitleLabel";
            pendingTitleLabel.Location = new Point(24, 67);
            pendingTitleLabel.Size = new Size(245, 28);
            pendingTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pendingTitleLabel.Text = "Pending";
            pendingTitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            pendingTitleLabel.ForeColor = Color.FromArgb(88, 100, 115);

            completedCountLabel.Name = "completedCountLabel";
            completedCountLabel.Location = new Point(22, 12);
            completedCountLabel.Size = new Size(260, 48);
            completedCountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            completedCountLabel.Text = "—";
            completedCountLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            completedCountLabel.ForeColor = Color.FromArgb(47, 126, 90);
            completedTitleLabel.Name = "completedTitleLabel";
            completedTitleLabel.Location = new Point(24, 67);
            completedTitleLabel.Size = new Size(245, 28);
            completedTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            completedTitleLabel.Text = "Completed";
            completedTitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            completedTitleLabel.ForeColor = Color.FromArgb(88, 100, 115);

            failedCountLabel.Name = "failedCountLabel";
            failedCountLabel.Location = new Point(22, 12);
            failedCountLabel.Size = new Size(260, 48);
            failedCountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            failedCountLabel.Text = "—";
            failedCountLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            failedCountLabel.ForeColor = Color.FromArgb(177, 70, 70);
            failedTitleLabel.Name = "failedTitleLabel";
            failedTitleLabel.Location = new Point(24, 67);
            failedTitleLabel.Size = new Size(245, 28);
            failedTitleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            failedTitleLabel.Text = "Failed";
            failedTitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            failedTitleLabel.ForeColor = Color.FromArgb(88, 100, 115);

            gridFrame.Name = "gridFrame";
            gridFrame.Location = new Point(0, 266);
            gridFrame.Size = new Size(1050, 344);
            gridFrame.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gridFrame.BackColor = Color.White;
            gridFrame.BorderStyle = BorderStyle.FixedSingle;
            gridFrame.Controls.Add(jobsGrid);
            gridFrame.Controls.Add(emptyLabel);

            jobsGrid.Name = "jobsGrid";
            jobsGrid.Dock = DockStyle.Fill;
            jobsGrid.BackgroundColor = Color.White;
            jobsGrid.BorderStyle = BorderStyle.None;
            jobsGrid.ReadOnly = true;
            jobsGrid.AllowUserToAddRows = false;
            jobsGrid.AllowUserToDeleteRows = false;
            jobsGrid.AllowUserToResizeRows = false;
            jobsGrid.RowHeadersVisible = false;
            jobsGrid.MultiSelect = false;
            jobsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            jobsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            jobsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            jobsGrid.ColumnHeadersHeight = 45;
            jobsGrid.RowTemplate.Height = 51;
            jobsGrid.EnableHeadersVisualStyles = false;
            jobsGrid.GridColor = Color.FromArgb(234, 238, 242);
            jobsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            jobsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            jobsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 249);
            jobsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(82, 94, 110);
            jobsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            jobsGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 247, 249);
            jobsGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(82, 94, 110);
            jobsGrid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            jobsGrid.DefaultCellStyle.ForeColor = Color.FromArgb(40, 55, 72);
            jobsGrid.DefaultCellStyle.BackColor = Color.White;
            jobsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 243, 253);
            jobsGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(40, 55, 72);
            jobsGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(251, 252, 253);
            jobsGrid.Columns.AddRange(new DataGridViewColumn[] {
                screenshotColumn, statusColumn, addedColumn, openColumn, retryColumn
            });
            jobsGrid.TabIndex = 1;

            screenshotColumn.Name = "screenshotColumn";
            screenshotColumn.HeaderText = "Screenshot";
            screenshotColumn.FillWeight = 43F;
            screenshotColumn.MinimumWidth = 170;
            screenshotColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            statusColumn.Name = "statusColumn";
            statusColumn.HeaderText = "Status";
            statusColumn.FillWeight = 17F;
            statusColumn.MinimumWidth = 105;
            statusColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            addedColumn.Name = "addedColumn";
            addedColumn.HeaderText = "Added";
            addedColumn.FillWeight = 21F;
            addedColumn.MinimumWidth = 185;
            addedColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            openColumn.Name = "openColumn";
            openColumn.HeaderText = "";
            openColumn.FillWeight = 9.5F;
            openColumn.MinimumWidth = 70;
            openColumn.FlatStyle = FlatStyle.Flat;
            openColumn.UseColumnTextForButtonValue = false;
            retryColumn.Name = "retryColumn";
            retryColumn.HeaderText = "";
            retryColumn.FillWeight = 9.5F;
            retryColumn.MinimumWidth = 70;
            retryColumn.FlatStyle = FlatStyle.Flat;
            retryColumn.UseColumnTextForButtonValue = false;

            emptyLabel.Name = "emptyLabel";
            emptyLabel.Location = new Point(30, 95);
            emptyLabel.Size = new Size(750, 50);
            emptyLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            emptyLabel.BackColor = Color.White;
            emptyLabel.ForeColor = Color.FromArgb(99, 112, 126);
            emptyLabel.Font = new Font("Segoe UI", 10F);
            emptyLabel.Text = "No processing jobs found yet.";
            emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
            emptyLabel.Visible = false;

            infoLabel.Name = "infoLabel";
            infoLabel.Location = new Point(2, 621);
            infoLabel.Size = new Size(1048, 26);
            infoLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            infoLabel.Text = "Open the page to load jobs from SQL Server.";
            infoLabel.ForeColor = Color.FromArgb(99, 112, 126);
            infoLabel.Font = new Font("Segoe UI", 9F);
            infoLabel.AutoEllipsis = true;

            footerLabel.Name = "footerLabel";
            footerLabel.Location = new Point(2, 656);
            footerLabel.Size = new Size(1048, 28);
            footerLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            footerLabel.Text = "Retry moves a failed job to Pending. OCR requires a connected processing worker.";
            footerLabel.ForeColor = Color.FromArgb(111, 126, 145);
            footerLabel.Font = new Font("Segoe UI", 8.5F);
            footerLabel.AutoEllipsis = true;

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1140, 740);
            MinimumSize = new Size(680, 480);
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.FromArgb(247, 249, 248);
            RightToLeft = RightToLeft.No;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = "Processing Status";
            Controls.Add(viewportPanel);

            ((System.ComponentModel.ISupportInitialize)jobsGrid).EndInit();
            gridFrame.ResumeLayout(false);
            failedPanel.ResumeLayout(false);
            completedPanel.ResumeLayout(false);
            pendingPanel.ResumeLayout(false);
            countersLayout.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            viewportPanel.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion
    }
}
