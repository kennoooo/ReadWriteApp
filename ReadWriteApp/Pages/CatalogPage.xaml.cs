using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    public partial class CatalogPage : Page
    {
        private List<Book> books = new List<Book>();

        public CatalogPage()
        {
            InitializeComponent();

            LoadGenres();

            if (SortBox.SelectedIndex < 0)
                SortBox.SelectedIndex = 0;

            UpdateList();
        }

        private void LoadGenres()
        {
            GenreBox.Items.Clear();

            GenreBox.Items.Add(new ComboBoxItem
            {
                Content = "Все жанры",
                Tag = 0
            });

            foreach (var genre in Core.DB.Genre.ToList())
            {
                GenreBox.Items.Add(new ComboBoxItem
                {
                    Content = genre.Name,
                    Tag = genre.Id
                });
            }

            GenreBox.SelectedIndex = 0;
        }

        private void UpdateList()
        {
            books = Core.DB.Book
                .Where(b => b.IsFrozen == false)
                .ToList();

            // поиск
            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                string search = SearchBox.Text.ToLower();

                books = books.Where(b =>
                    (b.Title ?? "").ToLower().Contains(search)
                ).ToList();
            }

            // фильтр жанров
            var selectedGenre = GenreBox.SelectedItem as ComboBoxItem;

            if (selectedGenre != null &&
                selectedGenre.Tag != null &&
                (int)selectedGenre.Tag != 0)
            {
                int genreId = (int)selectedGenre.Tag;

                books = books.Where(b =>
                    b.Genre.Any(g => g.Id == genreId)
                ).ToList();
            }

            // сортировка
            if (SortBox.SelectedIndex == 0)
            {
                books = books.OrderBy(b => b.Title).ToList();
            }
            else
            {
                books = books.OrderByDescending(b =>
                    Core.DB.Review
                    .Where(r => r.BookId == b.Id)
                    .Select(r => (double?)r.Rating)
                    .DefaultIfEmpty(0)
                    .Average()
                ).ToList();
            }

            BooksGrid.ItemsSource = books;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateList();
        }

        private void GenreBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateList();
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateList();
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            if (btn == null)
                return;

            Book book = btn.Tag as Book;

            if (book == null)
                return;

            NavigationService.Navigate(new BookPage(book));
        }

        private void AddToList_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            if (btn == null)
                return;

            Book book = btn.Tag as Book;

            if (book == null)
                return;

            var exists = Core.DB.ReadingList.FirstOrDefault(x =>
                x.UserId == Core.CurrentUser.Id &&
                x.BookId == book.Id);

            if (exists != null)
            {
                MessageBox.Show("Книга уже есть в списке");
                return;
            }

            ReadingList item = new ReadingList()
            {
                UserId = Core.CurrentUser.Id,
                BookId = book.Id,
                Status = "Planned"
            };

            Core.DB.ReadingList.Add(item);

            Core.DB.SaveChanges();

            MessageBox.Show("Книга добавлена");
        }
    }
}