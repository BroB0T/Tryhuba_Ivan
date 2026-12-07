using System.Text;

namespace SkiResort
{
    public partial class PaymentForm : ThemedForm
    {
        private readonly Order _order = Order.Current;
        private decimal _total;

        public PaymentForm()
        {
            InitializeComponent();
            LoadBackground();
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            pnlSuccess.Visible = false;

            List<ReceiptLine> lines = Pricing.BuildReceipt(_order);
            _total = Pricing.Total(lines);

            var sb = new StringBuilder();
            foreach (ReceiptLine line in lines)
                sb.AppendLine(Pricing.FormatLine(line.Description, Pricing.Money(line.Amount), 44));

            lblSumLines.Text = sb.ToString();
            lblSumTotal.Text = Pricing.Money(_total);
            lblAmount.Text = Pricing.Money(_total);
            btnPay.Text = $"Pay {Pricing.Money(_total)}";
            UpdateState();
        }

        private void UpdateState()
        {
            btnPay.Enabled = IsFormValid();
        }

        private bool IsFormValid() =>
            mskNumber.MaskCompleted &&
            txtHolder.Text.Trim().Length >= 3 &&
            IsExpiryValid() &&
            mskCvv.MaskCompleted;

        private bool IsExpiryValid()
        {
            if (!mskExpiry.MaskCompleted) return false;

            int month = int.Parse(mskExpiry.Text.Substring(0, 2));
            int year = 2000 + int.Parse(mskExpiry.Text.Substring(3, 2));
            DateTime now = DateTime.Now;
            return month >= 1 && month <= 12 && (year > now.Year || (year == now.Year && month >= now.Month));
        }

        private void mskNumber_TextChanged(object sender, EventArgs e) => UpdateState();

        private void txtHolder_TextChanged(object sender, EventArgs e) => UpdateState();

        private void mskExpiry_TextChanged(object sender, EventArgs e) => UpdateState();

        private void mskCvv_TextChanged(object sender, EventArgs e) => UpdateState();

        /// <summary>Puts the caret on the first empty position of a masked field.</summary>
        private void Mask_Enter(object sender, EventArgs e)
        {
            var box = (MaskedTextBox)sender;
            box.BeginInvoke(new Action(() =>
            {
                int position = box.MaskedTextProvider.FindUnassignedEditPositionFrom(0, true);
                box.SelectionStart = position < 0 ? box.Text.Length : position;
            }));
        }

        private void btnBack_Click(object sender, EventArgs e) => Navigator.GoTo(new ReceiptForm());

        private void btnPay_Click(object sender, EventArgs e)
        {
            foreach (Control control in new Control[] { mskNumber, txtHolder, mskExpiry, mskCvv, btnPay, btnBack })
                control.Enabled = false;

            lblStatus.Visible = true;
            timerPay.Start();
        }

        private void timerPay_Tick(object sender, EventArgs e)
        {
            timerPay.Stop();

            if (!PaymentService.TryPay(_total))
            {
                MessageBox.Show("Payment failed. Please try again.");
                foreach (Control control in new Control[] { mskNumber, txtHolder, mskExpiry, mskCvv, btnBack })
                    control.Enabled = true;
                lblStatus.Visible = false;
                UpdateState();
                return;
            }

            var sb = new StringBuilder();
            if (_order.Mode == OrderMode.FullSet)
            {
                foreach (Equipment item in _order.SelectedEquipment.Values)
                    sb.AppendLine($"{item.Kind}: {item.Name}");
            }
            sb.AppendLine($"Ski pass: {_order.Days} day(s)");
            if (_order.Mode == OrderMode.FullSet)
                sb.AppendLine($"Hotel key: room {_order.Room.Number}");

            lblIssued.Text = sb.ToString();
            pnlSummary.Visible = false;
            pnlPay.Visible = false;
            pnlSuccess.Visible = true;
        }

        private void btnFinish_Click(object sender, EventArgs e) => Navigator.GoTo(new MainMenuForm());
    }
}
