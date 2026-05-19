using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var u = Core.CurrentUser;
            NameTb.Text = u.DisplayName;
            LoginTb.Text = u.Login;
            EmailTb.Text = u.Email;
            RoleTb.Text = u.Role.RoleName;

            ReviewsGrid.ItemsSource = Core.DB.Review.Where(x => x.UserId == u.Id).ToList();

            if (u.IsFrozen)
            {
                FreezePanel.Visibility = Visibility.Visible;
            }
        }

        private void RequestAuthor_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser.RoleId != 1)
            {
                MessageBox.Show("Вы не можете подать заявку, так как уже являетесь автором или администратором.");
                return;
            }

            var existingRequest = Core.DB.RoleRequest.FirstOrDefault(x => x.UserId == Core.CurrentUser.Id);
            if (existingRequest != null)
            {
                MessageBox.Show("Вы уже подали заявку на роль автора. Ожидайте решения администрации.");
                return;
            }
            RoleRequest ar = new RoleRequest()
            {
                UserId = Core.CurrentUser.Id,
                CreatedAt = DateTime.Now
            };
            Core.DB.RoleRequest.Add(ar);
            Core.DB.SaveChanges();
            MessageBox.Show("Заявка на роль автора успешно отправлена");
        }

        private void Unfreeze_Click(object sender, RoutedEventArgs e)
        {
            UnfreezeRequest ur = new UnfreezeRequest()
            {
                UserId = Core.CurrentUser.Id,
                TargetType = "User",
                TargetId = Core.CurrentUser.Id,
                Reason = ReasonBox.Text
            };
            Core.DB.UnfreezeRequest.Add(ur);
            Core.DB.SaveChanges();
            MessageBox.Show("Заявка на разморозку отправлена");
            ReasonBox.Clear();
        }
    }
}