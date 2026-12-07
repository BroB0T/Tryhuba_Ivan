namespace SkiResort
{
    partial class EquipmentForm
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
            pnlBoots = new GlassPanel();
            flowBoots = new FlowLayoutPanel();
            lblBoots = new Label();
            pnlSkis = new GlassPanel();
            flowSkis = new FlowLayoutPanel();
            lblSkis = new Label();
            pnlPoles = new GlassPanel();
            flowPoles = new FlowLayoutPanel();
            lblPoles = new Label();
            btnBack = new StyledButton();
            lblSelected = new Label();
            btnNext = new StyledButton();
            pnlBoots.SuspendLayout();
            pnlSkis.SuspendLayout();
            pnlPoles.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(474, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Choose your equipment";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.ForeColor = Color.FromArgb(170, 190, 215);
            lblSubtitle.Location = new Point(12, 63);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(482, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Best matches come first. Pick one item in each column.";
            // 
            // pnlBoots
            // 
            pnlBoots.BackColor = Color.Transparent;
            pnlBoots.Controls.Add(flowBoots);
            pnlBoots.Controls.Add(lblBoots);
            pnlBoots.Location = new Point(55, 99);
            pnlBoots.Name = "pnlBoots";
            pnlBoots.Size = new Size(350, 500);
            pnlBoots.TabIndex = 2;
            // 
            // flowBoots
            // 
            flowBoots.AutoScroll = true;
            flowBoots.BackColor = Color.FromArgb(20, 29, 40);
            flowBoots.FlowDirection = FlowDirection.TopDown;
            flowBoots.Location = new Point(10, 52);
            flowBoots.Name = "flowBoots";
            flowBoots.Padding = new Padding(6, 6, 0, 0);
            flowBoots.Size = new Size(330, 438);
            flowBoots.TabIndex = 4;
            flowBoots.WrapContents = false;
            // 
            // lblBoots
            // 
            lblBoots.AutoSize = true;
            lblBoots.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBoots.Location = new Point(20, 12);
            lblBoots.Name = "lblBoots";
            lblBoots.Size = new Size(82, 35);
            lblBoots.TabIndex = 3;
            lblBoots.Text = "Boots";
            // 
            // pnlSkis
            // 
            pnlSkis.BackColor = Color.Transparent;
            pnlSkis.Controls.Add(flowSkis);
            pnlSkis.Controls.Add(lblSkis);
            pnlSkis.Location = new Point(425, 99);
            pnlSkis.Name = "pnlSkis";
            pnlSkis.Size = new Size(350, 500);
            pnlSkis.TabIndex = 5;
            // 
            // flowSkis
            // 
            flowSkis.AutoScroll = true;
            flowSkis.BackColor = Color.FromArgb(20, 29, 40);
            flowSkis.FlowDirection = FlowDirection.TopDown;
            flowSkis.Location = new Point(10, 52);
            flowSkis.Name = "flowSkis";
            flowSkis.Padding = new Padding(6, 6, 0, 0);
            flowSkis.Size = new Size(330, 438);
            flowSkis.TabIndex = 7;
            flowSkis.WrapContents = false;
            // 
            // lblSkis
            // 
            lblSkis.AutoSize = true;
            lblSkis.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblSkis.Location = new Point(20, 12);
            lblSkis.Name = "lblSkis";
            lblSkis.Size = new Size(61, 35);
            lblSkis.TabIndex = 6;
            lblSkis.Text = "Skis";
            // 
            // pnlPoles
            // 
            pnlPoles.BackColor = Color.Transparent;
            pnlPoles.Controls.Add(flowPoles);
            pnlPoles.Controls.Add(lblPoles);
            pnlPoles.Location = new Point(795, 99);
            pnlPoles.Name = "pnlPoles";
            pnlPoles.Size = new Size(350, 500);
            pnlPoles.TabIndex = 8;
            // 
            // flowPoles
            // 
            flowPoles.AutoScroll = true;
            flowPoles.BackColor = Color.FromArgb(20, 29, 40);
            flowPoles.FlowDirection = FlowDirection.TopDown;
            flowPoles.Location = new Point(10, 52);
            flowPoles.Name = "flowPoles";
            flowPoles.Padding = new Padding(6, 6, 0, 0);
            flowPoles.Size = new Size(330, 438);
            flowPoles.TabIndex = 10;
            flowPoles.WrapContents = false;
            // 
            // lblPoles
            // 
            lblPoles.AutoSize = true;
            lblPoles.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblPoles.Location = new Point(20, 12);
            lblPoles.Name = "lblPoles";
            lblPoles.Size = new Size(76, 35);
            lblPoles.TabIndex = 9;
            lblPoles.Text = "Poles";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(14, 20, 28);
            btnBack.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Kind = ButtonKind.Neutral;
            btnBack.Location = new Point(55, 625);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 50);
            btnBack.TabIndex = 11;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblSelected
            // 
            lblSelected.BackColor = Color.Transparent;
            lblSelected.ForeColor = Color.White;
            lblSelected.Location = new Point(400, 647);
            lblSelected.Name = "lblSelected";
            lblSelected.Size = new Size(400, 28);
            lblSelected.TabIndex = 12;
            lblSelected.Text = "Selected: 0 of 3";
            lblSelected.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.FromArgb(14, 20, 28);
            btnNext.Enabled = false;
            btnNext.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(995, 625);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(150, 50);
            btnNext.TabIndex = 13;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // EquipmentForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1200, 700);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(btnNext);
            Controls.Add(lblSelected);
            Controls.Add(btnBack);
            Controls.Add(pnlPoles);
            Controls.Add(pnlSkis);
            Controls.Add(pnlBoots);
            Name = "EquipmentForm";
            Text = "Choose equipment";
            Load += EquipmentForm_Load;
            pnlBoots.ResumeLayout(false);
            pnlBoots.PerformLayout();
            pnlSkis.ResumeLayout(false);
            pnlSkis.PerformLayout();
            pnlPoles.ResumeLayout(false);
            pnlPoles.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private SkiResort.GlassPanel pnlBoots;
        private System.Windows.Forms.Label lblBoots;
        private System.Windows.Forms.FlowLayoutPanel flowBoots;
        private SkiResort.GlassPanel pnlSkis;
        private System.Windows.Forms.Label lblSkis;
        private System.Windows.Forms.FlowLayoutPanel flowSkis;
        private SkiResort.GlassPanel pnlPoles;
        private System.Windows.Forms.Label lblPoles;
        private System.Windows.Forms.FlowLayoutPanel flowPoles;
        private SkiResort.StyledButton btnBack;
        private System.Windows.Forms.Label lblSelected;
        private SkiResort.StyledButton btnNext;
    }
}
