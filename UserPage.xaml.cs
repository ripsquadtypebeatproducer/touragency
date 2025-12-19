using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace TourAgency
{
    public partial class UserPage : Page
    {
        private Database db = new Database();

        public UserPage()
        {
            InitializeComponent();
            LoadData();
            DataContext = App.CurrentUser;
        }

        private void LoadData()
        {
            ToursGrid.ItemsSource = db.GetAllTours();
            BookingsGrid.ItemsSource = db.GetUserBookings(App.CurrentUser.UserId);
        }

        private void BookTour_Click(object sender, RoutedEventArgs e)
        {
            var tour = (Tour)((Button)sender).DataContext;

            var dialog = new BookTourDialog(tour);
            if (dialog.ShowDialog() == true)
            {
                if (db.BookTour(App.CurrentUser.UserId, tour.TourId, dialog.PeopleCount))
                {
                    MessageBox.Show("Тур успешно забронирован!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Ошибка при бронировании");
                }
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            NavigationService.Navigate(new LoginPage());
        }
    }
}