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
            LoadData();
        }

        private void LoadData()
        {
            ComplaintsGrid.ItemsSource = Core.DB.Complaint.ToList();
            RequestsGrid.ItemsSource = Core.DB.RoleRequest.ToList();
            UnfreezeGrid.ItemsSource = Core.DB.UnfreezeRequest.ToList();
            UsersGrid.ItemsSource = Core.DB.User.ToList();
        }

        private void DeleteComplaint_Click(object sender, RoutedEventArgs e)
        {
            Complaint c = (sender as Button).DataContext as Complaint;
            Core.DB.Complaint.Remove(c);
            Core.DB.SaveChanges();
            LoadData();
        }

        private void ApproveAuthor_Click(object sender, RoutedEventArgs e)
        {
            RoleRequest ar = (sender as Button).DataContext as RoleRequest;
            ar.User.RoleId = 2;
            Core.DB.RoleRequest.Remove(ar);
            Core.DB.SaveChanges();
            LoadData();
        }

        private void RejectAuthor_Click(object sender, RoutedEventArgs e)
        {
            RoleRequest ar = (sender as Button).DataContext as RoleRequest;
            Core.DB.RoleRequest.Remove(ar);
            Core.DB.SaveChanges();
            LoadData();
        }

        private void ApproveUnfreeze_Click(object sender, RoutedEventArgs e)
        {
            UnfreezeRequest ur = (sender as Button).DataContext as UnfreezeRequest;

            if (ur.TargetType == "User")
            {
                User u = Core.DB.User.FirstOrDefault(x => x.Id == ur.TargetId);
                if (u != null) u.IsFrozen = false;
            }
            else if (ur.TargetType == "Book")
            {
                Book b = Core.DB.Book.FirstOrDefault(x => x.Id == ur.TargetId);
                if (b != null) b.IsFrozen = false;
            }

            Core.DB.UnfreezeRequest.Remove(ur);
            Core.DB.SaveChanges();
            LoadData();
        }

        private void RejectUnfreeze_Click(object sender, RoutedEventArgs e)
        {
            UnfreezeRequest ur = (sender as Button).DataContext as UnfreezeRequest;
            Core.DB.UnfreezeRequest.Remove(ur);
            Core.DB.SaveChanges();
            LoadData();
        }

        private void SaveUser_Click(object sender, RoutedEventArgs e)
        {
            Core.DB.SaveChanges();
            MessageBox.Show("Изменения пользователя сохранены");
        }

        private void ResetPassword_Click(object sender, RoutedEventArgs e)
        {
            User u = (sender as Button).DataContext as User;
            u.Password = "123456";
            Core.DB.SaveChanges();
            MessageBox.Show("Пароль сброшен на 123456");
        }
    }
}