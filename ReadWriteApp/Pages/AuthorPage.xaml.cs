using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    public partial class AuthorPage : Page
    {
        public AuthorPage()
        {
            InitializeComponent();

            BooksGrid.ItemsSource = Core.DB.Book
                .Where(x => x.AuthorId == Core.CurrentUser.Id)
                .ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Book b = new Book()
            {
                Title = TitleBox.Text,
                Description = DescBox.Text,
                ContentText = ContentBox.Text,
                AuthorId = Core.CurrentUser.Id,
                IsFrozen = false
            };

            Core.DB.Book.Add(b);
            Core.DB.SaveChanges();

            MessageBox.Show("Книга добавлена");
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            Book b = (sender as Button).DataContext as Book;

            b.Title += " (Изменено)";
            Core.DB.SaveChanges();

            MessageBox.Show("Изменено");
        }

        private void Unfreeze_Click(object sender, RoutedEventArgs e)
        {
            Book b = (sender as Button).DataContext as Book;

            UnfreezeRequest ur = new UnfreezeRequest()
            {
                TargetType = "Book",
                TargetId = b.Id,
                Reason = "Прошу разморозить книгу",
                Status = "Pending"
            };

            Core.DB.UnfreezeRequest.Add(ur);
            Core.DB.SaveChanges();

            MessageBox.Show("Заявка отправлена");
        }
    }
}