using System.Linq;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    public partial class CatalogPage : Page
    {
        public CatalogPage()
        {
            InitializeComponent();
            UpdateList();
        }

        private void UpdateList()
        {
            var list = Core.DB.Book.Where(b => b.IsFrozen == false).ToList();

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                string search = SearchBox.Text.ToLower();
                list = list.Where(b => b.Title.ToLower().Contains(search) ||
                                     b.User.DisplayName.ToLower().Contains(search)).ToList();
            }

            BooksGrid.ItemsSource = list;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateList();
        }
    }
}