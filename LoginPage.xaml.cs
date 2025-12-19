using System.Windows;
using System.Windows.Controls;

namespace TourAgency
{
    public partial class LoginPage : Page
    {
        private Database db = new Database();

        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ErrorText.Text = "Заполните все поля";
                return;
            }

            var user = db.Login(username, password);
            if (user != null)
            {
                App.CurrentUser = user;

                if (user.RoleId == 4) // Администратор
                {
                    NavigationService.Navigate(new AdminPage());
                }
                else if (user.RoleId == 3) // Менеджер
                {
                    NavigationService.Navigate(new ManagerPage());
                }
                else // Пользователь
                {
                    NavigationService.Navigate(new UserPage());
                }
            }
            else
            {
                ErrorText.Text = "Неверный логин или пароль";
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}