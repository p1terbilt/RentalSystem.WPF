using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using RentalSystem.WPF.Helpers;
using RentalSystem.WPF.Models;
using RentalSystem.WPF.Services;
using RentalSystem.WPF.Views;

namespace RentalSystem.WPF.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly AppSettings _settings;
        private readonly ApiService _apiService;
        private LoginModel _loginModel;
        private bool _isLoading;
        private string _statusMessage;

        public LoginModel LoginModel
        {
            get => _loginModel;
            set => SetProperty(ref _loginModel, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            _settings = new AppSettings();
            _apiService = new ApiService(_settings.ApiBaseUrl); // ИСПРАВЛЕНО
            LoginModel = new LoginModel();
            StatusMessage = "";
            IsLoading = false;

            LoginCommand = new RelayCommand(async () => await LoginAsync());
        }

        public LoginViewModel(AppSettings settings, ApiService apiService)
        {
            _settings = settings;
            _apiService = apiService;
            LoginModel = new LoginModel();
            StatusMessage = "";
            IsLoading = false;

            LoginCommand = new RelayCommand(async () => await LoginAsync());
        }

        private async Task LoginAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "Выполняется вход...";

                // ИСПРАВЛЕННЫЙ ВЫЗОВ API
                var response = await _apiService.LoginAsync(new LoginDto
                {
                    Username = LoginModel.Username,
                    Password = LoginModel.Password
                });

                if (response != null && !string.IsNullOrEmpty(response.Token))
                {
                    // Сохраняем данные пользователя
                    _settings.Token = response.Token;
                    _settings.UserRole = response.Role;
                    _settings.UserFullName = response.FullName;
                    _settings.TokenExpiry = response.Expires;

                    // Устанавливаем токен в ApiService
                    _apiService.SetToken(response.Token);

                    // Сохраняем в UserSession
                    UserSession.Login(
                        token: response.Token,
                        role: response.Role,
                        userName: response.FullName,
                        userId: response.UserId
                    );

                    StatusMessage = "Вход успешен!";

                    // Открываем главное окно
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        var mainWindow = new MainWindow();
                        mainWindow.Show();
                        CloseLoginWindow();
                    });
                }
                else
                {
                    StatusMessage = "Неверные учетные данные";
                    ShowError("Неверное имя пользователя или пароль");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка входа";
                ShowError($"Ошибка при входе: {ex.Message}\n\nДля теста используйте:\nЛогин: admin\nПароль: admin123");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void CloseLoginWindow()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                foreach (Window window in Application.Current.Windows)
                {
                    if (window is LoginWindow)
                    {
                        window.Close();
                        break;
                    }
                }
            });
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}