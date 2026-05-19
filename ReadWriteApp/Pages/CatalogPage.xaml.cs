using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ReadWriteApp.Pages
{
    public partial class CatalogPage : Page
    {
        public CatalogPage()
        {
            InitializeComponent();
            LoadGenres();
            SortBox.SelectedIndex = 0;
            UpdateList();
        }

        private void LoadGenres()
        {
            GenreBox.Items.Clear();
            GenreBox.Items.Add(new ComboBoxItem { Content = "Все жанры", Tag = 0 });
            foreach (var genre in Core.DB.Genre.ToList())
            {
                GenreBox.Items.Add(new ComboBoxItem { Content = genre.GenreName, Tag = genre.Id });
            }
            GenreBox.SelectedIndex = 0;
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            UpdateList();
        }

        private void UpdateList()
        {
            if (GenreBox.SelectedItem == null || SortBox.SelectedItem == null) return;

            var books = Core.DB.Book.Where(b => !b.IsFrozen).ToList();

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                string search = SearchBox.Text.ToLower();
                books = books.Where(b => b.Title.ToLower().Contains(search) || b.User.DisplayName.ToLower().Contains(search)).ToList();
            }

            var selectedGenre = GenreBox.SelectedItem as ComboBoxItem;
            if (selectedGenre.Tag != null && (int)selectedGenre.Tag != 0)
            {
                int genreId = (int)selectedGenre.Tag;
                books = books.Where(b => b.Genre.Any(g => g.Id == genreId)).ToList();
            }

            if (SortBox.SelectedIndex == 0)
            {
                books = books.OrderBy(b => b.Title).ToList();
            }
            else
            {
                books = books.OrderByDescending(b => b.Review.Any() ? b.Review.Average(r => r.Rating) : 0).ToList();
            }

            BooksGrid.ItemsSource = books;
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            var book = (sender as Button).DataContext as Book;
            NavigationService.Navigate(new BookPage(book));
        }

        private void AddToList_Click(object sender, RoutedEventArgs e)
        {
            var book = (sender as Button).DataContext as Book;
            var exists = Core.DB.ReadingList.FirstOrDefault(x => x.UserId == Core.CurrentUser.Id && x.BookId == book.Id);
            if (exists != null)
            {
                MessageBox.Show("Книга уже есть в вашем списке");
                return;
            }

            ReadingList item = new ReadingList()
            {
                UserId = Core.CurrentUser.Id,
                BookId = book.Id,
                Status = "В планах"
            };
            Core.DB.ReadingList.Add(item);
            Core.DB.SaveChanges();
            MessageBox.Show("Добавлено в список 'В планах'");
        }
    }
}