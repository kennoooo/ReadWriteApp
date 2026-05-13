using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            // Берем данные из нашего Core.CurrentUser
            var user = Core.CurrentUser;
            if (user == null) return;

            // Заполняем текстовые поля
            TxtName.Text = user.DisplayName;
            TxtLogin.Text = user.Login;
            TxtEmail.Text = user.Email;

            // Если роль загружена вместе с пользователем, выводим её имя
            if (user.Role != null)
                TxtRole.Text = user.Role.Name;

            // Если пользователь уже автор или админ, прячем кнопку заявки
            if (user.RoleId == 2 || user.RoleId == 3)
            {
                BtnRequestAuthor.Visibility = Visibility.Collapsed;
            }

            // Загружаем отзывы текущего пользователя из БД
            var userReviews = Core.DB.Review.Where(r => r.UserId == user.Id).ToList();
            ReviewsGrid.ItemsSource = userReviews;
        }

        private void RequestAuthor_Click(object sender, RoutedEventArgs e)
        {
            int userId = Core.CurrentUser.Id;

            // Проверяем, нет ли уже такой заявки в БД
            var existingRequest = Core.DB.AuthorRequest.FirstOrDefault(r => r.UserId == userId);

            if (existingRequest != null)
            {
                MessageBox.Show($"Ваша заявка уже отправлена. Текущий статус: {existingRequest.Status}");
                return;
            }

            // СОЗДАНИЕ И ЗАПИСЬ ДАННЫХ В БД
            try
            {
                AuthorRequest newRequest = new AuthorRequest
                {
                    UserId = userId,
                    Status = "Pending",
                    CreationDate = DateTime.Now
                };

                Core.DB.AuthorRequest.Add(newRequest); // Добавляем в контекст
                Core.DB.SaveChanges();                 // Сохраняем в SQL Server

                MessageBox.Show("Заявка успешно отправлена на рассмотрение администратору!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при отправке заявки: " + ex.Message);
            }
        }
    }
}