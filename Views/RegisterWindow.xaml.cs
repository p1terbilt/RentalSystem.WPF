using System;
using System.Text.RegularExpressions;
using System.Windows;
using RentalSystem.WPF.Views;

namespace RentalSystem.WPF.Views
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            Loaded += Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            FullNameBox.Focus();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                HideErrors();

                if (ValidateForm())
                {
                    // В реальном приложении здесь был бы вызов API для регистрации
                    // Покажем успешное сообщение
                    ShowSuccess("Регистрация успешно завершена! Вы можете войти в систему.");

                    // В реальном приложении можно сразу авторизовать пользователя
                    // или вернуться к окну входа
                    MessageBox.Show($"Пользователь '{UsernameBox.Text}' успешно зарегистрирован!\n\n" +
                                   $"ФИО: {FullNameBox.Text}\n" +
                                   $"Email: {EmailBox.Text}\n" +
                                   $"Телефон: {PhoneBox.Text}",
                                   "Регистрация успешна",
                                   MessageBoxButton.OK, MessageBoxImage.Information);

                    // Закрываем окно регистрации
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при регистрации: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private bool ValidateForm()
        {
            // Проверка ФИО
            if (string.IsNullOrWhiteSpace(FullNameBox.Text))
            {
                ShowError("Введите ФИО");
                FullNameBox.Focus();
                return false;
            }

            // Проверка логина
            if (string.IsNullOrWhiteSpace(UsernameBox.Text))
            {
                ShowError("Введите логин");
                UsernameBox.Focus();
                return false;
            }

            if (UsernameBox.Text.Length < 3)
            {
                ShowError("Логин должен содержать минимум 3 символа");
                UsernameBox.Focus();
                return false;
            }

            // Проверка email
            if (string.IsNullOrWhiteSpace(EmailBox.Text))
            {
                ShowError("Введите email");
                EmailBox.Focus();
                return false;
            }

            if (!IsValidEmail(EmailBox.Text))
            {
                ShowError("Введите корректный email адрес");
                EmailBox.Focus();
                return false;
            }

            // Проверка телефона
            if (string.IsNullOrWhiteSpace(PhoneBox.Text))
            {
                ShowError("Введите телефон");
                PhoneBox.Focus();
                return false;
            }

            // Проверка пароля
            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                ShowError("Введите пароль");
                PasswordBox.Focus();
                return false;
            }

            if (PasswordBox.Password.Length < 6)
            {
                ShowError("Пароль должен содержать минимум 6 символов");
                PasswordBox.Focus();
                return false;
            }

            // Проверка подтверждения пароля
            if (string.IsNullOrWhiteSpace(ConfirmPasswordBox.Password))
            {
                ShowError("Подтвердите пароль");
                ConfirmPasswordBox.Focus();
                return false;
            }

            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                ShowError("Пароли не совпадают");
                ConfirmPasswordBox.Focus();
                ConfirmPasswordBox.Clear();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        private void ShowError(string message)
        {
            if (ErrorMessage != null)
            {
                ErrorMessage.Text = message;
                ErrorBorder.Visibility = Visibility.Visible;
                SuccessBorder.Visibility = Visibility.Collapsed;
            }
        }

        private void ShowSuccess(string message)
        {
            if (SuccessMessage != null)
            {
                SuccessMessage.Text = message;
                SuccessBorder.Visibility = Visibility.Visible;
                ErrorBorder.Visibility = Visibility.Collapsed;
            }
        }

        private void HideErrors()
        {
            if (ErrorBorder != null)
                ErrorBorder.Visibility = Visibility.Collapsed;
            if (SuccessBorder != null)
                SuccessBorder.Visibility = Visibility.Collapsed;
        }

        // Тестовые данные для быстрого заполнения
        private void FillTestData()
        {
            FullNameBox.Text = "Иванов Иван Иванович";
            UsernameBox.Text = "newuser";
            EmailBox.Text = "newuser@example.com";
            PhoneBox.Text = "+7 (999) 123-45-67";
            PasswordBox.Password = "password123";
            ConfirmPasswordBox.Password = "password123";
        }
    }
}