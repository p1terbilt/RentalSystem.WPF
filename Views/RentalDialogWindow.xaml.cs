using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using RentalSystem.WPF.Models;
using RentalSystem.WPF.Services;

namespace RentalSystem.WPF.Views
{
    public partial class RentalDialogWindow : Window
    {
        private List<ClientDto> _clients = new List<ClientDto>();
        private List<InventoryItemDto> _availableItems = new List<InventoryItemDto>();

        public RentalDto Rental { get; private set; }

        public RentalDialogWindow()
        {
            InitializeComponent();
            Title = "Новый прокат";
            StartDatePicker.SelectedDate = DateTime.Today;
            EndDatePicker.SelectedDate = DateTime.Today.AddDays(7);
            Loaded += Window_Loaded;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await LoadClientsAsync();
                await LoadAvailableItemsAsync();

                if (ClientComboBox.Items.Count > 0)
                    ClientComboBox.SelectedIndex = 0;

                if (ItemComboBox.Items.Count > 0)
                    ItemComboBox.SelectedIndex = 0;

                CalculateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
            }
        }

        private async Task LoadClientsAsync()
        {
            try
            {
                _clients = await App.ApiService.GetClientsAsync() ?? new List<ClientDto>();
                ClientComboBox.ItemsSource = _clients;
                ClientComboBox.DisplayMemberPath = "FullName";
                ClientComboBox.SelectedValuePath = "Id";
            }
            catch (Exception ex)
            {
                throw new Exception($"Не удалось загрузить клиентов: {ex.Message}");
            }
        }

        private async Task LoadAvailableItemsAsync()
        {
            try
            {
                _availableItems = await App.ApiService.GetAvailableInventoryItemsAsync()
                    ?? new List<InventoryItemDto>();
                ItemComboBox.ItemsSource = _availableItems;
                ItemComboBox.DisplayMemberPath = "Name";
                ItemComboBox.SelectedValuePath = "Id";
            }
            catch (Exception ex)
            {
                throw new Exception($"Не удалось загрузить оборудование: {ex.Message}");
            }
        }

        // Остальные методы остаются без изменений...
        // CalculateTotal, ValidateForm, SaveButton_Click, etc.
    }
}