using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ReadWriteApp.Pages
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            User user = new User()
            {
                Login = TbLogin.Text,
                Password = TbPassword.Password,
                Email = TbEmail.Text,
                DisplayName = TbName.Text,
                RoleId = 1,
                IsFrozen = false
            };
            Core.DB.User.Add(user);
            Core.DB.SaveChanges();
            MessageBox.Show("Регистрация успешна");
            NavigationService.Navigate(new LoginPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}