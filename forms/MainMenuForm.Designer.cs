namespace SkiResort
{
    partial class MainMenuForm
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
            pnlMenu = new GlassPanel();
            lblPassInfo = new Label();
            btnPassOnly = new StyledButton();
            lblFullInfo = new Label();
            btnFullSet = new StyledButton();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlMenu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.Transparent;
            pnlMenu.Controls.Add(lblPassInfo);
            pnlMenu.Controls.Add(btnPassOnly);
            pnlMenu.Controls.Add(lblFullInfo);
            pnlMenu.Controls.Add(btnFullSet);
            pnlMenu.Controls.Add(lblSubtitle);
            pnlMenu.Controls.Add(lblTitle);
            pnlMenu.Location = new Point(60, 110);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(560, 470);
            pnlMenu.TabIndex = 0;
            // 
            // lblPassInfo
            // 
            lblPassInfo.AutoSize = true;
            lblPassInfo.ForeColor = Color.FromArgb(160, 176, 192);
            lblPassInfo.Location = new Point(38, 400);
            lblPassInfo.Name = "lblPassInfo";
            lblPassInfo.Size = new Size(448, 25);
            lblPassInfo.TabIndex = 6;
            lblPassInfo.Text = "Already have your own equipment? Just get a pass.";
            // 
            // btnPassOnly
            // 
            btnPassOnly.BackColor = Color.FromArgb(14, 20, 28);
            btnPassOnly.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnPassOnly.ForeColor = Color.White;
            btnPassOnly.Kind = ButtonKind.Neutral;
            btnPassOnly.Location = new Point(32, 310);
            btnPassOnly.Name = "btnPassOnly";
            btnPassOnly.Size = new Size(496, 84);
            btnPassOnly.TabIndex = 5;
            btnPassOnly.Text = "Ski pass only";
            btnPassOnly.UseVisualStyleBackColor = false;
            btnPassOnly.Click += btnPassOnly_Click;
            // 
            // lblFullInfo
            // 
            lblFullInfo.AutoSize = true;
            lblFullInfo.ForeColor = Color.FromArgb(160, 176, 192);
            lblFullInfo.Location = new Point(38, 250);
            lblFullInfo.Name = "lblFullInfo";
            lblFullInfo.Size = new Size(372, 25);
            lblFullInfo.TabIndex = 4;
            lblFullInfo.Text = "Equipment rental, hotel room and ski pass";
            // 
            // btnFullSet
            // 
            btnFullSet.BackColor = Color.FromArgb(14, 20, 28);
            btnFullSet.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnFullSet.ForeColor = Color.White;
            btnFullSet.Location = new Point(32, 160);
            btnFullSet.Name = "btnFullSet";
            btnFullSet.Size = new Size(496, 84);
            btnFullSet.TabIndex = 3;
            btnFullSet.Text = "Full set";
            btnFullSet.UseVisualStyleBackColor = false;
            btnFullSet.Click += btnFullSet_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI Semibold", 13F);
            lblSubtitle.ForeColor = Color.FromArgb(160, 176, 192);
            lblSubtitle.Location = new Point(38, 104);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(196, 30);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Weekend terminal";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 38F, FontStyle.Bold);
            lblTitle.Location = new Point(32, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(393, 86);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "SKI RESORT";
            // 
            // MainMenuForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = Properties.Resources.baseBackground;
            ClientSize = new Size(1200, 700);
            Controls.Add(pnlMenu);
            Name = "MainMenuForm";
            Text = "Ski Resort Terminal";
            Load += MainMenuForm_Load;
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private SkiResort.GlassPanel pnlMenu;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private SkiResort.StyledButton btnFullSet;
        private System.Windows.Forms.Label lblFullInfo;
        private SkiResort.StyledButton btnPassOnly;
        private System.Windows.Forms.Label lblPassInfo;
    }
}
