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
            UpdateMenu();
        }

        public void UpdateMenu()
        {
            BtnCatalog.Visibility = Visibility.Collapsed;
            BtnLists.Visibility = Visibility.Collapsed;
            BtnAuthor.Visibility = Visibility.Collapsed;
            BtnAdmin.Visibility = Visibility.Collapsed;
            BtnFrozen.Visibility = Visibility.Collapsed;
            BtnProfile.Visibility = Visibility.Collapsed;

            if (Core.CurrentUser == null) return;

            if (Core.CurrentUser.IsFrozen)
            {
                BtnFrozen.Visibility = Visibility.Visible;
                BtnProfile.Visibility = Visibility.Visible;
                return;
            }

            BtnCatalog.Visibility = Visibility.Visible;
            BtnLists.Visibility = Visibility.Visible;
            BtnProfile.Visibility = Visibility.Visible;

            if (Core.CurrentUser.RoleId == 3)
            {
                BtnAdmin.Visibility = Visibility.Visible;
            }
            if (Core.CurrentUser.RoleId == 2)
            {
                BtnAuthor.Visibility = Visibility.Visible;
            }
        }

        private void BtnCatalog_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new CatalogPage());
        private void BtnLists_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ReadingListPage());
        private void BtnProfile_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ProfilePage());
        private void BtnAuthor_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new AuthorPage());
        private void BtnAdmin_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new AdminPage());
        private void BtnFrozen_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new FrozenPage());

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            UpdateMenu();
            MainFrame.Navigate(new LoginPage());
        }
    }
}