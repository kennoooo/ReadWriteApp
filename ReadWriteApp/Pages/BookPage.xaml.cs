using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace ReadWriteApp.Pages
{
    public partial class BookPage : Page
    {
        private Book currentBook;

        public BookPage(Book book)
        {
            InitializeComponent();
            currentBook = book;
            LoadBookData();
        }

        private void LoadBookData()
        {
            TitleTb.Text = currentBook.Title;
            AuthorTb.Text = "Автор: " + currentBook.User.DisplayName;
            DescTb.Text = currentBook.Description;
            ContentTb.Text = currentBook.TextContent;

            if (!string.IsNullOrWhiteSpace(currentBook.CoverPath))
            {
                try
                {
                    BookCoverImg.Source = new BitmapImage(new Uri(currentBook.CoverPath, UriKind.Absolute));
                }
                catch
                {
                    BookCoverImg.Source = null;
                }
            }

            var genres = currentBook.Genre.Select(g => g.GenreName).ToList();
            GenresTb.Text = "Жанры: " + string.Join(", ", genres);

            if (currentBook.Review.Any())
            {
                RatingTb.Text = "Рейтинг: " + currentBook.Review.Average(x => x.Rating).ToString("0.0");
            }
            else
            {
                RatingTb.Text = "Рейтинг: Нет оценок";
            }

            ReviewsGrid.ItemsSource = currentBook.Review.ToList();

            if (Core.CurrentUser.RoleId != 3)
            {
                FreezeBookBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void FreezeBookBtn_Click(object sender, RoutedEventArgs e)
        {
            currentBook.IsFrozen = true;
            Core.DB.SaveChanges();
            MessageBox.Show("Книга заморожена");
        }

        private void AddReview_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(RatingBox.Text, out int rating) || rating < 1 || rating > 10)
            {
                MessageBox.Show("Оценка должна быть числом от 1 до 10");
                return;
            }

            Review r = new Review()
            {
                UserId = Core.CurrentUser.Id,
                BookId = currentBook.Id,
                ReviewText = ReviewBox.Text,
                Rating = rating,
                CreatedAt = DateTime.Now
            };
            Core.DB.Review.Add(r);
            Core.DB.SaveChanges();
            MessageBox.Show("Отзыв добавлен");
            LoadBookData();
        }

        private void ComplaintBook_Click(object sender, RoutedEventArgs e)
        {
            Complaint c = new Complaint()
            {
                UserId = Core.CurrentUser.Id,
                BookId = currentBook.Id,
                Reason = "Жалоба на книгу"
            };
            Core.DB.Complaint.Add(c);
            Core.DB.SaveChanges();
            MessageBox.Show("Жалоба отправлена");
        }

        private void ComplaintAuthor_Click(object sender, RoutedEventArgs e)
        {
            Complaint c = new Complaint()
            {
                UserId = Core.CurrentUser.Id,
                BookId = currentBook.Id,
                Reason = "Жалоба на автора: " + currentBook.User.Login
            };
            Core.DB.Complaint.Add(c);
            Core.DB.SaveChanges();
            MessageBox.Show("Жалоба отправлена");
        }

        private void ComplaintReview_Click(object sender, RoutedEventArgs e)
        {
            var review = (sender as Button).DataContext as Review;
            Complaint c = new Complaint()
            {
                UserId = Core.CurrentUser.Id,
                ReviewId = review.Id,
                Reason = "Жалоба на отзыв"
            };
            Core.DB.Complaint.Add(c);
            Core.DB.SaveChanges();
            MessageBox.Show("Жалоба отправлена");
        }
    }
}