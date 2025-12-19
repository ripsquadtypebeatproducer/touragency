using System.Windows;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace TourAgency
{
    public partial class TourEditDialog : Window
    {
        public Tour Tour { get; private set; }

        public TourEditDialog(Tour tour)
        {
            InitializeComponent();
            Tour = tour ?? new Tour { IsActive = true, MaxPeople = 1, DurationDays = 1, Price = 0 };
            DataContext = Tour;
            LoadTypesAndCountries();
        }

        private void LoadTypesAndCountries()
        {
            var db = new Database();

            // Загрузка типов туров
            TypeComboBox.ItemsSource = db.GetAllTourTypes();
            TypeComboBox.SelectedValue = Tour.TypeId;

            // Загрузка стран
            var countries = db.GetAllCountries();
            CountryComboBox.ItemsSource = countries;
            CountryComboBox.SelectedValue = Tour.CountryId;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Tour.TourName))
            {
                MessageBox.Show("Введите название тура");
                return;
            }

            if (!int.TryParse(DurationTextBox.Text, out int duration) || duration < 1)
            {
                MessageBox.Show("Введите корректную длительность (минимум 1 день)");
                return;
            }

            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }

            if (!int.TryParse(MaxPeopleTextBox.Text, out int maxPeople) || maxPeople < 1)
            {
                MessageBox.Show("Введите корректное количество мест");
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