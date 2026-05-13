using System.Windows;
using ReadWriteApp.Pages;

namespace ReadWriteApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // При старте приложения открываем страницу авторизации
            MainFrame.Navigate(new LoginPage());
        }

        private void NavCatalog_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser != null)
                MainFrame.Navigate(new CatalogPage());
            else
                MessageBox.Show("Сначала войдите в систему.");
        }

        private void NavProfile_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser != null)
                MainFrame.Navigate(new ProfilePage());
            else
                MessageBox.Show("Сначала войдите в систему.");
        }

        private void NavLogout_Click(object sender, RoutedEventArgs e)
        {
            // Очищаем текущего пользователя и возвращаемся на экран логина
            Core.CurrentUser = null;
            MainFrame.Navigate(new LoginPage());
        }
    }
}