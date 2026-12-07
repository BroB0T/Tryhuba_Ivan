namespace SkiResort
{
    partial class ReceiptForm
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
            paperReceipt = new Panel();
            lblReceipt = new Label();
            lblTitle = new Label();
            lblHint = new Label();
            btnPay = new StyledButton();
            btnCancel = new StyledButton();
            btnBack = new StyledButton();
            glassPanel1 = new GlassPanel();
            paperReceipt.SuspendLayout();
            glassPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // paperReceipt
            // 
            paperReceipt.BackColor = Color.Transparent;
            paperReceipt.BackgroundImage = Properties.Resources.receipt;
            paperReceipt.Controls.Add(lblReceipt);
            paperReceipt.Location = new Point(300, 20);
            paperReceipt.Name = "paperReceipt";
            paperReceipt.Size = new Size(480, 660);
            paperReceipt.TabIndex = 0;
            // 
            // lblReceipt
            // 
            lblReceipt.Font = new Font("Consolas", 9F);
            lblReceipt.ForeColor = Color.FromArgb(24, 24, 24);
            lblReceipt.Location = new Point(28, 28);
            lblReceipt.Name = "lblReceipt";
            lblReceipt.Size = new Size(424, 606);
            lblReceipt.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTitle.Location = new Point(27, 35);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(190, 62);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Receipt";
            // 
            // lblHint
            // 
            lblHint.BackColor = Color.Transparent;
            lblHint.ForeColor = Color.FromArgb(160, 176, 192);
            lblHint.Location = new Point(31, 115);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(300, 28);
            lblHint.TabIndex = 3;
            lblHint.Text = "Check the items and press Pay.";
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.Transparent;
            btnPay.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(56, 197);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(230, 56);
            btnPay.TabIndex = 4;
            btnPay.Text = "Pay";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Transparent;
            btnCancel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Kind = ButtonKind.Red;
            btnCancel.Location = new Point(56, 270);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(230, 56);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel order";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Transparent;
            btnBack.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Kind = ButtonKind.Neutral;
            btnBack.Location = new Point(56, 341);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(230, 56);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // glassPanel1
            // 
            glassPanel1.BackColor = Color.Transparent;
            glassPanel1.Controls.Add(btnBack);
            glassPanel1.Controls.Add(lblTitle);
            glassPanel1.Controls.Add(lblHint);
            glassPanel1.Controls.Add(btnPay);
            glassPanel1.Controls.Add(btnCancel);
            glassPanel1.Location = new Point(832, 20);
            glassPanel1.Name = "glassPanel1";
            glassPanel1.Size = new Size(331, 484);
            glassPanel1.TabIndex = 7;
            // 
            // ReceiptForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1200, 700);
            Controls.Add(glassPanel1);
            Controls.Add(paperReceipt);
            Name = "ReceiptForm";
            Text = "Receipt";
            Load += ReceiptForm_Load;
            paperReceipt.ResumeLayout(false);
            glassPanel1.ResumeLayout(false);
            glassPanel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel paperReceipt;
        private System.Windows.Forms.Label lblReceipt;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private SkiResort.StyledButton btnPay;
        private SkiResort.StyledButton btnCancel;
        private SkiResort.StyledButton btnBack;
        private GlassPanel glassPanel1;
    }
}
