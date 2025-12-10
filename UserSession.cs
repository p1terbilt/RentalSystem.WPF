using System;
using System.Windows;

namespace RentalSystem.WPF
{
    public static class UserSession
    {
        public static string Token { get; private set; }
        public static string CurrentRole { get; private set; }
        public static string CurrentUserName { get; private set; }
        public static int CurrentUserId { get; private set; }

        public static bool IsAdmin => CurrentRole == "Admin";
        public static bool IsLoggedIn => !string.IsNullOrEmpty(Token);

        public static void Login(string token, string role, string userName, int userId)
        {
            Token = token;
            CurrentRole = role;
            CurrentUserName = userName;
            CurrentUserId = userId;

            // Устанавливаем токен в ApiService
            if (Application.Current is App)
            {
                App.ApiService.SetToken(token);
            }
        }

        public static void Logout()
        {
            Token = null;
            CurrentRole = null;
            CurrentUserName = null;
            CurrentUserId = 0;

            // Очищаем токен в ApiService
            if (Application.Current is App)
            {
                App.ApiService.ClearToken();
            }
        }
    }
}