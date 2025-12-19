using System.Windows;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace TourAgency
{
    public partial class HotelEditDialog : Window
    {
        public Hotel Hotel { get; private set; }

        public HotelEditDialog(Hotel hotel)
        {
            InitializeComponent();
            Hotel = hotel ?? new Hotel { StarRating = 3 };
            DataContext = Hotel;
            LoadCities();
        }

        private void LoadCities()
        {
            var cities = new List<City>();
            using (var connection = new Database().GetConnection())
            {
                connection.Open();
                string query = "SELECT c.*, co.CountryName FROM Cities c JOIN Countries co ON c.CountryId = co.CountryId ORDER BY co.CountryName, c.CityName";
                using (var cmd = new SqlCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cities.Add(new City
                        {
                            CityId = (int)reader["CityId"],
                            CityName = reader["CityName"].ToString(),
                            CountryId = (int)reader["CountryId"],
                        });
                    }
                }
            }
            CityComboBox.ItemsSource = cities;
            CityComboBox.SelectedValue = Hotel.CityId;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Hotel.HotelName))
            {
                MessageBox.Show("Введите название отеля");
                return;
            }

            if (Hotel.CityId <= 0)
            {
                MessageBox.Show("Выберите город");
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