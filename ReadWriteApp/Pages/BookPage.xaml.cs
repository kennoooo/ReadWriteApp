using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    public partial class BookPage : Page
    {
        Book currentBook;

        public BookPage(Book book)
        {
            InitializeComponent();
            currentBook = book;

            TitleTb.Text = book.Title;
            DescTb.Text = book.Description;
            ContentTb.Text = book.ContentText;
            AuthorTb.Text = book.User.DisplayName;

            if (book.Review.Any())
            {
                RatingTb.Text = book.Review.Average(x => x.Rating).ToString("0.0");
            }

            ReviewsGrid.ItemsSource = book.Review.ToList();

            if (Core.CurrentUser.RoleId != 3)
            {
                FreezeBookBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void FreezeBookBtn_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null)
            {
                MessageBox.Show("Нет доступа");
                return;
            }

            var book = this.DataContext as Book;

            if (book == null)
            {
                MessageBox.Show("Книга не загружена");
                return;
            }

            // заморозка (если админ)
            if (Core.CurrentUser.RoleId != 3)
            {
                MessageBox.Show("Только админ может замораживать книги");
                return;
            }

            book.IsFrozen = true;
            Core.DB.SaveChanges();

            MessageBox.Show("Книга заморожена");
        }

        private void AddReview_Click(object sender, RoutedEventArgs e)
        {
            Review r = new Review()
            {
                UserId = Core.CurrentUser.Id,
                BookId = currentBook.Id,
                Text = ReviewBox.Text,
                Rating = Convert.ToInt32(RatingBox.Text)
            };

            Core.DB.Review.Add(r);
            Core.DB.SaveChanges();

            MessageBox.Show("Отзыв добавлен");
            NavigationService.Navigate(new BookPage(currentBook));
        }

        private void ComplaintBook_Click(object sender, RoutedEventArgs e)
        {
            Complaint c = new Complaint()
            {
                UserId = Core.CurrentUser.Id,
                TargetType = "Book",
                TargetId = currentBook.Id,
                Reason = "Жалоба на книгу"
            };

            Core.DB.Complaint.Add(c);
            Core.DB.SaveChanges();

            MessageBox.Show("Жалоба отправлена");
        }

        private void ComplaintReview_Click(object sender, RoutedEventArgs e)
        {
            Review review = (sender as Button).DataContext as Review;

            Complaint c = new Complaint()
            {
                UserId = Core.CurrentUser.Id,
                TargetType = "Review",
                TargetId = review.Id,
                Reason = "Жалоба на отзыв"
            };

            Core.DB.Complaint.Add(c);
            Core.DB.SaveChanges();

            MessageBox.Show("Жалоба отправлена");
        }
    }
}