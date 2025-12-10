using System;
using System.Windows;
using System.Windows.Controls;

namespace RentalSystem.WPF.Views
{
    public partial class ProfileWindow : Window
    {
        public ProfileWindow()
        {
            InitializeComponent();
            Loaded += Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUserData();
        }

        private void LoadUserData()
        {
            // Загружаем тестовые данные пользователя
            // В реальном приложении здесь был бы запрос к API

            UserNameText.Text = UserSession.IsAdmin ? "Администратор" : "Пользователь";
            UserRoleText.Text = $"Роль: {(UserSession.IsAdmin ? "Администратор" : "Пользователь")}";
            FullNameText.Text = UserSession.IsAdmin ? "Администратор Системы" : "Иванов Иван Иванович";
            EmailText.Text = UserSession.IsAdmin ? "admin@rentalpro.ru" : "user@example.com";
            PhoneText.Text = UserSession.IsAdmin ? "+7 (999) 000-00-00" : "+7 (999) 123-45-67";
            RegistrationDateText.Text = DateTime.Now.AddMonths(-3).ToString("dd.MM.yyyy");

            // Заполняем поле для изменения имени текущим именем
            NewNameBox.Text = FullNameText.Text;
        }

        private void SaveNameButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewNameBox.Text))
            {
                ShowError("Введите новое имя");
                return;
            }

            FullNameText.Text = NewNameBox.Text;
            ShowSuccess("Имя успешно изменено!");
        }

        private void ChangePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            HideMessages();

            // Проверяем текущий пароль
            if (string.IsNullOrWhiteSpace(CurrentPasswordBox.Password))
            {
                ShowError("Введите текущий пароль");
                return;
            }

            if (string.IsNullOrWhiteSpace(NewPasswordBox.Password))
            {
                ShowError("Введите новый пароль");
                return;
            }

            if (NewPasswordBox.Password.Length < 6)
            {
                ShowError("Новый пароль должен содержать минимум 6 символов");
                return;
            }

            if (NewPasswordBox.Password != ConfirmPasswordBox.Password)
            {
                ShowError("Пароли не совпадают");
                return;
            }

            // В реальном приложении здесь была бы проверка текущего пароля и обновление через API

            ShowSuccess("Пароль успешно изменен!");

            // Очищаем поля
            CurrentPasswordBox.Clear();
            NewPasswordBox.Clear();
            ConfirmPasswordBox.Clear();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ReturnToMainWindow();
        }

        private void ReturnToMainWindow()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorBorder.Visibility = Visibility.Visible;
            SuccessBorder.Visibility = Visibility.Collapsed;
        }

        private void ShowSuccess(string message)
        {
            SuccessMessage.Text = message;
            SuccessBorder.Visibility = Visibility.Visible;
            ErrorBorder.Visibility = Visibility.Collapsed;
        }

        private void HideMessages()
        {
            ErrorBorder.Visibility = Visibility.Collapsed;
            SuccessBorder.Visibility = Visibility.Collapsed;
        }
    }
}