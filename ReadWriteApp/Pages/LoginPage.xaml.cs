using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Data.Entity;

namespace ReadWriteApp.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var user = Core.DB.User
                .Include(u => u.Role)
                .FirstOrDefault(x => x.Login == TbLogin.Text && x.Password == TbPassword.Password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            Core.CurrentUser = user;
            MainWindow mw = (MainWindow)Application.Current.MainWindow;
            mw.UpdateMenu();

            if (user.IsFrozen)
            {
                NavigationService.Navigate(new FrozenPage());
            }
            else
            {
                NavigationService.Navigate(new CatalogPage());
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}