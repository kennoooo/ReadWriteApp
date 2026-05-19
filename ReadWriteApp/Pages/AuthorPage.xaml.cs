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
            LoadBooks();
        }

        private void LoadBooks()
        {
            BooksGrid.ItemsSource = Core.DB.Book.Where(x => x.AuthorId == Core.CurrentUser.Id).ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Book b = new Book()
            {
                Title = TitleBox.Text,
                Description = DescBox.Text,
                CoverPath = "default.jpg",
                TextContent = ContentBox.Text,
                AuthorId = Core.CurrentUser.Id,
                IsFrozen = false
            };
            Core.DB.Book.Add(b);
            Core.DB.SaveChanges();
            MessageBox.Show("Книга добавлена");

            TitleBox.Clear();
            DescBox.Clear();
            ContentBox.Clear();
            LoadBooks();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            Core.DB.SaveChanges();
            MessageBox.Show("Изменения сохранены");
        }

        private void Unfreeze_Click(object sender, RoutedEventArgs e)
        {
            Book b = (sender as Button).DataContext as Book;
            if (!b.IsFrozen)
            {
                MessageBox.Show("Книга не заморожена");
                return;
            }

            UnfreezeRequest ur = new UnfreezeRequest()
            {
                UserId = Core.CurrentUser.Id,
                TargetType = "Book",
                TargetId = b.Id,
                Reason = "Прошу разморозить книгу"
            };
            Core.DB.UnfreezeRequest.Add(ur);
            Core.DB.SaveChanges();
            MessageBox.Show("Заявка на разморозку отправлена");
        }
    }
}