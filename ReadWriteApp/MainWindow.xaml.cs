using System.Windows;
using ReadWriteApp.Pages;

namespace ReadWriteApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
        }

        public void UpdateMenu()
        {
            if (Core.CurrentUser == null)
                return;

            BtnAdmin.Visibility = Core.CurrentUser.RoleId == 3
                ? Visibility.Visible
                : Visibility.Collapsed;

            BtnAuthor.Visibility = Core.CurrentUser.RoleId == 2
                ? Visibility.Visible
                : Visibility.Collapsed;

            BtnFrozen.Visibility = Core.CurrentUser.IsFrozen == true
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void BtnCatalog_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CatalogPage());
        }

        private void BtnLists_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ReadingListPage());
        }

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProfilePage());
        }

        private void BtnAuthor_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AuthorPage());
        }

        private void BtnAdmin_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AdminPage());
        }

        private void BtnFrozen_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new FrozenPage());
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            MainFrame.Navigate(new LoginPage());
        }
    }
}