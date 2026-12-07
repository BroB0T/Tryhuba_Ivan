namespace SkiResort
{
    partial class UserDataForm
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
            lblHint = new Label();
            cmbLevel = new ComboBox();
            lblLevel = new Label();
            trackShoe = new TrackBar();
            lblShoeValue = new Label();
            lblShoe = new Label();
            numWeight = new NumericUpDown();
            lblWeight = new Label();
            txtHeight = new TextBox();
            lblHeight = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackShoe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numWeight).BeginInit();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.Transparent;
            pnlMain.Controls.Add(btnNext);
            pnlMain.Controls.Add(btnBack);
            pnlMain.Controls.Add(lblHint);
            pnlMain.Controls.Add(cmbLevel);
            pnlMain.Controls.Add(lblLevel);
            pnlMain.Controls.Add(trackShoe);
            pnlMain.Controls.Add(lblShoeValue);
            pnlMain.Controls.Add(lblShoe);
            pnlMain.Controls.Add(numWeight);
            pnlMain.Controls.Add(lblWeight);
            pnlMain.Controls.Add(txtHeight);
            pnlMain.Controls.Add(lblHeight);
            pnlMain.Controls.Add(lblSubtitle);
            pnlMain.Controls.Add(lblTitle);
            pnlMain.Location = new Point(60, 70);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(560, 560);
            pnlMain.TabIndex = 0;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.FromArgb(14, 20, 28);
            btnNext.Enabled = false;
            btnNext.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(376, 478);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(150, 50);
            btnNext.TabIndex = 14;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(14, 20, 28);
            btnBack.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Kind = ButtonKind.Neutral;
            btnBack.Location = new Point(36, 478);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 50);
            btnBack.TabIndex = 13;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.ForeColor = Color.FromArgb(255, 120, 110);
            lblHint.Location = new Point(36, 384);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(363, 25);
            lblHint.TabIndex = 12;
            lblHint.Text = "Height must be between 100 and 220 cm";
            lblHint.Visible = false;
            // 
            // cmbLevel
            // 
            cmbLevel.BackColor = Color.FromArgb(30, 42, 56);
            cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLevel.FlatStyle = FlatStyle.Flat;
            cmbLevel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            cmbLevel.ForeColor = Color.White;
            cmbLevel.FormattingEnabled = true;
            cmbLevel.Location = new Point(36, 334);
            cmbLevel.Name = "cmbLevel";
            cmbLevel.Size = new Size(490, 36);
            cmbLevel.TabIndex = 11;
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(36, 305);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(92, 25);
            lblLevel.TabIndex = 10;
            lblLevel.Text = "Skill level";
            // 
            // trackShoe
            // 
            trackShoe.BackColor = Color.FromArgb(24, 33, 44);
            trackShoe.Location = new Point(32, 245);
            trackShoe.Maximum = 48;
            trackShoe.Minimum = 30;
            trackShoe.Name = "trackShoe";
            trackShoe.Size = new Size(500, 56);
            trackShoe.TabIndex = 9;
            trackShoe.Value = 42;
            trackShoe.ValueChanged += trackShoe_ValueChanged;
            // 
            // lblShoeValue
            // 
            lblShoeValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblShoeValue.ForeColor = Color.FromArgb(46, 190, 110);
            lblShoeValue.Location = new Point(426, 211);
            lblShoeValue.Name = "lblShoeValue";
            lblShoeValue.Size = new Size(100, 28);
            lblShoeValue.TabIndex = 8;
            lblShoeValue.Text = "42";
            lblShoeValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblShoe
            // 
            lblShoe.AutoSize = true;
            lblShoe.Location = new Point(36, 215);
            lblShoe.Name = "lblShoe";
            lblShoe.Size = new Size(131, 25);
            lblShoe.TabIndex = 7;
            lblShoe.Text = "Shoe size (EU)";
            // 
            // numWeight
            // 
            numWeight.BackColor = Color.FromArgb(30, 42, 56);
            numWeight.BorderStyle = BorderStyle.FixedSingle;
            numWeight.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            numWeight.ForeColor = Color.White;
            numWeight.Location = new Point(296, 154);
            numWeight.Maximum = new decimal(new int[] { 150, 0, 0, 0 });
            numWeight.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
            numWeight.Name = "numWeight";
            numWeight.Size = new Size(230, 36);
            numWeight.TabIndex = 6;
            numWeight.Value = new decimal(new int[] { 70, 0, 0, 0 });
            // 
            // lblWeight
            // 
            lblWeight.AutoSize = true;
            lblWeight.Location = new Point(296, 125);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(105, 25);
            lblWeight.TabIndex = 5;
            lblWeight.Text = "Weight, kg";
            // 
            // txtHeight
            // 
            txtHeight.BackColor = Color.FromArgb(30, 42, 56);
            txtHeight.BorderStyle = BorderStyle.FixedSingle;
            txtHeight.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtHeight.ForeColor = Color.White;
            txtHeight.Location = new Point(36, 154);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(230, 36);
            txtHeight.TabIndex = 4;
            txtHeight.Text = "175";
            txtHeight.TextChanged += txtHeight_TextChanged;
            // 
            // lblHeight
            // 
            lblHeight.AutoSize = true;
            lblHeight.Location = new Point(36, 125);
            lblHeight.Name = "lblHeight";
            lblHeight.Size = new Size(106, 25);
            lblHeight.TabIndex = 3;
            lblHeight.Text = "Height, cm";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.FromArgb(160, 176, 192);
            lblSubtitle.Location = new Point(36, 74);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(364, 25);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "We use them to pick the right equipment";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.Location = new Point(32, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(334, 54);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Your parameters";
            // 
            // UserDataForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1200, 700);
            Controls.Add(pnlMain);
            Name = "UserDataForm";
            Text = "Skier parameters";
            Load += UserDataForm_Load;
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackShoe).EndInit();
            ((System.ComponentModel.ISupportInitialize)numWeight).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private SkiResort.GlassPanel pnlMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.TextBox txtHeight;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.NumericUpDown numWeight;
        private System.Windows.Forms.Label lblShoe;
        private System.Windows.Forms.Label lblShoeValue;
        private System.Windows.Forms.TrackBar trackShoe;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.ComboBox cmbLevel;
        private System.Windows.Forms.Label lblHint;
        private SkiResort.StyledButton btnBack;
        private SkiResort.StyledButton btnNext;
    }
}
