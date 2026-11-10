namespace RecallFrame.WinForms.Forms;

partial class ImagePreviewForm
{
    private System.ComponentModel.IContainer components = null!;
    private System.Windows.Forms.Panel topPanel;
    private System.Windows.Forms.Label titleLabel;
    private System.Windows.Forms.FlowLayoutPanel controlsFlow;
    private System.Windows.Forms.Button btnZoomIn;
    private System.Windows.Forms.Button btnZoomOut;
    private System.Windows.Forms.Button btnResetZoom;
    private System.Windows.Forms.Button btnFit;
    private System.Windows.Forms.Button btnOpenDetails;
    private System.Windows.Forms.Panel bottomPanel;
    private System.Windows.Forms.Label lblInfo;
    private System.Windows.Forms.Panel imageContainer;
    private System.Windows.Forms.PictureBox pictureBox;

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
        this.topPanel = new System.Windows.Forms.Panel();
        this.titleLabel = new System.Windows.Forms.Label();
        this.controlsFlow = new System.Windows.Forms.FlowLayoutPanel();
        this.btnZoomIn = new System.Windows.Forms.Button();
        this.btnZoomOut = new System.Windows.Forms.Button();
        this.btnResetZoom = new System.Windows.Forms.Button();
        this.btnFit = new System.Windows.Forms.Button();
        this.btnOpenDetails = new System.Windows.Forms.Button();
        this.bottomPanel = new System.Windows.Forms.Panel();
        this.lblInfo = new System.Windows.Forms.Label();
        this.imageContainer = new System.Windows.Forms.Panel();
        this.pictureBox = new System.Windows.Forms.PictureBox();

        this.topPanel.SuspendLayout();
        this.controlsFlow.SuspendLayout();
        this.bottomPanel.SuspendLayout();
        this.imageContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
        this.SuspendLayout();

        // 
        // topPanel
        // 
        this.topPanel.BackColor = System.Drawing.Color.White;
        this.topPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.topPanel.Controls.Add(this.titleLabel);
        this.topPanel.Controls.Add(this.controlsFlow);
        this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
        this.topPanel.Location = new System.Drawing.Point(0, 0);
        this.topPanel.Name = "topPanel";
        this.topPanel.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
        this.topPanel.Size = new System.Drawing.Size(1034, 64);
        this.topPanel.TabIndex = 0;

        // 
        // titleLabel
        // 
        this.titleLabel.AutoSize = true;
        this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.titleLabel.Location = new System.Drawing.Point(20, 18);
        this.titleLabel.Name = "titleLabel";
        this.titleLabel.Size = new System.Drawing.Size(124, 21);
        this.titleLabel.TabIndex = 0;
        this.titleLabel.Text = "Image Preview";

        // 
        // controlsFlow
        // 
        this.controlsFlow.AutoSize = true;
        this.controlsFlow.Controls.Add(this.btnZoomIn);
        this.controlsFlow.Controls.Add(this.btnZoomOut);
        this.controlsFlow.Controls.Add(this.btnResetZoom);
        this.controlsFlow.Controls.Add(this.btnFit);
        this.controlsFlow.Controls.Add(this.btnOpenDetails);
        this.controlsFlow.Dock = System.Windows.Forms.DockStyle.Right;
        this.controlsFlow.Location = new System.Drawing.Point(462, 12);
        this.controlsFlow.Name = "controlsFlow";
        this.controlsFlow.Padding = new System.Windows.Forms.Padding(0, 4, 10, 0);
        this.controlsFlow.Size = new System.Drawing.Size(550, 38);
        this.controlsFlow.TabIndex = 1;

        // 
        // btnZoomIn
        // 
        this.btnZoomIn.AutoSize = true;
        this.btnZoomIn.BackColor = System.Drawing.Color.White;
        this.btnZoomIn.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnZoomIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        this.btnZoomIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnZoomIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnZoomIn.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.btnZoomIn.Location = new System.Drawing.Point(4, 4);
        this.btnZoomIn.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.btnZoomIn.Name = "btnZoomIn";
        this.btnZoomIn.Size = new System.Drawing.Size(95, 34);
        this.btnZoomIn.TabIndex = 0;
        this.btnZoomIn.Text = "🔍+ Zoom In";
        this.btnZoomIn.UseVisualStyleBackColor = false;
        this.btnZoomIn.Click += new System.EventHandler(this.btnZoomIn_Click);

        // 
        // btnZoomOut
        // 
        this.btnZoomOut.AutoSize = true;
        this.btnZoomOut.BackColor = System.Drawing.Color.White;
        this.btnZoomOut.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnZoomOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        this.btnZoomOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnZoomOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnZoomOut.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.btnZoomOut.Location = new System.Drawing.Point(107, 4);
        this.btnZoomOut.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.btnZoomOut.Name = "btnZoomOut";
        this.btnZoomOut.Size = new System.Drawing.Size(105, 34);
        this.btnZoomOut.TabIndex = 1;
        this.btnZoomOut.Text = "🔍- Zoom Out";
        this.btnZoomOut.UseVisualStyleBackColor = false;
        this.btnZoomOut.Click += new System.EventHandler(this.btnZoomOut_Click);

        // 
        // btnResetZoom
        // 
        this.btnResetZoom.AutoSize = true;
        this.btnResetZoom.BackColor = System.Drawing.Color.White;
        this.btnResetZoom.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnResetZoom.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        this.btnResetZoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnResetZoom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnResetZoom.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.btnResetZoom.Location = new System.Drawing.Point(220, 4);
        this.btnResetZoom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.btnResetZoom.Name = "btnResetZoom";
        this.btnResetZoom.Size = new System.Drawing.Size(55, 34);
        this.btnResetZoom.TabIndex = 2;
        this.btnResetZoom.Text = "100%";
        this.btnResetZoom.UseVisualStyleBackColor = false;
        this.btnResetZoom.Click += new System.EventHandler(this.btnResetZoom_Click);

        // 
        // btnFit
        // 
        this.btnFit.AutoSize = true;
        this.btnFit.BackColor = System.Drawing.Color.White;
        this.btnFit.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnFit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        this.btnFit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnFit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnFit.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.btnFit.Location = new System.Drawing.Point(283, 4);
        this.btnFit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.btnFit.Name = "btnFit";
        this.btnFit.Size = new System.Drawing.Size(95, 34);
        this.btnFit.TabIndex = 3;
        this.btnFit.Text = "Fit to Window";
        this.btnFit.UseVisualStyleBackColor = false;
        this.btnFit.Click += new System.EventHandler(this.btnFit_Click);

        // 
        // btnOpenDetails
        // 
        this.btnOpenDetails.AutoSize = true;
        this.btnOpenDetails.BackColor = System.Drawing.Color.FromArgb(29, 78, 216);
        this.btnOpenDetails.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnOpenDetails.FlatAppearance.BorderSize = 0;
        this.btnOpenDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOpenDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnOpenDetails.ForeColor = System.Drawing.Color.White;
        this.btnOpenDetails.Location = new System.Drawing.Point(390, 4);
        this.btnOpenDetails.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.btnOpenDetails.Name = "btnOpenDetails";
        this.btnOpenDetails.Size = new System.Drawing.Size(150, 34);
        this.btnOpenDetails.TabIndex = 4;
        this.btnOpenDetails.Text = "Open screenshot details";
        this.btnOpenDetails.UseVisualStyleBackColor = false;
        this.btnOpenDetails.Click += new System.EventHandler(this.btnOpenDetails_Click);

        // 
        // bottomPanel
        // 
        this.bottomPanel.BackColor = System.Drawing.Color.White;
        this.bottomPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.bottomPanel.Controls.Add(this.lblInfo);
        this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.bottomPanel.Location = new System.Drawing.Point(0, 649);
        this.bottomPanel.Name = "bottomPanel";
        this.bottomPanel.Padding = new System.Windows.Forms.Padding(16, 6, 16, 0);
        this.bottomPanel.Size = new System.Drawing.Size(1034, 32);
        this.bottomPanel.TabIndex = 1;

        // 
        // lblInfo
        // 
        this.lblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblInfo.Location = new System.Drawing.Point(16, 6);
        this.lblInfo.Name = "lblInfo";
        this.lblInfo.Size = new System.Drawing.Size(1000, 24);
        this.lblInfo.TabIndex = 0;
        this.lblInfo.Text = "Path: ";

        // 
        // imageContainer
        // 
        this.imageContainer.AutoScroll = true;
        this.imageContainer.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        this.imageContainer.Controls.Add(this.pictureBox);
        this.imageContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        this.imageContainer.Location = new System.Drawing.Point(0, 64);
        this.imageContainer.Name = "imageContainer";
        this.imageContainer.Size = new System.Drawing.Size(1034, 585);
        this.imageContainer.TabIndex = 2;

        // 
        // pictureBox
        // 
        this.pictureBox.Location = new System.Drawing.Point(0, 0);
        this.pictureBox.Name = "pictureBox";
        this.pictureBox.Size = new System.Drawing.Size(100, 50);
        this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.pictureBox.TabIndex = 0;
        this.pictureBox.TabStop = false;

        // 
        // ImagePreviewForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.ClientSize = new System.Drawing.Size(1034, 681);
        this.Controls.Add(this.imageContainer);
        this.Controls.Add(this.bottomPanel);
        this.Controls.Add(this.topPanel);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.Name = "ImagePreviewForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Image Preview";
        this.topPanel.ResumeLayout(false);
        this.topPanel.PerformLayout();
        this.controlsFlow.ResumeLayout(false);
        this.controlsFlow.PerformLayout();
        this.bottomPanel.ResumeLayout(false);
        this.imageContainer.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
        this.ResumeLayout(false);
    }
}

