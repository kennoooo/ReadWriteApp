using System;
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
            UnfreezeRequest request = new UnfreezeRequest()
            {
                TargetType = "User",
                TargetId = Core.CurrentUser.Id,
                Reason = ReasonBox.Text,
                Status = "Pending",
                CreationDate = DateTime.Now
            };

            Core.DB.UnfreezeRequest.Add(request);
            Core.DB.SaveChanges();

            MessageBox.Show("Заявка отправлена");
        }
    }
}