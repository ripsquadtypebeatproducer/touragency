using System.Windows;
using System.Windows.Controls;

namespace TourAgency
{
    public partial class ManagerPage : Page
    {
        private Database db = new Database();

        public ManagerPage()
        {
            InitializeComponent();
            LoadData();
            DataContext = App.CurrentUser;
        }

        private void LoadData()
        {
            BookingsGrid.ItemsSource = db.GetAllBookings();
        }

        private void ConfirmBooking_Click(object sender, RoutedEventArgs e)
        {
            var booking = (Booking)((Button)sender).DataContext;
            if (db.UpdateBookingStatus(booking.BookingId, "Подтверждено"))
            {
                MessageBox.Show("Бронирование подтверждено");
                LoadData();
            }
        }

        private void RejectBooking_Click(object sender, RoutedEventArgs e)
        {
            var booking = (Booking)((Button)sender).DataContext;
            if (db.UpdateBookingStatus(booking.BookingId, "Отклонено"))
            {
                MessageBox.Show("Бронирование отклонено");
                LoadData();
            }
        }

        private void CancelBooking_Click(object sender, RoutedEventArgs e)
        {
            var booking = (Booking)((Button)sender).DataContext;
            if (db.UpdateBookingStatus(booking.BookingId, "Отменено"))
            {
                MessageBox.Show("Бронирование отменено");
                LoadData();
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            NavigationService.Navigate(new LoginPage());
        }
    }
}