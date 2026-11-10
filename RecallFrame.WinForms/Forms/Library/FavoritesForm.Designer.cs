namespace RecallFrame.WinForms.Forms.Library
{
    partial class FavoritesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblCount = new Label();
            lblOrder = new Label();
            lblEmpty = new Label();
            flpFavorites = new FlowLayoutPanel();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Favorites";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitle.Location = new Point(33, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Screenshots you marked for quick access.";
            //
            // lblCount
            //
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCount.Location = new Point(31, 112);
            lblCount.Name = "lblCount";
            lblCount.Text = "0 favorites";
            //
            // lblOrder
            //
            lblOrder.AutoSize = true;
            lblOrder.ForeColor = Color.FromArgb(107, 114, 128);
            lblOrder.Location = new Point(33, 142);
            lblOrder.Name = "lblOrder";
            lblOrder.Text = "Most recently added first";
            //
            // lblEmpty
            //
            lblEmpty.AutoSize = true;
            lblEmpty.BackColor = Color.White;
            lblEmpty.ForeColor = Color.FromArgb(107, 114, 128);
            lblEmpty.Location = new Point(36, 190);
            lblEmpty.Name = "lblEmpty";
            lblEmpty.Text = "No favorites yet. Star a screenshot to see it here.";
            lblEmpty.Visible = false;
            //
            // flpFavorites
            //
            flpFavorites.AutoScroll = true;
            flpFavorites.BackColor = Color.White;
            flpFavorites.Location = new Point(24, 175);
            flpFavorites.Name = "flpFavorites";
            flpFavorites.Size = new Size(950, 420);
            //
            // FavoritesForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.White;
            ClientSize = new Size(1000, 620);
            Controls.Add(lblEmpty);
            Controls.Add(flpFavorites);
            Controls.Add(lblOrder);
            Controls.Add(lblCount);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F);
            Name = "FavoritesForm";
            Text = "Favorites";
            Load += FavoritesForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblCount;
        private Label lblOrder;
        private Label lblEmpty;
        private FlowLayoutPanel flpFavorites;
    }
}