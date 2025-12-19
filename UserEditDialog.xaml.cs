using System.Windows;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace TourAgency
{
    public partial class UserEditDialog : Window
    {
        public User User { get; private set; }

        public UserEditDialog(User user)
        {
            InitializeComponent();
            User = user ?? new User { RoleId = 2 }; // По умолчанию обычный пользователь
            DataContext = User;
            LoadRoles();
        }

        private void LoadRoles()
        {
            var roles = new List<Role>();
            using (var connection = new Database().GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Roles WHERE RoleId > 1"; // Не показываем гостя
                using (var cmd = new SqlCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new Role
                        {
                            RoleId = (int)reader["RoleId"],
                            RoleName = reader["RoleName"].ToString()
                        });
                    }
                }
            }
            RoleComboBox.ItemsSource = roles;
            RoleComboBox.SelectedValue = User.RoleId;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(User.Username) || string.IsNullOrEmpty(User.FullName) ||
                string.IsNullOrEmpty(User.Email))
            {
                MessageBox.Show("Заполните обязательные поля: логин, ФИО и email");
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