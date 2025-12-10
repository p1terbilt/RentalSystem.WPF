using RentalSystem.WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace RentalSystem.WPF.Views
{
    public partial class ClientsWindow : Window
    {
        private List<ClientDto> _clients = new List<ClientDto>();
        private List<ClientDto> _filteredClients = new List<ClientDto>();

        public ClientsWindow()
        {
            InitializeComponent();
            Loaded += Window_Loaded;

            if (ClientsGrid != null)
                ClientsGrid.SelectionChanged += ClientsGrid_SelectionChanged;
        }

        private void ApplyRoleRestrictions()
        {
            if (!UserSession.IsAdmin)
            {
                if (AddClientButton != null)
                    AddClientButton.Visibility = Visibility.Collapsed;
                if (EditClientButton != null)
                    EditClientButton.Visibility = Visibility.Collapsed;
                if (DeleteClientButton != null)
                    DeleteClientButton.Visibility = Visibility.Collapsed;

                var actionColumn = ClientsGrid.Columns.OfType<DataGridTemplateColumn>().FirstOrDefault();
                if (actionColumn != null)
                    actionColumn.Visibility = Visibility.Collapsed;
            }
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ApplyRoleRestrictions();
            await LoadClients();
            UpdateStatus();
        }

        private async Task LoadClients()
        {
            try
            {
                // ЗАГРУЗКА С API
                var clients = await App.ApiService.GetClientsAsync();
                _clients = clients ?? new List<ClientDto>();
                _filteredClients = new List<ClientDto>(_clients);

                ClientsGrid.ItemsSource = _filteredClients;
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке клиентов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatus()
        {
            if (StatusTextBlock != null)
                StatusTextBlock.Text = $"Всего клиентов: {_clients.Count}";
        }

        private void ClientsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = ClientsGrid.SelectedItem != null;

            if (EditClientButton != null)
                EditClientButton.IsEnabled = hasSelection;

            if (DeleteClientButton != null)
                DeleteClientButton.IsEnabled = hasSelection;
        }

        // ===== ОБРАБОТЧИКИ КНОПОК =====

        private async void AddClientButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new ClientDialogWindow();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    // СОЗДАНИЕ ЧЕРЕЗ API
                    var newClientDto = new CreateClientDto
                    {
                        FullName = dialog.Client.FullName,
                        Phone = dialog.Client.Phone,
                        Email = dialog.Client.Email,
                        DocumentNumber = dialog.Client.DocumentNumber
                    };

                    var createdClient = await App.ApiService.CreateClientAsync(newClientDto);

                    // Обновляем списки
                    _clients.Add(createdClient);
                    _filteredClients.Add(createdClient);

                    ClientsGrid.ItemsSource = null;
                    ClientsGrid.ItemsSource = _filteredClients;

                    MessageBox.Show("Клиент добавлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    UpdateStatus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении клиента: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void EditClientButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ClientsGrid.SelectedItem is ClientDto selectedClient)
            {
                var dialog = new ClientDialogWindow(selectedClient);
                if (dialog.ShowDialog() == true)
                {
                    try
                    {
                        // ОБНОВЛЕНИЕ ЧЕРЕЗ API
                        await App.ApiService.UpdateClientAsync(selectedClient.Id, dialog.Client);

                        // Обновляем данные в списке
                        selectedClient.FullName = dialog.Client.FullName;
                        selectedClient.Phone = dialog.Client.Phone;
                        selectedClient.Email = dialog.Client.Email;
                        selectedClient.DocumentNumber = dialog.Client.DocumentNumber;

                        ClientsGrid.ItemsSource = null;
                        ClientsGrid.ItemsSource = _filteredClients;

                        MessageBox.Show("Данные клиента обновлены!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при обновлении клиента: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void DeleteClientButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ClientsGrid.SelectedItem is ClientDto selectedClient)
            {
                var result = MessageBox.Show($"Удалить клиента {selectedClient.FullName}?", "Подтверждение удаления",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // УДАЛЕНИЕ ЧЕРЕЗ API
                        await App.ApiService.DeleteClientAsync(selectedClient.Id);

                        _clients.RemoveAll(c => c.Id == selectedClient.Id);
                        _filteredClients.RemoveAll(c => c.Id == selectedClient.Id);

                        ClientsGrid.ItemsSource = null;
                        ClientsGrid.ItemsSource = _filteredClients;

                        MessageBox.Show("Клиент удален!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        UpdateStatus();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении клиента: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Кнопки в строке таблицы
        private void EditRowButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if ((sender as Button)?.DataContext is ClientDto client)
            {
                ClientsGrid.SelectedItem = client;
                EditClientButton_Click(sender, e);
            }
        }

        private void DeleteRowButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if ((sender as Button)?.DataContext is ClientDto client)
            {
                ClientsGrid.SelectedItem = client;
                DeleteClientButton_Click(sender, e);
            }
        }

        // Поиск
        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchText = SearchBox.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                _filteredClients = new List<ClientDto>(_clients);
                ClientsGrid.ItemsSource = null;
                ClientsGrid.ItemsSource = _filteredClients;
                UpdateStatus();
                return;
            }

            try
            {
                // ПОИСК ЧЕРЕЗ API
                var searchResults = await App.ApiService.SearchClientsAsync(searchText);
                _filteredClients = searchResults ?? new List<ClientDto>();

                ClientsGrid.ItemsSource = null;
                ClientsGrid.ItemsSource = _filteredClients;
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearSearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Clear();
            _filteredClients = new List<ClientDto>(_clients);
            ClientsGrid.ItemsSource = null;
            ClientsGrid.ItemsSource = _filteredClients;
            UpdateStatus();
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadClients();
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
    }
}