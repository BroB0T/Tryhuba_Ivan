using System.Text;

namespace SkiResort
{
    public partial class ReceiptForm : ThemedForm
    {
        private const int LineWidth = 48;
        private readonly Order _order = Order.Current;

        public ReceiptForm()
        {
            InitializeComponent();
            LoadBackground();
        }

        private void ReceiptForm_Load(object sender, EventArgs e)
        {
            if (_order.ReceiptNumber == 0)
                _order.ReceiptNumber = Random.Shared.Next(100000, 999999);

            List<ReceiptLine> lines = Pricing.BuildReceipt(_order);
            decimal total = Pricing.Total(lines);

            string dashes = new string('-', LineWidth);
            var sb = new StringBuilder();
            sb.AppendLine(Center("SKI RESORT"));
            sb.AppendLine(Center("WEEKEND TERMINAL"));
            sb.AppendLine();
            sb.AppendLine($"Date:       {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Receipt No: {_order.ReceiptNumber}");
            sb.AppendLine(dashes);

            if (_order.Mode == OrderMode.FullSet)
            {
                SkierParams s = _order.Skier;
                sb.AppendLine($"Skier: {s.HeightCm} cm, {s.WeightKg} kg, EU {s.ShoeSize}");
                sb.AppendLine($"Level: {s.Level}");
                sb.AppendLine(dashes);
            }

            foreach (ReceiptLine line in lines)
                sb.AppendLine(Pricing.FormatLine(line.Description, Pricing.Money(line.Amount), LineWidth));

            sb.AppendLine(new string('=', LineWidth));
            sb.AppendLine(Pricing.FormatLine("TOTAL", Pricing.Money(total), LineWidth));
            sb.AppendLine(new string('=', LineWidth));
            sb.AppendLine();
            sb.AppendLine(Center("THANK YOU!"));
            sb.AppendLine(Center("HAVE A GREAT RIDE"));

            lblReceipt.Text = sb.ToString();
        }

        private static string Center(string text) => text.PadLeft((LineWidth + text.Length) / 2);

        private void btnPay_Click(object sender, EventArgs e) => Navigator.GoTo(new PaymentForm());

        private void btnCancel_Click(object sender, EventArgs e) => Navigator.GoTo(new MainMenuForm());

        private void btnBack_Click(object sender, EventArgs e) => Navigator.GoTo(new PassForm());
    }
}
