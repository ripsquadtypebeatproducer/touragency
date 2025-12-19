using System.Windows;

namespace TourAgency
{
    public partial class InputDialog : Window
    {
        public string Result { get; private set; }

        public InputDialog(string title, string message, string defaultValue = "")
        {
            InitializeComponent();
            Title = title;
            MessageText.Text = message;
            InputTextBox.Text = defaultValue;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            Result = InputTextBox.Text;
            DialogResult = !string.IsNullOrEmpty(Result);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}