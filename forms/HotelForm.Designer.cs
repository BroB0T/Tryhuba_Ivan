namespace SkiResort
{
    partial class HotelForm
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
            pnlLeft = new GlassPanel();
            btnNext = new StyledButton();
            btnBack = new StyledButton();
            clbServices = new CheckedListBox();
            lblServices = new Label();
            numRoom = new NumericUpDown();
            lblRoom = new Label();
            cmbFloor = new ComboBox();
            lblFloor = new Label();
            cmbType = new ComboBox();
            lblType = new Label();
            lblTitle = new Label();
            pnlRight = new GlassPanel();
            lblRoomPrice = new Label();
            lblRoomInfo = new Label();
            lblRoomTitle = new Label();
            picRoom = new PictureBox();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRoom).BeginInit();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picRoom).BeginInit();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.Transparent;
            pnlLeft.Controls.Add(btnNext);
            pnlLeft.Controls.Add(btnBack);
            pnlLeft.Controls.Add(clbServices);
            pnlLeft.Controls.Add(lblServices);
            pnlLeft.Controls.Add(numRoom);
            pnlLeft.Controls.Add(lblRoom);
            pnlLeft.Controls.Add(cmbFloor);
            pnlLeft.Controls.Add(lblFloor);
            pnlLeft.Controls.Add(cmbType);
            pnlLeft.Controls.Add(lblType);
            pnlLeft.Controls.Add(lblTitle);
            pnlLeft.Location = new Point(50, 60);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(500, 580);
            pnlLeft.TabIndex = 0;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.FromArgb(14, 20, 28);
            btnNext.Enabled = false;
            btnNext.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(316, 506);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(150, 50);
            btnNext.TabIndex = 11;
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
            btnBack.Location = new Point(34, 506);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 50);
            btnBack.TabIndex = 10;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // clbServices
            // 
            clbServices.BackColor = Color.FromArgb(30, 42, 56);
            clbServices.BorderStyle = BorderStyle.None;
            clbServices.CheckOnClick = true;
            clbServices.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            clbServices.ForeColor = Color.White;
            clbServices.FormattingEnabled = true;
            clbServices.Location = new Point(34, 274);
            clbServices.Name = "clbServices";
            clbServices.Size = new Size(432, 145);
            clbServices.TabIndex = 9;
            // 
            // lblServices
            // 
            lblServices.AutoSize = true;
            lblServices.Location = new Point(34, 245);
            lblServices.Name = "lblServices";
            lblServices.Size = new Size(129, 25);
            lblServices.TabIndex = 8;
            lblServices.Text = "Extra services";
            // 
            // numRoom
            // 
            numRoom.BackColor = Color.FromArgb(30, 42, 56);
            numRoom.BorderStyle = BorderStyle.FixedSingle;
            numRoom.Enabled = false;
            numRoom.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            numRoom.ForeColor = Color.White;
            numRoom.Location = new Point(266, 188);
            numRoom.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numRoom.Name = "numRoom";
            numRoom.ReadOnly = true;
            numRoom.Size = new Size(200, 36);
            numRoom.TabIndex = 7;
            // 
            // lblRoom
            // 
            lblRoom.AutoSize = true;
            lblRoom.Location = new Point(266, 160);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(134, 25);
            lblRoom.TabIndex = 6;
            lblRoom.Text = "Room number";
            // 
            // cmbFloor
            // 
            cmbFloor.BackColor = Color.FromArgb(30, 42, 56);
            cmbFloor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFloor.FlatStyle = FlatStyle.Flat;
            cmbFloor.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            cmbFloor.ForeColor = Color.White;
            cmbFloor.FormattingEnabled = true;
            cmbFloor.Location = new Point(34, 188);
            cmbFloor.Name = "cmbFloor";
            cmbFloor.Size = new Size(200, 36);
            cmbFloor.TabIndex = 5;
            cmbFloor.SelectionChangeCommitted += cmbFloor_SelectionChangeCommitted;
            // 
            // lblFloor
            // 
            lblFloor.AutoSize = true;
            lblFloor.Location = new Point(34, 160);
            lblFloor.Name = "lblFloor";
            lblFloor.Size = new Size(56, 25);
            lblFloor.TabIndex = 4;
            lblFloor.Text = "Floor";
            // 
            // cmbType
            // 
            cmbType.BackColor = Color.FromArgb(30, 42, 56);
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.FlatStyle = FlatStyle.Flat;
            cmbType.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            cmbType.ForeColor = Color.White;
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(34, 108);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(432, 36);
            cmbType.TabIndex = 3;
            cmbType.SelectionChangeCommitted += cmbType_SelectionChangeCommitted;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(34, 80);
            lblType.Name = "lblType";
            lblType.Size = new Size(105, 25);
            lblType.TabIndex = 2;
            lblType.Text = "Room type";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(219, 54);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Your room";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.Transparent;
            pnlRight.Controls.Add(lblRoomPrice);
            pnlRight.Controls.Add(lblRoomInfo);
            pnlRight.Controls.Add(lblRoomTitle);
            pnlRight.Controls.Add(picRoom);
            pnlRight.Location = new Point(570, 60);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(580, 580);
            pnlRight.TabIndex = 12;
            // 
            // lblRoomPrice
            // 
            lblRoomPrice.AutoSize = true;
            lblRoomPrice.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblRoomPrice.ForeColor = Color.FromArgb(46, 190, 110);
            lblRoomPrice.Location = new Point(26, 500);
            lblRoomPrice.Name = "lblRoomPrice";
            lblRoomPrice.Size = new Size(0, 41);
            lblRoomPrice.TabIndex = 16;
            // 
            // lblRoomInfo
            // 
            lblRoomInfo.ForeColor = Color.FromArgb(160, 176, 192);
            lblRoomInfo.Location = new Point(26, 422);
            lblRoomInfo.Name = "lblRoomInfo";
            lblRoomInfo.Size = new Size(520, 60);
            lblRoomInfo.TabIndex = 15;
            lblRoomInfo.Text = "Choose a room type to see how it looks.";
            // 
            // lblRoomTitle
            // 
            lblRoomTitle.AutoSize = true;
            lblRoomTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblRoomTitle.Location = new Point(24, 372);
            lblRoomTitle.Name = "lblRoomTitle";
            lblRoomTitle.Size = new Size(348, 50);
            lblRoomTitle.TabIndex = 14;
            lblRoomTitle.Text = "Select a room type";
            // 
            // picRoom
            // 
            picRoom.BackColor = Color.FromArgb(30, 42, 56);
            picRoom.Location = new Point(16, 16);
            picRoom.Name = "picRoom";
            picRoom.Size = new Size(548, 340);
            picRoom.SizeMode = PictureBoxSizeMode.StretchImage;
            picRoom.TabIndex = 13;
            picRoom.TabStop = false;
            // 
            // HotelForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = Properties.Resources.hotelBackground;
            ClientSize = new Size(1200, 700);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            Name = "HotelForm";
            Text = "Hotel";
            Load += HotelForm_Load;
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numRoom).EndInit();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picRoom).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private SkiResort.GlassPanel pnlLeft;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.ComboBox cmbFloor;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.NumericUpDown numRoom;
        private System.Windows.Forms.Label lblServices;
        private System.Windows.Forms.CheckedListBox clbServices;
        private SkiResort.StyledButton btnBack;
        private SkiResort.StyledButton btnNext;
        private SkiResort.GlassPanel pnlRight;
        private System.Windows.Forms.PictureBox picRoom;
        private System.Windows.Forms.Label lblRoomTitle;
        private System.Windows.Forms.Label lblRoomInfo;
        private System.Windows.Forms.Label lblRoomPrice;
    }
}
