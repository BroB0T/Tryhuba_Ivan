namespace SkiResort
{
    public partial class UserDataForm : ThemedForm
    {
        private const int MinHeight = 100;
        private const int MaxHeight = 220;

        public UserDataForm()
        {
            InitializeComponent();
            LoadBackground();
        }

        private void UserDataForm_Load(object sender, EventArgs e)
        {
            cmbLevel.DataSource = Enum.GetValues(typeof(SkillLevel));
            cmbLevel.SelectedItem = SkillLevel.Beginner;

            SkierParams skier = Order.Current.Skier;
            if (skier.HeightCm > 0)
            {
                txtHeight.Text = skier.HeightCm.ToString();
                numWeight.Value = skier.WeightKg;
                trackShoe.Value = skier.ShoeSize;
                cmbLevel.SelectedItem = skier.Level;
            }

            lblShoeValue.Text = trackShoe.Value.ToString();
            UpdateNextState();
        }

        private bool TryGetHeight(out int height) =>
            int.TryParse(txtHeight.Text, out height) && height >= MinHeight && height <= MaxHeight;

        private void UpdateNextState()
        {
            bool valid = TryGetHeight(out _);
            btnNext.Enabled = valid;
            lblHint.Visible = !valid;
        }

        private void txtHeight_TextChanged(object sender, EventArgs e) => UpdateNextState();

        private void trackShoe_ValueChanged(object sender, EventArgs e) => lblShoeValue.Text = trackShoe.Value.ToString();

        private void btnBack_Click(object sender, EventArgs e) => Navigator.GoTo(new MainMenuForm());

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (!TryGetHeight(out int height)) return;

            Order.Current.Skier = new SkierParams
            {
                HeightCm = height,
                WeightKg = (int)numWeight.Value,
                ShoeSize = trackShoe.Value,
                Level = (SkillLevel)cmbLevel.SelectedItem,
            };
            Order.Current.SelectedEquipment.Clear();
            Navigator.GoTo(new EquipmentForm());
        }
    }
}
