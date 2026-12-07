namespace SkiResort
{
    partial class PassForm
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
            pnlMain = new GlassPanel();
            btnNext = new StyledButton();
            btnBack = new StyledButton();
            lblNote = new Label();
            lblPrice = new Label();
            lblTotalCaption = new Label();
            lblPerDay = new Label();
            numDays = new NumericUpDown();
            lblDays = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDays).BeginInit();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.Transparent;
            pnlMain.Controls.Add(btnNext);
            pnlMain.Controls.Add(btnBack);
            pnlMain.Controls.Add(lblNote);
            pnlMain.Controls.Add(lblPrice);
            pnlMain.Controls.Add(lblTotalCaption);
            pnlMain.Controls.Add(lblPerDay);
            pnlMain.Controls.Add(numDays);
            pnlMain.Controls.Add(lblDays);
            pnlMain.Controls.Add(lblSubtitle);
            pnlMain.Controls.Add(lblTitle);
            pnlMain.Location = new Point(340, 100);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(520, 500);
            pnlMain.TabIndex = 0;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.Transparent;
            btnNext.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(334, 420);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(150, 50);
            btnNext.TabIndex = 10;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Transparent;
            btnBack.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Kind = ButtonKind.Neutral;
            btnBack.Location = new Point(36, 420);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 50);
            btnBack.TabIndex = 9;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblNote
            // 
            lblNote.ForeColor = Color.FromArgb(160, 176, 192);
            lblNote.Location = new Point(36, 360);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(450, 44);
            lblNote.TabIndex = 8;
            lblNote.Text = "Equipment rental and hotel nights use the same number of days.";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(46, 190, 110);
            lblPrice.Location = new Point(36, 274);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(212, 89);
            lblPrice.TabIndex = 7;
            lblPrice.Text = "$0.00";
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.ForeColor = Color.FromArgb(160, 176, 192);
            lblTotalCaption.Location = new Point(36, 250);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(93, 25);
            lblTotalCaption.TabIndex = 6;
            lblTotalCaption.Text = "Pass total";
            // 
            // lblPerDay
            // 
            lblPerDay.AutoSize = true;
            lblPerDay.ForeColor = Color.FromArgb(160, 176, 192);
            lblPerDay.Location = new Point(256, 172);
            lblPerDay.Name = "lblPerDay";
            lblPerDay.Size = new Size(0, 25);
            lblPerDay.TabIndex = 5;
            // 
            // numDays
            // 
            numDays.BackColor = Color.FromArgb(30, 42, 56);
            numDays.BorderStyle = BorderStyle.FixedSingle;
            numDays.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            numDays.ForeColor = Color.WhiteSmoke;
            numDays.Location = new Point(36, 158);
            numDays.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            numDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDays.Name = "numDays";
            numDays.Size = new Size(200, 56);
            numDays.TabIndex = 4;
            numDays.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numDays.ValueChanged += numDays_ValueChanged;
            // 
            // lblDays
            // 
            lblDays.AutoSize = true;
            lblDays.Location = new Point(36, 128);
            lblDays.Name = "lblDays";
            lblDays.Size = new Size(205, 25);
            lblDays.TabIndex = 3;
            lblDays.Text = "Number of days (1-30)";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.FromArgb(160, 176, 192);
            lblSubtitle.Location = new Point(36, 82);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(296, 25);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Valid on all lifts, one pass per day";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.Location = new Point(32, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(172, 54);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Ski pass";
            // 
            // PassForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = Properties.Resources.baseBackground;
            ClientSize = new Size(1200, 700);
            Controls.Add(pnlMain);
            Name = "PassForm";
            Text = "Ski pass";
            Load += PassForm_Load;
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDays).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private SkiResort.GlassPanel pnlMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.NumericUpDown numDays;
        private System.Windows.Forms.Label lblPerDay;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblNote;
        private SkiResort.StyledButton btnBack;
        private SkiResort.StyledButton btnNext;
    }
}
