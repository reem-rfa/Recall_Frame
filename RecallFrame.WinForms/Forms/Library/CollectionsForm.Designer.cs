namespace RecallFrame.WinForms.Forms.Library
{
    partial class CollectionsForm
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
            btnNew = new Button();
            lblEmpty = new Label();
            flpCollections = new FlowLayoutPanel();
            pnlNote = new Panel();
            lblNoteIcon = new Label();
            lblNoteText = new Label();
            lblNoteTitle = new Label();
            pnlNote.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Collections";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitle.Location = new Point(33, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Organize screenshots into simple groups.";
            //
            // btnNew
            //
            btnNew.BackColor = Color.FromArgb(68, 111, 183);
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(810, 30);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(160, 38);
            btnNew.Text = "+  New collection";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            //
            // lblEmpty
            //
            lblEmpty.AutoSize = true;
            lblEmpty.BackColor = Color.White;
            lblEmpty.ForeColor = Color.FromArgb(107, 114, 128);
            lblEmpty.Location = new Point(36, 125);
            lblEmpty.Name = "lblEmpty";
            lblEmpty.Text = "No collections yet. Click \"New collection\" to create one.";
            lblEmpty.Visible = false;
            //
            // flpCollections
            //
            flpCollections.AutoScroll = true;
            flpCollections.BackColor = Color.White;
            flpCollections.Location = new Point(24, 110);
            flpCollections.Name = "flpCollections";
            flpCollections.Size = new Size(950, 395);
            //
            // pnlNote
            //
            pnlNote.BackColor = Color.FromArgb(245, 247, 249);
            pnlNote.BorderStyle = BorderStyle.FixedSingle;
            pnlNote.Controls.Add(lblNoteText);
            pnlNote.Controls.Add(lblNoteTitle);
            pnlNote.Controls.Add(lblNoteIcon);
            pnlNote.Location = new Point(30, 515);
            pnlNote.Name = "pnlNote";
            pnlNote.Size = new Size(940, 65);
            //
            // lblNoteIcon
            //
            lblNoteIcon.Font = new Font("Segoe MDL2 Assets", 12F);
            lblNoteIcon.ForeColor = Color.FromArgb(68, 111, 183);
            lblNoteIcon.Location = new Point(12, 18);
            lblNoteIcon.Name = "lblNoteIcon";
            lblNoteIcon.Size = new Size(28, 28);
            lblNoteIcon.Text = "\uE8B7";
            lblNoteIcon.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblNoteTitle
            //
            lblNoteTitle.AutoSize = true;
            lblNoteTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNoteTitle.Location = new Point(48, 10);
            lblNoteTitle.Name = "lblNoteTitle";
            lblNoteTitle.Text = "Collections do not move your files";
            //
            // lblNoteText
            //
            lblNoteText.AutoSize = true;
            lblNoteText.ForeColor = Color.FromArgb(107, 114, 128);
            lblNoteText.Location = new Point(48, 34);
            lblNoteText.Name = "lblNoteText";
            lblNoteText.Text = "They are lightweight groups inside RecallFrame. Your original screenshots stay in their monitored folder.";
            //
            // CollectionsForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.White;
            ClientSize = new Size(1000, 600);
            Controls.Add(lblEmpty);
            Controls.Add(pnlNote);
            Controls.Add(flpCollections);
            Controls.Add(btnNew);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F);
            Name = "CollectionsForm";
            Text = "Collections";
            Load += CollectionsForm_Load;
            pnlNote.ResumeLayout(false);
            pnlNote.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnNew;
        private Label lblEmpty;
        private FlowLayoutPanel flpCollections;
        private Panel pnlNote;
        private Label lblNoteIcon;
        private Label lblNoteTitle;
        private Label lblNoteText;
    }
}