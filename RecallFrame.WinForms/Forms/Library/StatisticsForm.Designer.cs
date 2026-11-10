namespace RecallFrame.WinForms.Forms.Library
{
    partial class StatisticsForm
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
            pnlTotal = new Panel();
            lblTotalNote = new Label();
            lblTotalValue = new Label();
            lblTotalCaption = new Label();
            pnlOcr = new Panel();
            lblOcrNote = new Label();
            lblOcrValue = new Label();
            lblOcrCaption = new Label();
            pnlFav = new Panel();
            lblFavNote = new Label();
            lblFavValue = new Label();
            lblFavCaption = new Label();
            pnlCol = new Panel();
            lblColNote = new Label();
            lblColValue = new Label();
            lblColCaption = new Label();
            pnlProcessing = new Panel();
            lblFailedValue = new Label();
            lblFailedCaption = new Label();
            lblCompletedValue = new Label();
            lblCompletedCaption = new Label();
            lblProcessingTitle = new Label();
            pnlNote = new Panel();
            lblNoteText = new Label();
            lblNoteTitle = new Label();
            lblTotalIcon = new Label();
            lblOcrIcon = new Label();
            lblFavIcon = new Label();
            lblColIcon = new Label();
            sepProcessing1 = new Panel();
            sepProcessing2 = new Panel();
            lblNoteIcon = new Label();
            pnlTotal.SuspendLayout();
            pnlOcr.SuspendLayout();
            pnlFav.SuspendLayout();
            pnlCol.SuspendLayout();
            pnlProcessing.SuspendLayout();
            pnlNote.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Statistics";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitle.Location = new Point(33, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "A simple summary of your local screenshot library.";
            //
            // pnlTotal
            //
            pnlTotal.BackColor = Color.White;
            pnlTotal.BorderStyle = BorderStyle.FixedSingle;
            pnlTotal.Controls.Add(lblTotalNote);
            pnlTotal.Controls.Add(lblTotalValue);
            pnlTotal.Controls.Add(lblTotalCaption);
            pnlTotal.Controls.Add(lblTotalIcon);
            pnlTotal.Location = new Point(30, 115);
            pnlTotal.Name = "pnlTotal";
            pnlTotal.Size = new Size(205, 165);
            //
            // lblTotalCaption
            //
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblTotalCaption.Location = new Point(15, 62);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Text = "Total screenshots";
            //
            // lblTotalValue
            //
            lblTotalValue.AutoSize = true;
            lblTotalValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalValue.Location = new Point(12, 82);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Text = "0";
            //
            // lblTotalNote
            //
            lblTotalNote.AutoSize = true;
            lblTotalNote.Font = new Font("Segoe UI", 8.5F);
            lblTotalNote.ForeColor = Color.FromArgb(107, 114, 128);
            lblTotalNote.Location = new Point(15, 132);
            lblTotalNote.Name = "lblTotalNote";
            lblTotalNote.Text = "In your library";
            //
            // pnlOcr
            //
            pnlOcr.BackColor = Color.White;
            pnlOcr.BorderStyle = BorderStyle.FixedSingle;
            pnlOcr.Controls.Add(lblOcrNote);
            pnlOcr.Controls.Add(lblOcrValue);
            pnlOcr.Controls.Add(lblOcrCaption);
            pnlOcr.Controls.Add(lblOcrIcon);
            pnlOcr.Location = new Point(250, 115);
            pnlOcr.Name = "pnlOcr";
            pnlOcr.Size = new Size(205, 165);
            //
            // lblOcrCaption
            //
            lblOcrCaption.AutoSize = true;
            lblOcrCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblOcrCaption.Location = new Point(15, 62);
            lblOcrCaption.Name = "lblOcrCaption";
            lblOcrCaption.Text = "Searchable with OCR";
            //
            // lblOcrValue
            //
            lblOcrValue.AutoSize = true;
            lblOcrValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblOcrValue.Location = new Point(12, 82);
            lblOcrValue.Name = "lblOcrValue";
            lblOcrValue.Text = "0";
            //
            // lblOcrNote
            //
            lblOcrNote.AutoSize = true;
            lblOcrNote.Font = new Font("Segoe UI", 8.5F);
            lblOcrNote.ForeColor = Color.FromArgb(107, 114, 128);
            lblOcrNote.Location = new Point(15, 132);
            lblOcrNote.Name = "lblOcrNote";
            lblOcrNote.Text = "0% of library";
            //
            // pnlFav
            //
            pnlFav.BackColor = Color.White;
            pnlFav.BorderStyle = BorderStyle.FixedSingle;
            pnlFav.Controls.Add(lblFavNote);
            pnlFav.Controls.Add(lblFavValue);
            pnlFav.Controls.Add(lblFavCaption);
            pnlFav.Controls.Add(lblFavIcon);
            pnlFav.Location = new Point(470, 115);
            pnlFav.Name = "pnlFav";
            pnlFav.Size = new Size(205, 165);
            //
            // lblFavCaption
            //
            lblFavCaption.AutoSize = true;
            lblFavCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblFavCaption.Location = new Point(15, 62);
            lblFavCaption.Name = "lblFavCaption";
            lblFavCaption.Text = "Favorites";
            //
            // lblFavValue
            //
            lblFavValue.AutoSize = true;
            lblFavValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblFavValue.Location = new Point(12, 82);
            lblFavValue.Name = "lblFavValue";
            lblFavValue.Text = "0";
            //
            // lblFavNote
            //
            lblFavNote.AutoSize = true;
            lblFavNote.Font = new Font("Segoe UI", 8.5F);
            lblFavNote.ForeColor = Color.FromArgb(107, 114, 128);
            lblFavNote.Location = new Point(15, 132);
            lblFavNote.Name = "lblFavNote";
            lblFavNote.Text = "0% of library";
            //
            // pnlCol
            //
            pnlCol.BackColor = Color.White;
            pnlCol.BorderStyle = BorderStyle.FixedSingle;
            pnlCol.Controls.Add(lblColNote);
            pnlCol.Controls.Add(lblColValue);
            pnlCol.Controls.Add(lblColCaption);
            pnlCol.Controls.Add(lblColIcon);
            pnlCol.Location = new Point(690, 115);
            pnlCol.Name = "pnlCol";
            pnlCol.Size = new Size(205, 165);
            //
            // lblColCaption
            //
            lblColCaption.AutoSize = true;
            lblColCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblColCaption.Location = new Point(15, 62);
            lblColCaption.Name = "lblColCaption";
            lblColCaption.Text = "Collections";
            //
            // lblColValue
            //
            lblColValue.AutoSize = true;
            lblColValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblColValue.Location = new Point(12, 82);
            lblColValue.Name = "lblColValue";
            lblColValue.Text = "0";
            //
            // lblColNote
            //
            lblColNote.AutoSize = true;
            lblColNote.Font = new Font("Segoe UI", 8.5F);
            lblColNote.ForeColor = Color.FromArgb(107, 114, 128);
            lblColNote.Location = new Point(15, 132);
            lblColNote.Name = "lblColNote";
            lblColNote.Text = "Groups created";
            //
            // pnlProcessing
            //
            pnlProcessing.BackColor = Color.White;
            pnlProcessing.BorderStyle = BorderStyle.FixedSingle;
            pnlProcessing.Controls.Add(lblFailedValue);
            pnlProcessing.Controls.Add(lblFailedCaption);
            pnlProcessing.Controls.Add(lblCompletedValue);
            pnlProcessing.Controls.Add(lblCompletedCaption);
            pnlProcessing.Controls.Add(lblProcessingTitle);
            pnlProcessing.Controls.Add(sepProcessing1);
            pnlProcessing.Controls.Add(sepProcessing2);
            pnlProcessing.Location = new Point(30, 295);
            pnlProcessing.Name = "pnlProcessing";
            pnlProcessing.Size = new Size(425, 140);
            //
            // lblProcessingTitle
            //
            lblProcessingTitle.AutoSize = true;
            lblProcessingTitle.Font = new Font("Segoe UI", 11F);
            lblProcessingTitle.Location = new Point(15, 15);
            lblProcessingTitle.Name = "lblProcessingTitle";
            lblProcessingTitle.Text = "Processing overview";
            //
            // lblCompletedCaption
            //
            lblCompletedCaption.AutoSize = true;
            lblCompletedCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblCompletedCaption.Location = new Point(15, 62);
            lblCompletedCaption.Name = "lblCompletedCaption";
            lblCompletedCaption.Text = "Successfully processed";
            //
            // lblCompletedValue
            //
            lblCompletedValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCompletedValue.Location = new Point(300, 62);
            lblCompletedValue.Name = "lblCompletedValue";
            lblCompletedValue.Size = new Size(105, 20);
            lblCompletedValue.Text = "0";
            lblCompletedValue.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblFailedCaption
            //
            lblFailedCaption.AutoSize = true;
            lblFailedCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblFailedCaption.Location = new Point(15, 104);
            lblFailedCaption.Name = "lblFailedCaption";
            lblFailedCaption.Text = "Failed";
            //
            // lblFailedValue
            //
            lblFailedValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFailedValue.ForeColor = Color.FromArgb(192, 57, 43);
            lblFailedValue.Location = new Point(300, 104);
            lblFailedValue.Name = "lblFailedValue";
            lblFailedValue.Size = new Size(105, 20);
            lblFailedValue.Text = "0";
            lblFailedValue.TextAlign = ContentAlignment.MiddleRight;
            //
            // pnlNote
            //
            pnlNote.BackColor = Color.FromArgb(245, 247, 249);
            pnlNote.BorderStyle = BorderStyle.FixedSingle;
            pnlNote.Controls.Add(lblNoteText);
            pnlNote.Controls.Add(lblNoteTitle);
            pnlNote.Controls.Add(lblNoteIcon);
            pnlNote.Location = new Point(30, 455);
            pnlNote.Name = "pnlNote";
            pnlNote.Size = new Size(865, 65);
            //
            // lblNoteTitle
            //
            lblNoteTitle.AutoSize = true;
            lblNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNoteTitle.Location = new Point(48, 10);
            lblNoteTitle.Name = "lblNoteTitle";
            lblNoteTitle.Text = "All statistics are calculated locally";
            //
            // lblNoteText
            //
            lblNoteText.AutoSize = true;
            lblNoteText.ForeColor = Color.FromArgb(107, 114, 128);
            lblNoteText.Location = new Point(48, 34);
            lblNoteText.Name = "lblNoteText";
            lblNoteText.Text = "No usage data is shared outside this computer.";
            //
            // lblTotalIcon
            //
            lblTotalIcon.BackColor = Color.FromArgb(232, 241, 251);
            lblTotalIcon.Font = new Font("Segoe MDL2 Assets", 13F);
            lblTotalIcon.ForeColor = Color.FromArgb(68, 111, 183);
            lblTotalIcon.Location = new Point(15, 15);
            lblTotalIcon.Name = "lblTotalIcon";
            lblTotalIcon.Size = new Size(36, 36);
            lblTotalIcon.Text = "\uE91B";
            lblTotalIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblOcrIcon
            //
            lblOcrIcon.BackColor = Color.FromArgb(232, 241, 251);
            lblOcrIcon.Font = new Font("Segoe MDL2 Assets", 13F);
            lblOcrIcon.ForeColor = Color.FromArgb(68, 111, 183);
            lblOcrIcon.Location = new Point(15, 15);
            lblOcrIcon.Name = "lblOcrIcon";
            lblOcrIcon.Size = new Size(36, 36);
            lblOcrIcon.Text = "\uE8A5";
            lblOcrIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblFavIcon
            //
            lblFavIcon.BackColor = Color.FromArgb(232, 241, 251);
            lblFavIcon.Font = new Font("Segoe MDL2 Assets", 13F);
            lblFavIcon.ForeColor = Color.FromArgb(68, 111, 183);
            lblFavIcon.Location = new Point(15, 15);
            lblFavIcon.Name = "lblFavIcon";
            lblFavIcon.Size = new Size(36, 36);
            lblFavIcon.Text = "\uE734";
            lblFavIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblColIcon
            //
            lblColIcon.BackColor = Color.FromArgb(232, 241, 251);
            lblColIcon.Font = new Font("Segoe MDL2 Assets", 13F);
            lblColIcon.ForeColor = Color.FromArgb(68, 111, 183);
            lblColIcon.Location = new Point(15, 15);
            lblColIcon.Name = "lblColIcon";
            lblColIcon.Size = new Size(36, 36);
            lblColIcon.Text = "\uE8B7";
            lblColIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // sepProcessing1
            //
            sepProcessing1.BackColor = Color.FromArgb(229, 231, 235);
            sepProcessing1.Location = new Point(15, 50);
            sepProcessing1.Name = "sepProcessing1";
            sepProcessing1.Size = new Size(390, 1);
            //
            // sepProcessing2
            //
            sepProcessing2.BackColor = Color.FromArgb(229, 231, 235);
            sepProcessing2.Location = new Point(15, 92);
            sepProcessing2.Name = "sepProcessing2";
            sepProcessing2.Size = new Size(390, 1);
            //
            // lblNoteIcon
            //
            lblNoteIcon.Font = new Font("Segoe MDL2 Assets", 12F);
            lblNoteIcon.ForeColor = Color.FromArgb(34, 139, 84);
            lblNoteIcon.Location = new Point(12, 18);
            lblNoteIcon.Name = "lblNoteIcon";
            lblNoteIcon.Size = new Size(28, 28);
            lblNoteIcon.Text = "\uE73E";
            lblNoteIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // StatisticsForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.White;
            ClientSize = new Size(930, 550);
            Controls.Add(pnlNote);
            Controls.Add(pnlProcessing);
            Controls.Add(pnlCol);
            Controls.Add(pnlFav);
            Controls.Add(pnlOcr);
            Controls.Add(pnlTotal);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F);
            Name = "StatisticsForm";
            Text = "Statistics";
            Load += StatisticsForm_Load;
            pnlTotal.ResumeLayout(false);
            pnlTotal.PerformLayout();
            pnlOcr.ResumeLayout(false);
            pnlOcr.PerformLayout();
            pnlFav.ResumeLayout(false);
            pnlFav.PerformLayout();
            pnlCol.ResumeLayout(false);
            pnlCol.PerformLayout();
            pnlProcessing.ResumeLayout(false);
            pnlProcessing.PerformLayout();
            pnlNote.ResumeLayout(false);
            pnlNote.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlTotal;
        private Label lblTotalCaption;
        private Label lblTotalValue;
        private Label lblTotalNote;
        private Panel pnlOcr;
        private Label lblOcrCaption;
        private Label lblOcrValue;
        private Label lblOcrNote;
        private Panel pnlFav;
        private Label lblFavCaption;
        private Label lblFavValue;
        private Label lblFavNote;
        private Panel pnlCol;
        private Label lblColCaption;
        private Label lblColValue;
        private Label lblColNote;
        private Panel pnlProcessing;
        private Label lblProcessingTitle;
        private Label lblCompletedCaption;
        private Label lblCompletedValue;
        private Label lblFailedCaption;
        private Label lblFailedValue;
        private Panel pnlNote;
        private Label lblNoteTitle;
        private Label lblNoteText;
        private Label lblTotalIcon;
        private Label lblOcrIcon;
        private Label lblFavIcon;
        private Label lblColIcon;
        private Panel sepProcessing1;
        private Panel sepProcessing2;
        private Label lblNoteIcon;
    }
}