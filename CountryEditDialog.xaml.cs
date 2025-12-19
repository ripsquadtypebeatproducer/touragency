using System.Windows;

namespace TourAgency
{
    public partial class CountryEditDialog : Window
    {
        public Country Country { get; private set; }

        public CountryEditDialog(Country country)
        {
            InitializeComponent();
            Country = country ?? new Country();
            DataContext = Country;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Country.CountryName))
            {
                MessageBox.Show("Введите название страны");
                return;
            }
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}