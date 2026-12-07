namespace SkiResort
{
    public partial class EquipmentForm : ThemedForm
    {
        private readonly Order _order = Order.Current;
        private readonly Dictionary<EquipmentKind, EquipmentCard> _selectedCards = new();

        public EquipmentForm() : base("equipmentBackground")
        {
            InitializeComponent();
            LoadBackground();
        }

        private void EquipmentForm_Load(object sender, EventArgs e)
        {
            var panels = new Dictionary<EquipmentKind, FlowLayoutPanel>
            {
                { EquipmentKind.Boots, flowBoots },
                { EquipmentKind.Skis, flowSkis },
                { EquipmentKind.Poles, flowPoles },
            };

            foreach (var (kind, panel) in panels)
            {
                foreach (Equipment item in Catalog.GetEquipment(kind, _order.Skier))
                {
                    var card = new EquipmentCard { Item = item, Margin = new Padding(4, 4, 4, 8) };
                    card.Click += (_, _) => Select(card);
                    panel.Controls.Add(card);

                    // restore the previous choice when returning from the next form
                    if (_order.SelectedEquipment.TryGetValue(kind, out Equipment chosen) && chosen.Name == item.Name)
                        Select(card);
                }
            }

            UpdateNextState();
        }

        /// <summary>Selecting a card replaces the previous choice of the same kind.</summary>
        private void Select(EquipmentCard card)
        {
            EquipmentKind kind = card.Item.Kind;
            if (_selectedCards.TryGetValue(kind, out EquipmentCard previous))
                previous.Selected = false;

            card.Selected = true;
            _selectedCards[kind] = card;
            _order.SelectedEquipment[kind] = card.Item;
            UpdateNextState();
        }

        private void UpdateNextState()
        {
            lblSelected.Text = $"Selected: {_order.SelectedEquipment.Count} of 3";
            btnNext.Enabled = _order.SelectedEquipment.Count == 3;
        }

        private void btnBack_Click(object sender, EventArgs e) => Navigator.GoTo(new UserDataForm());

        private void btnNext_Click(object sender, EventArgs e) => Navigator.GoTo(new HotelForm());
    }
}
