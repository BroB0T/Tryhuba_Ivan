namespace SkiResort
{
    public partial class MainMenuForm : ThemedForm
    {
        public MainMenuForm()
        {
            InitializeComponent();
            LoadBackground();
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {
            Order.Current = new Order();
        }

        private void btnFullSet_Click(object sender, EventArgs e)
        {
            Order.Current.Mode = OrderMode.FullSet;
            Navigator.GoTo(new UserDataForm());
        }

        private void btnPassOnly_Click(object sender, EventArgs e)
        {
            Order.Current.Mode = OrderMode.PassOnly;
            Navigator.GoTo(new PassForm());
        }
    }
}
