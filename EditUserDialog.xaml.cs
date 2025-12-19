using System.Windows;

namespace TourAgency
{
    public partial class EditUserDialog : Window
    {
        public string Username { get; private set; }
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }
        public int RoleId { get; private set; }

        public EditUserDialog(User user)
        {
            InitializeComponent();

            Username = user.Username;
            FullName = user.FullName;
            Email = user.Email;
            Phone = user.Phone ?? "";
            RoleId = user.RoleId;

            UsernameTextBox.Text = Username;
            FullNameTextBox.Text = FullName;
            EmailTextBox.Text = Email;
            PhoneTextBox.Text = Phone;
            RoleComboBox.SelectedValue = RoleId;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Username = UsernameTextBox.Text;
            FullName = FullNameTextBox.Text;
            Email = EmailTextBox.Text;
            Phone = PhoneTextBox.Text;
            RoleId = (int)RoleComboBox.SelectedValue;

            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}