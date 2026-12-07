namespace SkiResort
{
    public partial class HotelForm : ThemedForm
    {
        private readonly Order order = Order.Current;

        public HotelForm() : base("hotelBackground")
        {
            InitializeComponent();
            LoadBackground();
        }

        private void HotelForm_Load(object sender, EventArgs e)
        {
            cmbType.DataSource = Catalog.RoomTypes;
            cmbFloor.DataSource = Enumerable.Range(1, 5).ToList();

            foreach (ExtraService service in Catalog.Services)
            {
                clbServices.Items.Add(service.Name + "(+" + service.PriceLabel + ")");
            }

            for (int i = 0; i < Catalog.Services.Count; i++)
            {
                clbServices.SetItemChecked(i, order.Services.Contains(Catalog.Services[i]));
            }

            if (order.Room != null)
            {
                cmbType.SelectedItem = order.Room.Type;
                cmbFloor.SelectedItem = order.Room.Floor;
            }
            else
            {
                cmbType.SelectedIndex = 0;
                cmbFloor.SelectedIndex = 0;
            }

            ShowRoomPreview();
            FillRoomNumbers();

            if (order.Room != null)
            {
                numRoom.Value = order.Room.Number;
            }
        }

        private void ShowRoomPreview()
        {
            if (cmbType.SelectedItem is not RoomType type) return;

            picRoom.Image = Theme.LoadImage(type.Image);
            lblRoomTitle.Text = type.Title;
            lblRoomInfo.Text = type.Info;
            lblRoomPrice.Text = Pricing.Money(type.PricePerNight) + "/ night";
        }

        private void FillRoomNumbers()
        {
            if (cmbType.SelectedIndex < 0 || cmbFloor.SelectedIndex < 0) return;

            var type = (RoomType)cmbType.SelectedItem;
            int floor = (int)cmbFloor.SelectedItem;
            int first = RoomAllocator.ToRoomNumber(floor, type.FirstIndex);
            int last = RoomAllocator.ToRoomNumber(floor, type.LastIndex);

            numRoom.Minimum = Math.Min(first, numRoom.Minimum);
            numRoom.Maximum = Math.Max(last, numRoom.Maximum);
            numRoom.Minimum = first;
            numRoom.Maximum = last;
            numRoom.Value = first;
            numRoom.Enabled = true;
            btnNext.Enabled = true;
        }

        private void cmbType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ShowRoomPreview();
            FillRoomNumbers();
        }

        private void cmbFloor_SelectionChangeCommitted(object sender, EventArgs e) => FillRoomNumbers();

        private void btnBack_Click(object sender, EventArgs e) => Navigator.GoTo(new EquipmentForm());

        private void btnNext_Click(object sender, EventArgs e)
        {
            order.Room = new Room
            {
                Type = (RoomType)cmbType.SelectedItem,
                Floor = (int)cmbFloor.SelectedItem,
                Number = (int)numRoom.Value,
            };
            order.Services = clbServices.CheckedIndices.Cast<int>().Select(i => Catalog.Services[i]).ToList();
            Navigator.GoTo(new PassForm());
        }
    }
}
