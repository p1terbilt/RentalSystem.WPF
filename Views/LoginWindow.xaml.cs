using RentalSystem.WPF.Models;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace RentalSystem.WPF.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            Loaded += Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UsernameBox.Focus();
        }

        // Обработчики кнопок быстрого ввода
        private void AdminButton_Click(object sender, RoutedEventArgs e)
        {
            UsernameBox.Text = "admin";
            PasswordBox.Focus();
        }

        private void AdminPassButton_Click(object sender, RoutedEventArgs e)
        {
            PasswordBox.Password = "admin123";
            PasswordBox.Focus();
        }

        private void User1Button_Click(object sender, RoutedEventArgs e)
        {
            UsernameBox.Text = "user1";
            PasswordBox.Focus();
        }

        private void UserPassButton_Click(object sender, RoutedEventArgs e)
        {
            PasswordBox.Password = "user123";
            PasswordBox.Focus();
        }

        // Кнопка для заполнения регистрации
        private void FillRegistrationButton_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Owner = this;
            registerWindow.ShowDialog();
        }

        // Кнопка регистрации
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Owner = this;
            registerWindow.ShowDialog();
        }

        // Основная кнопка входа (ОБНОВЛЕННЫЙ МЕТОД)
        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            await TryLogin();
        }

        private async Task TryLogin()
        {
            try
            {
                ErrorBorder.Visibility = Visibility.Collapsed;

                if (string.IsNullOrWhiteSpace(UsernameBox.Text))
                {
                    ShowError("Введите логин");
                    return;
                }

                if (string.IsNullOrWhiteSpace(PasswordBox.Password))
                {
                    ShowError("Введите пароль");
                    return;
                }

                // Показываем индикатор загрузки
                LoginButton.Content = "ВХОД...";
                LoginButton.IsEnabled = false;

                // Вход через реальное API
                var loginDto = new LoginDto
                {
                    Username = UsernameBox.Text,
                    Password = PasswordBox.Password
                };

                var response = await App.ApiService.LoginAsync(loginDto);

                // Сохраняем данные в UserSession
                UserSession.Login(
                    token: response.Token,
                    role: response.Role,
                    userName: response.FullName,
                    userId: response.UserId
                );

                // Открываем главное окно
                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка входа: {ex.Message}");
                PasswordBox.Clear();
            }
            finally
            {
                LoginButton.Content = "ВОЙТИ";
                LoginButton.IsEnabled = true;
            }
        }

        private void OpenMainWindow()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorBorder.Visibility = Visibility.Visible;
        }
    }
}