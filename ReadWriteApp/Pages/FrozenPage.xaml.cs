using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    public partial class FrozenPage : Page
    {
        public FrozenPage()
        {
            InitializeComponent();
        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReasonBox.Text))
            {
                MessageBox.Show("Укажите причину");
                return;
            }

            UnfreezeRequest request = new UnfreezeRequest()
            {
                UserId = Core.CurrentUser.Id,
                TargetType = "User",
                TargetId = Core.CurrentUser.Id,
                Reason = ReasonBox.Text
            };
            Core.DB.UnfreezeRequest.Add(request);
            Core.DB.SaveChanges();
            MessageBox.Show("Заявка отправлена. Ожидайте решения администратора.");
            ReasonBox.Clear();
        }
    }
}