using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    public partial class ReadingListPage : Page
    {
        public ReadingListPage()
        {
            InitializeComponent();

            StatusBox.Items.Add("Abandoned");
            StatusBox.Items.Add("Planned");
            StatusBox.Items.Add("Reading");
            StatusBox.Items.Add("Completed");

            StatusBox.SelectedIndex = 0;
        }

        private void StatusBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string status = StatusBox.SelectedItem.ToString();

            var list = Core.DB.ReadingList
                .Where(x => x.UserId == Core.CurrentUser.Id && x.Status == status)
                .ToList();

            GridBooks.ItemsSource = list;
        }

        private void Change_Click(object sender, RoutedEventArgs e)
        {
            ReadingList rl = (sender as Button).DataContext as ReadingList;

            rl.Status = "Completed";
            Core.DB.SaveChanges();

            MessageBox.Show("Статус изменен");
        }
    }
}