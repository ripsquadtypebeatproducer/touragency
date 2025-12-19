using System.Windows;

namespace TourAgency
{
    public partial class BookTourDialog : Window
    {
        private Tour tour;
        public int PeopleCount { get; private set; }

        public BookTourDialog(Tour tour)
        {
            InitializeComponent();
            this.tour = tour;
            TourNameText.Text = tour.TourName;
            UpdatePrice();

            PeopleCountTextBox.TextChanged += (s, e) => UpdatePrice();
        }

        private void UpdatePrice()
        {
            if (int.TryParse(PeopleCountTextBox.Text, out int count) && count > 0)
            {
                TotalPriceText.Text = $"Общая стоимость: {tour.Price * count:N2} руб.";
            }
        }

        private void BookButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(PeopleCountTextBox.Text, out int count) && count > 0)
            {
                if (count <= tour.MaxPeople - tour.CurrentPeople)
                {
                    PeopleCount = count;
                    DialogResult = true;
                }
                else
                {
                    MessageBox.Show($"Доступно только {tour.MaxPeople - tour.CurrentPeople} мест");
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}