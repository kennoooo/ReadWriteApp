using System.Linq;
using System.Windows;
using System.Windows.Controls;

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
            string login = LoginBox.Text;
            string password = PasswordBox.Password;

            // Запрашиваем пользователя из БД
            var user = Core.DB.User.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                if (user.IsFrozen == true)
                {
                    MessageBox.Show("Ваш аккаунт заморожен.");
                    return;
                }

                // Успешный вход - сохраняем пользователя глобально
                Core.CurrentUser = user;

                // Переходим в каталог
                this.NavigationService.Navigate(new CatalogPage());
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль.");
            }
        }
    }
}