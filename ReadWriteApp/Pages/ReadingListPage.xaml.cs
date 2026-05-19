using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    public partial class ReadingListPage : Page
    {
        public List<string> Statuses { get; set; } = new List<string> { "Заброшено", "В планах", "Читаю", "Прочитано" };

        public ReadingListPage()
        {
            InitializeComponent();
            DataContext = this;

            StatusBox.ItemsSource = Statuses;
            StatusBox.SelectedIndex = 1;

            LoadGenres();
            SortBox.SelectedIndex = 0;
            UpdateList();
        }

        private void LoadGenres()
        {
            if (GenreBox == null) return;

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
            if (StatusBox == null || GenreBox == null || SortBox == null || SearchBox == null) return;
            if (StatusBox.SelectedItem == null || GenreBox.SelectedItem == null || SortBox.SelectedItem == null) return;
            if (Core.CurrentUser == null) return;

            string status = StatusBox.SelectedItem.ToString();
            var list = Core.DB.ReadingList.Where(x => x.UserId == Core.CurrentUser.Id && x.Status == status).ToList();

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                string search = SearchBox.Text.ToLower();
                list = list.Where(b => b.Book.Title.ToLower().Contains(search) || b.Book.User.DisplayName.ToLower().Contains(search)).ToList();
            }

            var selectedGenre = GenreBox.SelectedItem as ComboBoxItem;
            if (selectedGenre != null && selectedGenre.Tag != null && (int)selectedGenre.Tag != 0)
            {
                int genreId = (int)selectedGenre.Tag;
                list = list.Where(b => b.Book.Genre.Any(g => g.Id == genreId)).ToList();
            }

            if (SortBox.SelectedIndex == 0)
            {
                list = list.OrderBy(b => b.Book.Title).ToList();
            }
            else
            {
                list = list.OrderByDescending(b => b.Book.Review.Any() ? b.Book.Review.Average(r => r.Rating) : 0).ToList();
            }

            GridBooks.ItemsSource = list;
        }

        private void StatusChange_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Core.CurrentUser == null) return;
            var comboBox = sender as ComboBox;
            if (comboBox != null && !comboBox.IsDropDownOpen) return;
            Core.DB.SaveChanges();
            UpdateList();
        }
    }
}