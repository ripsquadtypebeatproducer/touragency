using System.Windows;
using System.Windows.Controls;

namespace TourAgency
{
    public partial class RegisterPage : Page
    {
        private Database db = new Database();

        public RegisterPage()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;
            string email = EmailTextBox.Text;
            string fullname = FullNameTextBox.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(fullname))
            {
                ErrorText.Text = "Заполните все поля";
                return;
            }

            if (db.Register(username, password, email, fullname))
            {
                MessageText.Text = "Регистрация успешна! Теперь войдите в систему.";
                ErrorText.Text = "";
            }
            else
            {
                ErrorText.Text = "Пользователь с таким логином уже существует";
                MessageText.Text = "";
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}