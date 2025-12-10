using System.Windows;
using System.Windows.Input;
using RentalSystem.WPF.Helpers;
using RentalSystem.WPF.Views;

namespace RentalSystem.WPF.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public ICommand ShowClientsCommand { get; }
        public ICommand ShowInventoryCommand { get; }
        public ICommand ShowRentalsCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel()
        {
            ShowClientsCommand = new RelayCommand(() => ShowWindow(new ClientsWindow()));
            ShowInventoryCommand = new RelayCommand(() => ShowWindow(new InventoryWindow()));
            ShowRentalsCommand = new RelayCommand(() => ShowWindow(new RentalsWindow()));
            LogoutCommand = new RelayCommand(Logout);
        }

        private void ShowWindow(Window window)
        {
            window.Show();
            // Закрываем главное окно
            foreach (Window w in Application.Current.Windows)
            {
                if (w is MainWindow)
                {
                    w.Close();
                    break;
                }
            }
        }

        private void Logout()
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();

            // Закрываем главное окно
            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainWindow)
                {
                    window.Close();
                    break;
                }
            }
        }
    }
}