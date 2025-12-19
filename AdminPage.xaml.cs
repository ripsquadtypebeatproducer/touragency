using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualBasic;

namespace TourAgency
{
    public partial class AdminPage : Page
    {
        private Database db = new Database();

        public AdminPage()
        {
            InitializeComponent();

            RefreshUsersButton.Click += RefreshUsers_Click;
            AddUserButton.Click += AddUser_Click;
            EditUserButton.Click += EditUser_Click;
            DeleteUserButton.Click += DeleteUser_Click;

            RefreshToursButton.Click += RefreshTours_Click;
            AddTourButton.Click += AddTour_Click;
            EditTourButton.Click += EditTour_Click;
            DeleteTourButton.Click += DeleteTour_Click;

            RefreshCountriesButton.Click += RefreshCountries_Click;
            AddCountryButton.Click += AddCountry_Click;
            EditCountryButton.Click += EditCountry_Click;
            DeleteCountryButton.Click += DeleteCountry_Click;

            RefreshHotelsButton.Click += RefreshHotels_Click;
            AddHotelButton.Click += AddHotel_Click;
            EditHotelButton.Click += EditHotel_Click;
            DeleteHotelButton.Click += DeleteHotel_Click;

            RefreshTourTypesButton.Click += RefreshTourTypes_Click;
            AddTourTypeButton.Click += AddTourType_Click;
            EditTourTypeButton.Click += EditTourType_Click;
            DeleteTourTypeButton.Click += DeleteTourType_Click;

            RefreshBookingsButton.Click += RefreshBookings_Click;
            EditBookingButton.Click += EditBooking_Click;

            LogoutButton.Click += LogoutButton_Click;

            this.Loaded += AdminPage_Loaded;
        }

        private void AdminPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser != null)
            {
                AdminNameText.Text = $"ФИО: {App.CurrentUser.FullName}";
                AdminEmailText.Text = $"Email: {App.CurrentUser.Email}";
                AdminRoleText.Text = $"Роль: {App.CurrentUser.RoleName}";
            }

            LoadUsers();
            LoadTours();
            LoadCountries();
            LoadHotels();
            LoadTourTypes();
            LoadBookings();
        }

        private void LoadUsers()
        {
            UsersGrid.ItemsSource = db.GetAllUsers();
        }

        private void LoadTours()
        {
            ToursGrid.ItemsSource = db.GetAllTours();
        }

        private void LoadCountries()
        {
            CountriesGrid.ItemsSource = db.GetAllCountries();
        }

        private void LoadHotels()
        {
            HotelsGrid.ItemsSource = db.GetAllHotels();
        }

        private void LoadTourTypes()
        {
            TourTypesGrid.ItemsSource = db.GetAllTourTypes();
        }

        private void LoadBookings()
        {
            BookingsGrid.ItemsSource = db.GetAllBookings();
        }

        private void RefreshUsers_Click(object sender, RoutedEventArgs e) => LoadUsers();
        private void RefreshTours_Click(object sender, RoutedEventArgs e) => LoadTours();
        private void RefreshCountries_Click(object sender, RoutedEventArgs e) => LoadCountries();
        private void RefreshHotels_Click(object sender, RoutedEventArgs e) => LoadHotels();
        private void RefreshTourTypes_Click(object sender, RoutedEventArgs e) => LoadTourTypes();
        private void RefreshBookings_Click(object sender, RoutedEventArgs e) => LoadBookings();

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            var fields = new Dictionary<string, FieldInfo>
            {
                ["Логин"] = new FieldInfo { Type = FieldType.TextBox, Value = "" },
                ["Пароль"] = new FieldInfo { Type = FieldType.TextBox, Value = "" },
                ["ФИО"] = new FieldInfo { Type = FieldType.TextBox, Value = "" },
                ["Email"] = new FieldInfo { Type = FieldType.TextBox, Value = "" },
                ["Телефон"] = new FieldInfo { Type = FieldType.TextBox, Value = "" },
                ["Роль"] = new FieldInfo
                {
                    Type = FieldType.ComboBox,
                    Value = new RoleItem { Id = 2, Name = "Пользователь" },
                    Items = new List<RoleItem>
                    {
                        new RoleItem { Id = 2, Name = "Пользователь" },
                        new RoleItem { Id = 3, Name = "Менеджер" },
                        new RoleItem { Id = 4, Name = "Администратор" }
                    }
                }
            };

            var dialog = new EditDialog("Добавление пользователя", fields);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var roleItem = dialog.Values["Роль"] as RoleItem;
                    if (roleItem == null)
                    {
                        MessageBox.Show("Выберите роль");
                        return;
                    }

                    string passwordHash = Database.HashPassword(dialog.Values["Пароль"].ToString());
                    string query = @"
                        INSERT INTO Users (Username, PasswordHash, FullName, Email, Phone, RoleId)
                        VALUES (@Username, @PasswordHash, @FullName, @Email, @Phone, @RoleId)";

                    using (var connection = new SqlConnection(db.GetConnection().ConnectionString))
                    {
                        connection.Open();
                        using (var cmd = new SqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@Username", dialog.Values["Логин"]);
                            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                            cmd.Parameters.AddWithValue("@FullName", dialog.Values["ФИО"]);
                            cmd.Parameters.AddWithValue("@Email", dialog.Values["Email"]);
                            cmd.Parameters.AddWithValue("@Phone", dialog.Values["Телефон"] ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@RoleId", roleItem.Id);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Пользователь добавлен");
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            var selected = UsersGrid.SelectedItem as User;
            if (selected == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }
            if (selected.UserId == App.CurrentUser?.UserId)
            {
                MessageBox.Show("Нельзя редактировать свой профиль");
                return;
            }

            var fields = new Dictionary<string, FieldInfo>
            {
                ["Логин"] = new FieldInfo { Type = FieldType.TextBox, Value = selected.Username },
                ["ФИО"] = new FieldInfo { Type = FieldType.TextBox, Value = selected.FullName },
                ["Email"] = new FieldInfo { Type = FieldType.TextBox, Value = selected.Email },
                ["Телефон"] = new FieldInfo { Type = FieldType.TextBox, Value = selected.Phone ?? "" },
                ["Роль"] = new FieldInfo
                {
                    Type = FieldType.ComboBox,
                    Value = new RoleItem { Id = selected.RoleId, Name = selected.RoleName },
                    Items = new List<RoleItem>
                    {
                        new RoleItem { Id = 2, Name = "Пользователь" },
                        new RoleItem { Id = 3, Name = "Менеджер" },
                        new RoleItem { Id = 4, Name = "Администратор" }
                    }
                }
            };

            var dialog = new EditDialog("Редактирование пользователя", fields);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var roleItem = dialog.Values["Роль"] as RoleItem;
                    if (roleItem == null)
                    {
                        MessageBox.Show("Выберите роль");
                        return;
                    }

                    selected.Username = dialog.Values["Логин"].ToString();
                    selected.FullName = dialog.Values["ФИО"].ToString();
                    selected.Email = dialog.Values["Email"].ToString();
                    selected.Phone = dialog.Values["Телефон"]?.ToString();
                    selected.RoleId = roleItem.Id;

                    db.UpdateUser(selected);
                    MessageBox.Show("Пользователь обновлён");
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            var selected = UsersGrid.SelectedItem as User;
            if (selected == null || selected.UserId == App.CurrentUser?.UserId)
            {
                MessageBox.Show("Выберите другого пользователя");
                return;
            }

            if (MessageBox.Show($"Удалить {selected.Username}?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                db.DeleteUser(selected.UserId);
                MessageBox.Show("Пользователь удалён");
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AddTour_Click(object sender, RoutedEventArgs e)
        {
            var countries = db.GetAllCountries();
            var types = db.GetAllTourTypes();

            var fields = new Dictionary<string, FieldInfo>
            {
                ["Название тура"] = new FieldInfo { Type = FieldType.TextBox, Value = "" },
                ["Описание"] = new FieldInfo { Type = FieldType.TextBox, Value = "" },
                ["Страна"] = new FieldInfo { Type = FieldType.ComboBox, Value = countries.Count > 0 ? countries[0] : null, Items = countries },
                ["Тип тура"] = new FieldInfo { Type = FieldType.ComboBox, Value = types.Count > 0 ? types[0] : null, Items = types },
                ["Цена"] = new FieldInfo { Type = FieldType.NumberBox, Value = "0" },
                ["Дней"] = new FieldInfo { Type = FieldType.NumberBox, Value = "1" },
                ["Макс. человек"] = new FieldInfo { Type = FieldType.NumberBox, Value = "1" },
                ["Активен"] = new FieldInfo { Type = FieldType.CheckBox, Value = true }
            };

            var dialog = new EditDialog("Добавление тура", fields);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var country = dialog.Values["Страна"] as Country;
                    var tourType = dialog.Values["Тип тура"] as TourType;

                    if (country == null || tourType == null)
                    {
                        MessageBox.Show("Выберите страну и тип тура");
                        return;
                    }

                    var tour = new Tour
                    {
                        TourName = dialog.Values["Название тура"].ToString(),
                        Description = dialog.Values["Описание"].ToString(),
                        CountryId = country.CountryId,
                        TypeId = tourType.TypeId,
                        Price = decimal.Parse(dialog.Values["Цена"].ToString()),
                        DurationDays = int.Parse(dialog.Values["Дней"].ToString()),
                        MaxPeople = int.Parse(dialog.Values["Макс. человек"].ToString()),
                        IsActive = (bool)dialog.Values["Активен"]
                    };

                    db.AddTour(tour);
                    MessageBox.Show("Тур добавлен");
                    LoadTours();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void EditTour_Click(object sender, RoutedEventArgs e)
        {
            var selected = ToursGrid.SelectedItem as Tour;
            if (selected == null)
            {
                MessageBox.Show("Выберите тур");
                return;
            }

            var countries = db.GetAllCountries();
            var types = db.GetAllTourTypes();

            var selectedCountry = countries.Find(c => c.CountryId == selected.CountryId);
            var selectedType = types.Find(t => t.TypeId == selected.TypeId);

            var fields = new Dictionary<string, FieldInfo>
            {
                ["Название тура"] = new FieldInfo { Type = FieldType.TextBox, Value = selected.TourName },
                ["Описание"] = new FieldInfo { Type = FieldType.TextBox, Value = selected.Description ?? "" },
                ["Страна"] = new FieldInfo { Type = FieldType.ComboBox, Value = selectedCountry, Items = countries },
                ["Тип тура"] = new FieldInfo { Type = FieldType.ComboBox, Value = selectedType, Items = types },
                ["Цена"] = new FieldInfo { Type = FieldType.NumberBox, Value = selected.Price.ToString() },
                ["Дней"] = new FieldInfo { Type = FieldType.NumberBox, Value = selected.DurationDays.ToString() },
                ["Макс. человек"] = new FieldInfo { Type = FieldType.NumberBox, Value = selected.MaxPeople.ToString() },
                ["Активен"] = new FieldInfo { Type = FieldType.CheckBox, Value = selected.IsActive }
            };

            var dialog = new EditDialog("Редактирование тура", fields);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var country = dialog.Values["Страна"] as Country;
                    var tourType = dialog.Values["Тип тура"] as TourType;

                    if (country == null || tourType == null)
                    {
                        MessageBox.Show("Выберите страну и тип тура");
                        return;
                    }

                    selected.TourName = dialog.Values["Название тура"].ToString();
                    selected.Description = dialog.Values["Описание"].ToString();
                    selected.CountryId = country.CountryId;
                    selected.TypeId = tourType.TypeId;
                    selected.Price = decimal.Parse(dialog.Values["Цена"].ToString());
                    selected.DurationDays = int.Parse(dialog.Values["Дней"].ToString());
                    selected.MaxPeople = int.Parse(dialog.Values["Макс. человек"].ToString());
                    selected.IsActive = (bool)dialog.Values["Активен"];

                    db.UpdateTour(selected);
                    MessageBox.Show("Тур обновлён");
                    LoadTours();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void DeleteTour_Click(object sender, RoutedEventArgs e)
        {
            var selected = ToursGrid.SelectedItem as Tour;
            if (selected == null)
            {
                MessageBox.Show("Выберите тур");
                return;
            }

            if (MessageBox.Show($"Удалить тур '{selected.TourName}'?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                db.DeleteTour(selected.TourId);
                MessageBox.Show("Тур удалён");
                LoadTours();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AddCountry_Click(object sender, RoutedEventArgs e)
        {
            var fields = new Dictionary<string, FieldInfo>
            {
                ["Название страны"] = new FieldInfo { Type = FieldType.TextBox, Value = "" },
                ["Требуется виза"] = new FieldInfo { Type = FieldType.CheckBox, Value = false }
            };

            var dialog = new EditDialog("Добавление страны", fields);
            if (dialog.ShowDialog() == true)
            {
                var country = new Country
                {
                    CountryName = dialog.Values["Название страны"].ToString(),
                    VisaRequired = (bool)dialog.Values["Требуется виза"]
                };

                db.AddCountry(country);
                MessageBox.Show("Страна добавлена");
                LoadCountries();
            }
        }

        private void EditCountry_Click(object sender, RoutedEventArgs e)
        {
            var selected = CountriesGrid.SelectedItem as Country;
            if (selected == null)
            {
                MessageBox.Show("Выберите страну");
                return;
            }

            var fields = new Dictionary<string, FieldInfo>
            {
                ["Название страны"] = new FieldInfo { Type = FieldType.TextBox, Value = selected.CountryName },
                ["Требуется виза"] = new FieldInfo { Type = FieldType.CheckBox, Value = selected.VisaRequired }
            };

            var dialog = new EditDialog("Редактирование страны", fields);
            if (dialog.ShowDialog() == true)
            {
                selected.CountryName = dialog.Values["Название страны"].ToString();
                selected.VisaRequired = (bool)dialog.Values["Требуется виза"];

                db.UpdateCountry(selected);
                MessageBox.Show("Страна обновлена");
                LoadCountries();
            }
        }

        private void DeleteCountry_Click(object sender, RoutedEventArgs e)
        {
            var selected = CountriesGrid.SelectedItem as Country;
            if (selected == null)
            {
                MessageBox.Show("Выберите страну");
                return;
            }

            if (MessageBox.Show($"Удалить страну '{selected.CountryName}'?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                db.DeleteCountry(selected.CountryId);
                MessageBox.Show("Страна удалена");
                LoadCountries();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AddHotel_Click(object sender, RoutedEventArgs e)
        {
            var fields = new Dictionary<string, FieldInfo>
            {
                ["Название отеля"] = new FieldInfo { Type = FieldType.TextBox, Value = "" },
                ["Звезды (1-5)"] = new FieldInfo { Type = FieldType.NumberBox, Value = "3" },
                ["Адрес"] = new FieldInfo { Type = FieldType.TextBox, Value = "" },
                ["Телефон"] = new FieldInfo { Type = FieldType.TextBox, Value = "" },
                ["Email"] = new FieldInfo { Type = FieldType.TextBox, Value = "" }
            };

            var dialog = new EditDialog("Добавление отеля", fields);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var hotel = new Hotel
                    {
                        HotelName = dialog.Values["Название отеля"].ToString(),
                        StarRating = int.Parse(dialog.Values["Звезды (1-5)"].ToString()),
                        Address = dialog.Values["Адрес"].ToString(),
                        Phone = dialog.Values["Телефон"].ToString(),
                        Email = dialog.Values["Email"].ToString(),
                        CityId = 1
                    };

                    db.AddHotel(hotel);
                    MessageBox.Show("Отель добавлен");
                    LoadHotels();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void EditHotel_Click(object sender, RoutedEventArgs e)
        {
            var selected = HotelsGrid.SelectedItem as Hotel;
            if (selected == null)
            {
                MessageBox.Show("Выберите отель");
                return;
            }

            var fields = new Dictionary<string, FieldInfo>
            {
                ["Название отеля"] = new FieldInfo { Type = FieldType.TextBox, Value = selected.HotelName },
                ["Звезды (1-5)"] = new FieldInfo { Type = FieldType.NumberBox, Value = selected.StarRating.ToString() },
                ["Адрес"] = new FieldInfo { Type = FieldType.TextBox, Value = selected.Address ?? "" },
                ["Телефон"] = new FieldInfo { Type = FieldType.TextBox, Value = selected.Phone ?? "" },
                ["Email"] = new FieldInfo { Type = FieldType.TextBox, Value = selected.Email ?? "" }
            };

            var dialog = new EditDialog("Редактирование отеля", fields);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    selected.HotelName = dialog.Values["Название отеля"].ToString();
                    selected.StarRating = int.Parse(dialog.Values["Звезды (1-5)"].ToString());
                    selected.Address = dialog.Values["Адрес"].ToString();
                    selected.Phone = dialog.Values["Телефон"].ToString();
                    selected.Email = dialog.Values["Email"].ToString();

                    db.UpdateHotel(selected);
                    MessageBox.Show("Отель обновлён");
                    LoadHotels();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void DeleteHotel_Click(object sender, RoutedEventArgs e)
        {
            var selected = HotelsGrid.SelectedItem as Hotel;
            if (selected == null)
            {
                MessageBox.Show("Выберите отель");
                return;
            }

            if (MessageBox.Show($"Удалить отель '{selected.HotelName}'?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                db.DeleteHotel(selected.HotelId);
                MessageBox.Show("Отель удалён");
                LoadHotels();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AddTourType_Click(object sender, RoutedEventArgs e)
        {
            var fields = new Dictionary<string, FieldInfo>
            {
                ["Название типа"] = new FieldInfo { Type = FieldType.TextBox, Value = "" }
            };

            var dialog = new EditDialog("Добавление типа тура", fields);
            if (dialog.ShowDialog() == true)
            {
                db.AddTourType(dialog.Values["Название типа"].ToString());
                MessageBox.Show("Тип тура добавлен");
                LoadTourTypes();
            }
        }

        private void EditTourType_Click(object sender, RoutedEventArgs e)
        {
            var selected = TourTypesGrid.SelectedItem as TourType;
            if (selected == null)
            {
                MessageBox.Show("Выберите тип тура");
                return;
            }

            var fields = new Dictionary<string, FieldInfo>
            {
                ["Название типа"] = new FieldInfo { Type = FieldType.TextBox, Value = selected.TypeName }
            };

            var dialog = new EditDialog("Редактирование типа тура", fields);
            if (dialog.ShowDialog() == true)
            {
                db.UpdateTourType(selected.TypeId, dialog.Values["Название типа"].ToString());
                MessageBox.Show("Тип тура обновлён");
                LoadTourTypes();
            }
        }

        private void DeleteTourType_Click(object sender, RoutedEventArgs e)
        {
            var selected = TourTypesGrid.SelectedItem as TourType;
            if (selected == null)
            {
                MessageBox.Show("Выберите тип тура");
                return;
            }

            if (MessageBox.Show($"Удалить тип '{selected.TypeName}'?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                db.DeleteTourType(selected.TypeId);
                MessageBox.Show("Тип тура удалён");
                LoadTourTypes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void EditBooking_Click(object sender, RoutedEventArgs e)
        {
            var selected = BookingsGrid.SelectedItem as Booking;
            if (selected == null)
            {
                MessageBox.Show("Выберите бронирование");
                return;
            }

            string newStatus = Interaction.InputBox("Новый статус:", "Изменение статуса", selected.Status);
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            db.UpdateBookingStatus(selected.BookingId, newStatus);
            MessageBox.Show("Статус обновлён");
            LoadBookings();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            NavigationService.Navigate(new LoginPage());
        }

        public class RoleItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public override string ToString() => Name;
        }
    }
}