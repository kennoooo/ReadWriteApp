using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();

            ComplaintsGrid.ItemsSource = Core.DB.Complaint.ToList();
            RequestsGrid.ItemsSource = Core.DB.AuthorRequest.ToList();
            UsersGrid.ItemsSource = Core.DB.User.ToList();
            UnfreezeGrid.ItemsSource = Core.DB.UnfreezeRequest.ToList();
        }

        private void ApproveAuthor_Click(object sender, RoutedEventArgs e)
        {
            AuthorRequest ar = (sender as Button).DataContext as AuthorRequest;

            ar.Status = "Approved";
            ar.User.RoleId = 2;

            Core.DB.SaveChanges();

            MessageBox.Show("Одобрено");
        }

        private void RejectAuthor_Click(object sender, RoutedEventArgs e)
        {
            AuthorRequest ar = (sender as Button).DataContext as AuthorRequest;

            ar.Status = "Rejected";
            Core.DB.SaveChanges();
        }

        private void FreezeUser_Click(object sender, RoutedEventArgs e)
        {
            User u = (sender as Button).DataContext as User;

            u.IsFrozen = true;
            Core.DB.SaveChanges();

            MessageBox.Show("Пользователь заморожен");
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            User u = (sender as Button).DataContext as User;

            u.Password = "123456";
            Core.DB.SaveChanges();

            MessageBox.Show("Пароль изменен");
        }

        private void ApproveUnfreeze_Click(object sender, RoutedEventArgs e)
        {
            UnfreezeRequest ur = (sender as Button).DataContext as UnfreezeRequest;

            ur.Status = "Approved";

            if (ur.TargetType == "User")
            {
                User u = Core.DB.User.FirstOrDefault(x => x.Id == ur.TargetId);
                u.IsFrozen = false;
            }

            if (ur.TargetType == "Book")
            {
                Book b = Core.DB.Book.FirstOrDefault(x => x.Id == ur.TargetId);
                b.IsFrozen = false;
            }

            Core.DB.SaveChanges();

            MessageBox.Show("Разморозка выполнена");
        }
    }
}