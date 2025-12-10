using System.Windows;
using System.Windows.Controls;

namespace RentalSystem.WPF.Views
{
    public partial class BaseWindow : Window
    {
        // НЕ объявляем поля здесь - они уже созданы автоматически из XAML
        // protected TextBlock TitleText; // УДАЛИТЬ
        // protected TextBlock UserInfoText; // УДАЛИТЬ
        // protected TextBlock StatusText; // УДАЛИТЬ
        // protected Button BackButton; // УДАЛИТЬ

        public BaseWindow()
        {
            InitializeComponent();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Элементы уже доступны через их имена из XAML
            if (BackButton != null)
                BackButton.Click += BackButton_Click;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ReturnToMainWindow();
        }

        protected void ReturnToMainWindow()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        protected void SetTitle(string title)
        {
            if (TitleText != null)
                TitleText.Text = title;
            this.Title = title;
        }

        protected void SetUserInfo(string info)
        {
            if (UserInfoText != null)
                UserInfoText.Text = info;
        }

        protected void SetStatus(string status)
        {
            if (StatusText != null)
                StatusText.Text = status;
        }
    }
}