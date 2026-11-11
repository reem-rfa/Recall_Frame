namespace RecallFrame.WinForms.Forms;

partial class SmartSearchForm
{
    private System.ComponentModel.IContainer components = null!;
    private System.Windows.Forms.Panel mainPanel;
    private System.Windows.Forms.Label lblWorkspace;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSubTitle;
    private System.Windows.Forms.Panel searchCard;
    private System.Windows.Forms.TableLayoutPanel searchBarLayout;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.FlowLayoutPanel filterFlow;
    private System.Windows.Forms.Label lblSearchIn;
    private System.Windows.Forms.CheckBox chkOcrText;
    private System.Windows.Forms.CheckBox chkDescription;
    private System.Windows.Forms.CheckBox chkTags;
    private System.Windows.Forms.CheckBox chkTitle;
    private System.Windows.Forms.Label lblStatus;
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
        mainPanel = new Panel();
        lblWorkspace = new Label();
        lblTitle = new Label();
        lblSubTitle = new Label();
        searchCard = new Panel();
        searchBarLayout = new TableLayoutPanel();
        txtSearch = new TextBox();
        btnSearch = new Button();
        filterFlow = new FlowLayoutPanel();
        lblSearchIn = new Label();
        chkOcrText = new CheckBox();
        chkDescription = new CheckBox();
        chkTags = new CheckBox();
        chkTitle = new CheckBox();
        lblStatus = new Label();
        resultsPanel = new FlowLayoutPanel();
        mainPanel.SuspendLayout();
        searchCard.SuspendLayout();
        searchBarLayout.SuspendLayout();
        filterFlow.SuspendLayout();
        SuspendLayout();
        // 
        // mainPanel
        // 
        mainPanel.AutoScroll = true;
        mainPanel.Controls.Add(lblWorkspace);
        mainPanel.Controls.Add(lblTitle);
        mainPanel.Controls.Add(lblSubTitle);
        mainPanel.Controls.Add(searchCard);
        mainPanel.Controls.Add(lblStatus);
        mainPanel.Controls.Add(resultsPanel);
        mainPanel.Dock = DockStyle.Fill;
        mainPanel.Location = new Point(0, 0);
        mainPanel.Margin = new Padding(3, 4, 3, 4);
        mainPanel.Name = "mainPanel";
        mainPanel.Padding = new Padding(37, 32, 37, 32);
        mainPanel.Size = new Size(1189, 960);
        mainPanel.TabIndex = 0;
        // 
        // lblWorkspace
        // 
        lblWorkspace.AutoSize = true;
        lblWorkspace.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblWorkspace.ForeColor = Color.FromArgb(22, 101, 52);
        lblWorkspace.Location = new Point(37, 32);
        lblWorkspace.Name = "lblWorkspace";
        lblWorkspace.Size = new Size(193, 19);
        lblWorkspace.TabIndex = 0;
        lblWorkspace.Text = "RECALLFRAME WORKSPACE";
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblTitle.Location = new Point(34, 59);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(148, 54);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Search";
        // 
        // lblSubTitle
        // 
        lblSubTitle.AutoSize = true;
        lblSubTitle.Font = new Font("Segoe UI", 9.5F);
        lblSubTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblSubTitle.Location = new Point(39, 120);
        lblSubTitle.Name = "lblSubTitle";
        lblSubTitle.Size = new Size(433, 21);
        lblSubTitle.TabIndex = 2;
        lblSubTitle.Text = "Search across your screenshot library with OCR and AI filters.";
        // 
        // searchCard
        // 
        searchCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        searchCard.BackColor = Color.White;
        searchCard.BorderStyle = BorderStyle.FixedSingle;
        searchCard.Controls.Add(searchBarLayout);
        searchCard.Controls.Add(filterFlow);
        searchCard.Location = new Point(39, 168);
        searchCard.Margin = new Padding(3, 4, 3, 4);
        searchCard.Name = "searchCard";
        searchCard.Padding = new Padding(18, 21, 18, 21);
        searchCard.Size = new Size(1097, 153);
        searchCard.TabIndex = 3;
        // 
        // searchBarLayout
        // 
        searchBarLayout.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        searchBarLayout.ColumnCount = 2;
        searchBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        searchBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 149F));
        searchBarLayout.Controls.Add(txtSearch, 0, 0);
        searchBarLayout.Controls.Add(btnSearch, 1, 0);
        searchBarLayout.Location = new Point(18, 21);
        searchBarLayout.Margin = new Padding(3, 4, 3, 4);
        searchBarLayout.Name = "searchBarLayout";
        searchBarLayout.RowCount = 1;
        searchBarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        searchBarLayout.Size = new Size(1056, 51);
        searchBarLayout.TabIndex = 0;
        // 
        // txtSearch
        // 
        txtSearch.Dock = DockStyle.Fill;
        txtSearch.Font = new Font("Segoe UI", 11F);
        txtSearch.Location = new Point(0, 5);
        txtSearch.Margin = new Padding(0, 5, 14, 5);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Type query here (e.g. report, meeting, invoice, database)...";
        txtSearch.Size = new Size(893, 32);
        txtSearch.TabIndex = 0;
        txtSearch.KeyDown += txtSearch_KeyDown;
        // 
        // btnSearch
        // 
        btnSearch.BackColor = Color.FromArgb(29, 78, 216);
        btnSearch.Cursor = Cursors.Hand;
        btnSearch.Dock = DockStyle.Fill;
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(907, 0);
        btnSearch.Margin = new Padding(0);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(149, 51);
        btnSearch.TabIndex = 1;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = false;
        btnSearch.Click += btnSearch_Click;
        // 
        // filterFlow
        // 
        filterFlow.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        filterFlow.Controls.Add(lblSearchIn);
        filterFlow.Controls.Add(chkOcrText);
        filterFlow.Controls.Add(chkDescription);
        filterFlow.Controls.Add(chkTags);
        filterFlow.Controls.Add(chkTitle);
        filterFlow.Location = new Point(18, 85);
        filterFlow.Margin = new Padding(3, 4, 3, 4);
        filterFlow.Name = "filterFlow";
        filterFlow.Size = new Size(1056, 47);
        filterFlow.TabIndex = 1;
        // 
        // lblSearchIn
        // 
        lblSearchIn.AutoSize = true;
        lblSearchIn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSearchIn.ForeColor = Color.FromArgb(51, 65, 85);
        lblSearchIn.Location = new Point(0, 5);
        lblSearchIn.Margin = new Padding(0, 5, 14, 0);
        lblSearchIn.Name = "lblSearchIn";
        lblSearchIn.Size = new Size(76, 20);
        lblSearchIn.TabIndex = 0;
        lblSearchIn.Text = "Search in:";
        // 
        // chkOcrText
        // 
        chkOcrText.AutoSize = true;
        chkOcrText.Checked = true;
        chkOcrText.CheckState = CheckState.Checked;
        chkOcrText.Cursor = Cursors.Hand;
        chkOcrText.Font = new Font("Segoe UI", 9F);
        chkOcrText.ForeColor = Color.FromArgb(51, 65, 85);
        chkOcrText.Location = new Point(90, 3);
        chkOcrText.Margin = new Padding(0, 3, 23, 0);
        chkOcrText.Name = "chkOcrText";
        chkOcrText.Size = new Size(91, 24);
        chkOcrText.TabIndex = 1;
        chkOcrText.Text = "OCR Text";
        chkOcrText.UseVisualStyleBackColor = true;
        // 
        // chkDescription
        // 
        chkDescription.AutoSize = true;
        chkDescription.Checked = true;
        chkDescription.CheckState = CheckState.Checked;
        chkDescription.Cursor = Cursors.Hand;
        chkDescription.Font = new Font("Segoe UI", 9F);
        chkDescription.ForeColor = Color.FromArgb(51, 65, 85);
        chkDescription.Location = new Point(204, 3);
        chkDescription.Margin = new Padding(0, 3, 23, 0);
        chkDescription.Name = "chkDescription";
        chkDescription.Size = new Size(125, 24);
        chkDescription.TabIndex = 2;
        chkDescription.Text = "AI Description";
        chkDescription.UseVisualStyleBackColor = true;
        // 
        // chkTags
        // 
        chkTags.AutoSize = true;
        chkTags.Checked = true;
        chkTags.CheckState = CheckState.Checked;
        chkTags.Cursor = Cursors.Hand;
        chkTags.Font = new Font("Segoe UI", 9F);
        chkTags.ForeColor = Color.FromArgb(51, 65, 85);
        chkTags.Location = new Point(352, 3);
        chkTags.Margin = new Padding(0, 3, 23, 0);
        chkTags.Name = "chkTags";
        chkTags.Size = new Size(60, 24);
        chkTags.TabIndex = 3;
        chkTags.Text = "Tags";
        chkTags.UseVisualStyleBackColor = true;
        // 
        // chkTitle
        // 
        chkTitle.AutoSize = true;
        chkTitle.Checked = true;
        chkTitle.CheckState = CheckState.Checked;
        chkTitle.Cursor = Cursors.Hand;
        chkTitle.Font = new Font("Segoe UI", 9F);
        chkTitle.ForeColor = Color.FromArgb(51, 65, 85);
        chkTitle.Location = new Point(435, 3);
        chkTitle.Margin = new Padding(0, 3, 23, 0);
        chkTitle.Name = "chkTitle";
        chkTitle.Size = new Size(60, 24);
        chkTitle.TabIndex = 4;
        chkTitle.Text = "Title";
        chkTitle.UseVisualStyleBackColor = true;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblStatus.Location = new Point(39, 333);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(328, 20);
        lblStatus.TabIndex = 4;
        lblStatus.Text = "Ready to search. Enter keyword and click Search.";
        // 
        // resultsPanel
        // 
        resultsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        resultsPanel.AutoScroll = true;
        resultsPanel.FlowDirection = FlowDirection.TopDown;
        resultsPanel.Location = new Point(39, 367);
        resultsPanel.Margin = new Padding(3, 4, 3, 4);
        resultsPanel.Name = "resultsPanel";
        resultsPanel.Size = new Size(1097, 573);
        resultsPanel.TabIndex = 5;
        resultsPanel.WrapContents = false;
        // 
        // SmartSearchForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1189, 960);
        Controls.Add(mainPanel);
        Font = new Font("Segoe UI", 9F);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(912, 784);
        Name = "SmartSearchForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "RecallFrame — Search";
        mainPanel.ResumeLayout(false);
        mainPanel.PerformLayout();
        searchCard.ResumeLayout(false);
        searchBarLayout.ResumeLayout(false);
        searchBarLayout.PerformLayout();
        filterFlow.ResumeLayout(false);
        filterFlow.PerformLayout();
        ResumeLayout(false);
    }
}
