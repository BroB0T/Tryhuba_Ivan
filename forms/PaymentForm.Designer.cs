namespace SkiResort
{
    partial class PaymentForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PaymentForm));
            pnlSummary = new GlassPanel();
            lblSumTotal = new Label();
            lblTotalCaption = new Label();
            lblSumLines = new Label();
            lblSumTitle = new Label();
            pnlPay = new GlassPanel();
            btnPay = new StyledButton();
            btnBack = new StyledButton();
            lblStatus = new Label();
            mskCvv = new MaskedTextBox();
            lblCvv = new Label();
            mskExpiry = new MaskedTextBox();
            lblExpiry = new Label();
            txtHolder = new TextBox();
            lblHolder = new Label();
            mskNumber = new MaskedTextBox();
            lblCardNumber = new Label();
            lblDemo = new Label();
            lblAmount = new Label();
            lblAmountCaption = new Label();
            cardPreview = new Panel();
            lblSecure = new Label();
            lblPayTitle = new Label();
            pnlSuccess = new GlassPanel();
            btnFinish = new StyledButton();
            lblIssued = new Label();
            lblSuccessSub = new Label();
            lblSuccessTitle = new Label();
            lblCheck = new Panel();
            timerPay = new System.Windows.Forms.Timer(components);
            pnlSummary.SuspendLayout();
            pnlPay.SuspendLayout();
            pnlSuccess.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.Transparent;
            pnlSummary.Controls.Add(lblSumTotal);
            pnlSummary.Controls.Add(lblTotalCaption);
            pnlSummary.Controls.Add(lblSumLines);
            pnlSummary.Controls.Add(lblSumTitle);
            pnlSummary.Location = new Point(50, 60);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(400, 580);
            pnlSummary.TabIndex = 0;
            // 
            // lblSumTotal
            // 
            lblSumTotal.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblSumTotal.ForeColor = Color.FromArgb(46, 190, 110);
            lblSumTotal.Location = new Point(120, 506);
            lblSumTotal.Name = "lblSumTotal";
            lblSumTotal.Size = new Size(252, 44);
            lblSumTotal.TabIndex = 4;
            lblSumTotal.Text = "$0.00";
            lblSumTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotalCaption.ForeColor = Color.FromArgb(160, 176, 192);
            lblTotalCaption.Location = new Point(28, 520);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(70, 32);
            lblTotalCaption.TabIndex = 3;
            lblTotalCaption.Text = "Total";
            // 
            // lblSumLines
            // 
            lblSumLines.Font = new Font("Consolas", 10F);
            lblSumLines.Location = new Point(28, 76);
            lblSumLines.Name = "lblSumLines";
            lblSumLines.Size = new Size(350, 400);
            lblSumLines.TabIndex = 2;
            // 
            // lblSumTitle
            // 
            lblSumTitle.AutoSize = true;
            lblSumTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSumTitle.Location = new Point(28, 24);
            lblSumTitle.Name = "lblSumTitle";
            lblSumTitle.Size = new Size(271, 46);
            lblSumTitle.TabIndex = 1;
            lblSumTitle.Text = "Order summary";
            // 
            // pnlPay
            // 
            pnlPay.BackColor = Color.Transparent;
            pnlPay.Controls.Add(btnPay);
            pnlPay.Controls.Add(btnBack);
            pnlPay.Controls.Add(lblStatus);
            pnlPay.Controls.Add(mskCvv);
            pnlPay.Controls.Add(lblCvv);
            pnlPay.Controls.Add(mskExpiry);
            pnlPay.Controls.Add(lblExpiry);
            pnlPay.Controls.Add(txtHolder);
            pnlPay.Controls.Add(lblHolder);
            pnlPay.Controls.Add(mskNumber);
            pnlPay.Controls.Add(lblCardNumber);
            pnlPay.Controls.Add(lblDemo);
            pnlPay.Controls.Add(lblAmount);
            pnlPay.Controls.Add(lblAmountCaption);
            pnlPay.Controls.Add(cardPreview);
            pnlPay.Controls.Add(lblSecure);
            pnlPay.Controls.Add(lblPayTitle);
            pnlPay.Location = new Point(470, 60);
            pnlPay.Name = "pnlPay";
            pnlPay.Size = new Size(680, 580);
            pnlPay.TabIndex = 5;
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.Transparent;
            btnPay.Enabled = false;
            btnPay.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(528, 520);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(120, 52);
            btnPay.TabIndex = 22;
            btnPay.Text = "Pay";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Transparent;
            btnBack.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Kind = ButtonKind.Neutral;
            btnBack.Location = new Point(410, 520);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(110, 52);
            btnBack.TabIndex = 21;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblStatus
            // 
            lblStatus.ForeColor = Color.FromArgb(160, 176, 192);
            lblStatus.Location = new Point(410, 456);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(238, 24);
            lblStatus.TabIndex = 20;
            lblStatus.Text = "Processing payment...";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            lblStatus.Visible = false;
            // 
            // mskCvv
            // 
            mskCvv.BackColor = Color.FromArgb(30, 42, 56);
            mskCvv.BorderStyle = BorderStyle.FixedSingle;
            mskCvv.Font = new Font("Consolas", 13F, FontStyle.Bold);
            mskCvv.ForeColor = Color.White;
            mskCvv.Location = new Point(264, 484);
            mskCvv.Mask = "000";
            mskCvv.Name = "mskCvv";
            mskCvv.Size = new Size(120, 33);
            mskCvv.TabIndex = 19;
            mskCvv.UseSystemPasswordChar = true;
            mskCvv.Click += Mask_Enter;
            mskCvv.TextChanged += mskCvv_TextChanged;
            mskCvv.Enter += Mask_Enter;
            // 
            // lblCvv
            // 
            lblCvv.AutoSize = true;
            lblCvv.Location = new Point(264, 456);
            lblCvv.Name = "lblCvv";
            lblCvv.Size = new Size(48, 25);
            lblCvv.TabIndex = 18;
            lblCvv.Text = "CVV";
            // 
            // mskExpiry
            // 
            mskExpiry.BackColor = Color.FromArgb(30, 42, 56);
            mskExpiry.BorderStyle = BorderStyle.FixedSingle;
            mskExpiry.Font = new Font("Consolas", 13F, FontStyle.Bold);
            mskExpiry.ForeColor = Color.White;
            mskExpiry.Location = new Point(32, 484);
            mskExpiry.Mask = "00/00";
            mskExpiry.Name = "mskExpiry";
            mskExpiry.Size = new Size(200, 33);
            mskExpiry.TabIndex = 17;
            mskExpiry.Click += Mask_Enter;
            mskExpiry.TextChanged += mskExpiry_TextChanged;
            mskExpiry.Enter += Mask_Enter;
            // 
            // lblExpiry
            // 
            lblExpiry.AutoSize = true;
            lblExpiry.Location = new Point(32, 456);
            lblExpiry.Name = "lblExpiry";
            lblExpiry.Size = new Size(156, 25);
            lblExpiry.TabIndex = 16;
            lblExpiry.Text = "Expires (MM/YY)";
            // 
            // txtHolder
            // 
            txtHolder.BackColor = Color.FromArgb(30, 42, 56);
            txtHolder.BorderStyle = BorderStyle.FixedSingle;
            txtHolder.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtHolder.ForeColor = Color.White;
            txtHolder.Location = new Point(32, 412);
            txtHolder.Name = "txtHolder";
            txtHolder.Size = new Size(616, 36);
            txtHolder.TabIndex = 15;
            txtHolder.TextChanged += txtHolder_TextChanged;
            // 
            // lblHolder
            // 
            lblHolder.AutoSize = true;
            lblHolder.Location = new Point(32, 384);
            lblHolder.Name = "lblHolder";
            lblHolder.Size = new Size(160, 25);
            lblHolder.TabIndex = 14;
            lblHolder.Text = "Cardholder name";
            // 
            // mskNumber
            // 
            mskNumber.BackColor = Color.FromArgb(30, 42, 56);
            mskNumber.BorderStyle = BorderStyle.FixedSingle;
            mskNumber.Font = new Font("Consolas", 13F, FontStyle.Bold);
            mskNumber.ForeColor = Color.White;
            mskNumber.Location = new Point(32, 340);
            mskNumber.Mask = "0000 0000 0000 0000";
            mskNumber.Name = "mskNumber";
            mskNumber.Size = new Size(616, 33);
            mskNumber.TabIndex = 13;
            mskNumber.Click += Mask_Enter;
            mskNumber.TextChanged += mskNumber_TextChanged;
            mskNumber.Enter += Mask_Enter;
            // 
            // lblCardNumber
            // 
            lblCardNumber.AutoSize = true;
            lblCardNumber.Location = new Point(32, 312);
            lblCardNumber.Name = "lblCardNumber";
            lblCardNumber.Size = new Size(124, 25);
            lblCardNumber.TabIndex = 12;
            lblCardNumber.Text = "Card number";
            // 
            // lblDemo
            // 
            lblDemo.Font = new Font("Segoe UI", 10F);
            lblDemo.ForeColor = Color.FromArgb(160, 176, 192);
            lblDemo.Location = new Point(404, 219);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(250, 60);
            lblDemo.TabIndex = 11;
            lblDemo.Text = "Demo terminal: any valid-looking card works.";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblAmount.ForeColor = Color.FromArgb(46, 190, 110);
            lblAmount.Location = new Point(402, 138);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(169, 72);
            lblAmount.TabIndex = 10;
            lblAmount.Text = "$0.00";
            // 
            // lblAmountCaption
            // 
            lblAmountCaption.AutoSize = true;
            lblAmountCaption.ForeColor = Color.FromArgb(160, 176, 192);
            lblAmountCaption.Location = new Point(404, 112);
            lblAmountCaption.Name = "lblAmountCaption";
            lblAmountCaption.Size = new Size(141, 25);
            lblAmountCaption.TabIndex = 9;
            lblAmountCaption.Text = "Amount to pay";
            // 
            // cardPreview
            // 
            cardPreview.BackColor = Color.Transparent;
            cardPreview.BackgroundImage = Properties.Resources.card;
            cardPreview.Location = new Point(30, 100);
            cardPreview.Name = "cardPreview";
            cardPreview.Size = new Size(340, 190);
            cardPreview.TabIndex = 8;
            // 
            // lblSecure
            // 
            lblSecure.AutoSize = true;
            lblSecure.ForeColor = Color.FromArgb(160, 176, 192);
            lblSecure.Location = new Point(32, 70);
            lblSecure.Name = "lblSecure";
            lblSecure.Size = new Size(150, 25);
            lblSecure.TabIndex = 7;
            lblSecure.Text = "Secure payment";
            // 
            // lblPayTitle
            // 
            lblPayTitle.AutoSize = true;
            lblPayTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblPayTitle.Location = new Point(30, 24);
            lblPayTitle.Name = "lblPayTitle";
            lblPayTitle.Size = new Size(273, 46);
            lblPayTitle.TabIndex = 6;
            lblPayTitle.Text = "Payment details";
            // 
            // pnlSuccess
            // 
            pnlSuccess.BackColor = Color.Transparent;
            pnlSuccess.Controls.Add(btnFinish);
            pnlSuccess.Controls.Add(lblIssued);
            pnlSuccess.Controls.Add(lblSuccessSub);
            pnlSuccess.Controls.Add(lblSuccessTitle);
            pnlSuccess.Controls.Add(lblCheck);
            pnlSuccess.Location = new Point(268, 100);
            pnlSuccess.Name = "pnlSuccess";
            pnlSuccess.Size = new Size(600, 493);
            pnlSuccess.TabIndex = 23;
            // 
            // btnFinish
            // 
            btnFinish.BackColor = Color.Transparent;
            btnFinish.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnFinish.ForeColor = Color.White;
            btnFinish.Location = new Point(219, 388);
            btnFinish.Name = "btnFinish";
            btnFinish.Size = new Size(150, 52);
            btnFinish.TabIndex = 28;
            btnFinish.Text = "Finish";
            btnFinish.UseVisualStyleBackColor = false;
            btnFinish.Click += btnFinish_Click;
            // 
            // lblIssued
            // 
            lblIssued.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblIssued.Location = new Point(110, 236);
            lblIssued.Name = "lblIssued";
            lblIssued.Size = new Size(380, 190);
            lblIssued.TabIndex = 27;
            // 
            // lblSuccessSub
            // 
            lblSuccessSub.ForeColor = Color.FromArgb(160, 176, 192);
            lblSuccessSub.Location = new Point(0, 214);
            lblSuccessSub.Name = "lblSuccessSub";
            lblSuccessSub.Size = new Size(600, 28);
            lblSuccessSub.TabIndex = 26;
            lblSuccessSub.Text = "Please collect the following from our staff:";
            lblSuccessSub.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSuccessTitle
            // 
            lblSuccessTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblSuccessTitle.Location = new Point(-3, 147);
            lblSuccessTitle.Name = "lblSuccessTitle";
            lblSuccessTitle.Size = new Size(600, 70);
            lblSuccessTitle.TabIndex = 25;
            lblSuccessTitle.Text = "Payment successful";
            lblSuccessTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCheck
            // 
            lblCheck.BackgroundImage = (Image)resources.GetObject("lblCheck.BackgroundImage");
            lblCheck.Location = new Point(240, 33);
            lblCheck.Name = "lblCheck";
            lblCheck.Size = new Size(120, 120);
            lblCheck.TabIndex = 24;
            // 
            // timerPay
            // 
            timerPay.Interval = 1600;
            timerPay.Tick += timerPay_Tick;
            // 
            // PaymentForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = null;
            ClientSize = new Size(1200, 700);
            Controls.Add(pnlSuccess);
            Controls.Add(pnlPay);
            Controls.Add(pnlSummary);
            Name = "PaymentForm";
            Text = "Payment";
            Load += PaymentForm_Load;
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            pnlPay.ResumeLayout(false);
            pnlPay.PerformLayout();
            pnlSuccess.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private SkiResort.GlassPanel pnlSummary;
        private System.Windows.Forms.Label lblSumTitle;
        private System.Windows.Forms.Label lblSumLines;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblSumTotal;
        private SkiResort.GlassPanel pnlPay;
        private System.Windows.Forms.Label lblPayTitle;
        private System.Windows.Forms.Label lblSecure;
        private System.Windows.Forms.Panel cardPreview;
        private System.Windows.Forms.Label lblAmountCaption;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblDemo;
        private System.Windows.Forms.Label lblCardNumber;
        private System.Windows.Forms.MaskedTextBox mskNumber;
        private System.Windows.Forms.Label lblHolder;
        private System.Windows.Forms.TextBox txtHolder;
        private System.Windows.Forms.Label lblExpiry;
        private System.Windows.Forms.MaskedTextBox mskExpiry;
        private System.Windows.Forms.Label lblCvv;
        private System.Windows.Forms.MaskedTextBox mskCvv;
        private System.Windows.Forms.Label lblStatus;
        private SkiResort.StyledButton btnBack;
        private SkiResort.StyledButton btnPay;
        private SkiResort.GlassPanel pnlSuccess;
        private System.Windows.Forms.Panel lblCheck;
        private System.Windows.Forms.Label lblSuccessTitle;
        private System.Windows.Forms.Label lblSuccessSub;
        private System.Windows.Forms.Label lblIssued;
        private SkiResort.StyledButton btnFinish;
        private System.Windows.Forms.Timer timerPay;
    }
}
