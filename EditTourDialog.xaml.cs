using System.Windows;

namespace TourAgency
{
    public partial class EditTourDialog : Window
    {
        public string TourName { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public int DurationDays { get; private set; }
        public int MaxPeople { get; private set; }
        public bool IsActive { get; private set; }

        public EditTourDialog(Tour tour)
        {
            InitializeComponent();

            TourName = tour.TourName;
            Description = tour.Description ?? "";
            Price = tour.Price;
            DurationDays = tour.DurationDays;
            MaxPeople = tour.MaxPeople;
            IsActive = tour.IsActive;

            TourNameTextBox.Text = TourName;
            DescriptionTextBox.Text = Description;
            PriceTextBox.Text = Price.ToString();
            DurationDaysTextBox.Text = DurationDays.ToString();
            MaxPeopleTextBox.Text = MaxPeople.ToString();
            IsActiveCheckBox.IsChecked = IsActive;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) ||
                !int.TryParse(DurationDaysTextBox.Text, out int days) ||
                !int.TryParse(MaxPeopleTextBox.Text, out int maxPeople))
            {
                MessageBox.Show("Проверьте правильность ввода числовых значений");
                return;
            }

            TourName = TourNameTextBox.Text;
            Description = DescriptionTextBox.Text;
            Price = price;
            DurationDays = days;
            MaxPeople = maxPeople;
            IsActive = IsActiveCheckBox.IsChecked ?? true;

            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}