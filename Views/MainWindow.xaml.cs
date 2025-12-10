using System.Windows;
using RentalSystem.WPF.Views;

namespace RentalSystem.WPF.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ApplyUserRole();
            SetupButtonClickHandlers();
        }

        private void ApplyUserRole()
        {
            // Устанавливаем информацию о пользователе
            if (UserNameText != null)
                UserNameText.Text = UserSession.CurrentUserName;

            if (UserRoleText != null)
                UserRoleText.Text = $"Роль: {(UserSession.IsAdmin ? "Администратор" : "Пользователь")}";

            // Настраиваем меню в зависимости от роли
            if (UserSession.IsAdmin)
            {
                // Админ видит Клиенты
                if (ClientsButton != null)
                    ClientsButton.Visibility = Visibility.Visible;
                if (ProfileButton != null)
                    ProfileButton.Visibility = Visibility.Collapsed;
            }
            else
            {
                // Пользователь видит Профиль
                if (ClientsButton != null)
                    ClientsButton.Visibility = Visibility.Collapsed;
                if (ProfileButton != null)
                    ProfileButton.Visibility = Visibility.Visible;
            }
        }

        private void SetupButtonClickHandlers()
        {
            if (ClientsButton != null)
                ClientsButton.Click += ClientsButton_Click;
            if (ProfileButton != null)
                ProfileButton.Click += ProfileButton_Click;
            if (InventoryButton != null)
                InventoryButton.Click += InventoryButton_Click;
            if (RentalsButton != null)
                RentalsButton.Click += RentalsButton_Click;
            if (LogoutButton != null)
                LogoutButton.Click += LogoutButton_Click;
        }

        private void ClientsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new ClientsWindow();
            window.Show();
            this.Close();
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new ProfileWindow();
            window.Show();
            this.Close();
        }

        private void InventoryButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new InventoryWindow();
            window.Show();
            this.Close();
        }

        private void RentalsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new RentalsWindow();
            window.Show();
            this.Close();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            // Выход из системы
            UserSession.Logout();

            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}