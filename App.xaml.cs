using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using RentalSystem.WPF.Models;
using RentalSystem.WPF.Services;
using RentalSystem.WPF.Views;

namespace RentalSystem.WPF
{
    public partial class App : Application
    {
        public static ApiService ApiService { get; private set; }
        public static AppSettings Settings { get; private set; }
        private static readonly string SettingsFile = "appsettings.json";

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                // Загружаем настройки
                Settings = LoadSettings();

                // Создаем ApiService с вашим API URL
                // ВАЖНО: Убедитесь что ваш API запущен!
                string apiUrl = "https://localhost:7001"; // или 7000, 5000, 5001
                ApiService = new ApiService(apiUrl);

                // Если есть сохраненный токен, устанавливаем его
                if (!string.IsNullOrEmpty(Settings.Token))
                {
                    ApiService.SetToken(Settings.Token);
                }

                // Запускаем окно входа
                var loginWindow = new LoginWindow();
                loginWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска приложения: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private AppSettings LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsFile))
                {
                    var json = File.ReadAllText(SettingsFile);
                    return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch { }
            return new AppSettings();
        }

        public static void SaveSettings()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(Settings, options);
                File.WriteAllText(SettingsFile, json);
            }
            catch { }
        }
    }
}