namespace SkiResort
{
    public partial class PassForm : ThemedForm
    {
        private readonly Order _order = Order.Current;

        public PassForm()
        {
            InitializeComponent();
            LoadBackground();
        }

        private void PassForm_Load(object sender, EventArgs e)
        {
            numDays.Value = _order.Days;
            lblPerDay.Text = $"{Pricing.Money(Catalog.PassPricePerDay)} per day";
            lblNote.Visible = _order.Mode == OrderMode.FullSet;
            UpdatePrice();
        }

        private void UpdatePrice() => lblPrice.Text = Pricing.Money(Catalog.PassPricePerDay * numDays.Value);

        private void numDays_ValueChanged(object sender, EventArgs e) => UpdatePrice();

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_order.Mode == OrderMode.FullSet)
                Navigator.GoTo(new HotelForm());
            else
                Navigator.GoTo(new MainMenuForm());
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _order.Days = (int)numDays.Value;
            Navigator.GoTo(new ReceiptForm());
        }
    }
}
