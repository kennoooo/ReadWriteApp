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

            var u = Core.CurrentUser;

            NameTb.Text = u.DisplayName;
            LoginTb.Text = u.Login;
            EmailTb.Text = u.Email;
            RoleTb.Text = u.Role.Name;

            ReviewsGrid.ItemsSource = Core.DB.Review
                .Where(x => x.UserId == u.Id)
                .ToList();

            if (u.IsFrozen == true)
            {
                FrozenTb.Text = "Аккаунт заморожен";
            }
        }

        private void RequestAuthor_Click(object sender, RoutedEventArgs e)
        {
            AuthorRequest ar = new AuthorRequest()
            {
                UserId = Core.CurrentUser.Id,
                Status = "Pending",
                CreationDate = DateTime.Now
            };

            Core.DB.AuthorRequest.Add(ar);
            Core.DB.SaveChanges();

            MessageBox.Show("Заявка отправлена");
        }

        private void Unfreeze_Click(object sender, RoutedEventArgs e)
        {
            UnfreezeRequest ur = new UnfreezeRequest()
            {
                TargetType = "User",
                TargetId = Core.CurrentUser.Id,
                Reason = ReasonBox.Text,
                Status = "Pending",
                CreationDate = DateTime.Now
            };

            Core.DB.UnfreezeRequest.Add(ur);
            Core.DB.SaveChanges();

            MessageBox.Show("Заявка отправлена");
        }
    }
}