using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using RentalSystem.WPF.Models;

namespace RentalSystem.WPF.Views
{
    public partial class InventoryWindow : Window
    {
        private List<InventoryItemDto> _inventory = new List<InventoryItemDto>();
        private List<InventoryItemDto> _filteredInventory = new List<InventoryItemDto>();
        private InventoryItemDto _selectedItem;

        public InventoryWindow()
        {
            InitializeComponent();
            Loaded += Window_Loaded;
            InventoryGrid.SelectionChanged += InventoryGrid_SelectionChanged;
        }

        private void ApplyRoleRestrictions()
        {
            if (!UserSession.IsAdmin)
            {
                if (AddItemButton != null) AddItemButton.Visibility = Visibility.Collapsed;
                if (EditItemButton != null) EditItemButton.Visibility = Visibility.Collapsed;
                if (DeleteItemButton != null) DeleteItemButton.Visibility = Visibility.Collapsed;

                var actionColumn = InventoryGrid.Columns.OfType<DataGridTemplateColumn>().FirstOrDefault();
                if (actionColumn != null)
                    actionColumn.Visibility = Visibility.Collapsed;

                this.Title = "Каталог оборудования";
                if (TitleText != null)
                    TitleText.Text = "📦 Каталог оборудования";
            }
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ApplyRoleRestrictions();
            await LoadInventory();
            await LoadCategories();
            UpdateStatus();
        }

        private async Task LoadCategories()
        {
            try
            {
                var categories = await App.ApiService.GetCategoriesAsync();
                if (CategoryFilter != null)
                {
                    CategoryFilter.Items.Clear();
                    CategoryFilter.Items.Add("Все категории");
                    foreach (var category in categories)
                    {
                        CategoryFilter.Items.Add(category.Name);
                    }
                    CategoryFilter.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки категорий: {ex.Message}");
            }
        }

        private async Task LoadInventory()
        {
            try
            {
                var items = await App.ApiService.GetInventoryItemsAsync();
                _inventory = ConvertApiItemsToDisplayItems(items ?? new List<InventoryItemDto>());
                _filteredInventory = new List<InventoryItemDto>(_inventory);

                InventoryGrid.ItemsSource = _filteredInventory;
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке инвентаря: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private List<InventoryItemDto> ConvertApiItemsToDisplayItems(List<InventoryItemDto> apiItems)
        {
            return apiItems.Select(item => new InventoryItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Category = item.CategoryName ?? "Без категории",
                CategoryName = item.CategoryName ?? "Без категории",
                SerialNumber = item.SerialNumber ?? "",
                Status = ConvertStatus(item.Status),
                Price = item.DailyRate,
                DailyRate = item.DailyRate,
                Quantity = item.Quantity,
                Description = item.Description,
                CreatedAt = item.CreatedAt,
                UpdatedAt = item.UpdatedAt
            }).ToList();
        }

        private string ConvertStatus(string apiStatus)
        {
            return apiStatus switch
            {
                "Available" => "Доступно",
                "Rented" => "В аренде",
                "InRepair" => "В ремонте",
                "WrittenOff" => "Списано",
                _ => apiStatus
            };
        }

        private string ConvertToApiStatus(string displayStatus)
        {
            return displayStatus switch
            {
                "Доступно" => "Available",
                "В аренде" => "Rented",
                "В ремонте" => "InRepair",
                "Списано" => "WrittenOff",
                _ => displayStatus
            };
        }

        private void RefreshDataGrid()
        {
            InventoryGrid.ItemsSource = null;
            InventoryGrid.ItemsSource = _filteredInventory;
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            if (StatusTextBlock != null)
            {
                int totalItems = _inventory.Sum(i => i.Quantity);
                decimal totalValue = _inventory.Sum(i => i.DailyRate * i.Quantity);
                StatusTextBlock.Text = $"Всего позиций: {_inventory.Count} | Количество единиц: {totalItems} | Общая стоимость: {totalValue:N0} ₽";
            }

            if (StatisticsTextBlock != null)
            {
                int available = _inventory.Count(i => i.Status == "Доступно");
                int rented = _inventory.Count(i => i.Status == "В аренде");
                int repair = _inventory.Count(i => i.Status == "В ремонте");
                int writtenOff = _inventory.Count(i => i.Status == "Списано");
                StatisticsTextBlock.Text = $"Доступно: {available} | В аренде: {rented} | В ремонте: {repair} | Списано: {writtenOff}";
            }
        }

        private void InventoryGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedItem = InventoryGrid.SelectedItem as InventoryItemDto;

            if (EditItemButton != null)
                EditItemButton.IsEnabled = _selectedItem != null && UserSession.IsAdmin;

            if (DeleteItemButton != null)
                DeleteItemButton.IsEnabled = _selectedItem != null && UserSession.IsAdmin;

            if (RentButton != null)
                RentButton.IsEnabled = _selectedItem != null && _selectedItem.Status == "Доступно";
        }

        private async void AddItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new InventoryItemDialogWindow();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var newItemDto = new CreateInventoryItemDto
                    {
                        Name = dialog.Item.Name,
                        Description = dialog.Item.Description,
                        CategoryId = 1,
                        Quantity = dialog.Item.Quantity,
                        DailyRate = dialog.Item.Price,
                        Status = "Available"
                    };

                    var createdItem = await App.ApiService.CreateInventoryItemAsync(newItemDto);

                    var displayItem = new InventoryItemDto
                    {
                        Id = createdItem.Id,
                        Name = createdItem.Name,
                        Category = createdItem.CategoryName ?? "Без категории",
                        CategoryName = createdItem.CategoryName ?? "Без категории",
                        SerialNumber = createdItem.SerialNumber ?? "",
                        Status = ConvertStatus(createdItem.Status),
                        Price = createdItem.DailyRate,
                        DailyRate = createdItem.DailyRate,
                        Quantity = createdItem.Quantity,
                        Description = createdItem.Description,
                        CreatedAt = createdItem.CreatedAt,
                        UpdatedAt = createdItem.UpdatedAt
                    };

                    _inventory.Add(displayItem);
                    _filteredInventory.Add(displayItem);

                    RefreshDataGrid();

                    MessageBox.Show("Оборудование добавлено!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    InventoryGrid.SelectedItem = displayItem;
                    InventoryGrid.ScrollIntoView(displayItem);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении оборудования: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void EditItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedItem == null)
            {
                MessageBox.Show("Выберите оборудование для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new InventoryItemDialogWindow(_selectedItem);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var updateDto = new UpdateInventoryItemDto
                    {
                        Name = dialog.Item.Name,
                        Description = dialog.Item.Description,
                        CategoryId = 1,
                        Quantity = dialog.Item.Quantity,
                        DailyRate = dialog.Item.Price,
                        Status = ConvertToApiStatus(dialog.Item.Status)
                    };

                    await App.ApiService.UpdateInventoryItemAsync(_selectedItem.Id, updateDto);

                    _selectedItem.Name = dialog.Item.Name;
                    _selectedItem.Description = dialog.Item.Description;
                    _selectedItem.Quantity = dialog.Item.Quantity;
                    _selectedItem.Price = dialog.Item.Price;
                    _selectedItem.DailyRate = dialog.Item.Price;
                    _selectedItem.Status = dialog.Item.Status;
                    _selectedItem.UpdatedAt = DateTime.UtcNow;

                    RefreshDataGrid();
                    MessageBox.Show("Данные оборудования обновлены!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении оборудования: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void DeleteItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedItem == null)
            {
                MessageBox.Show("Выберите оборудование для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить оборудование:\n{_selectedItem.Name}?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await App.ApiService.DeleteInventoryItemAsync(_selectedItem.Id);

                    _inventory.RemoveAll(i => i.Id == _selectedItem.Id);
                    _filteredInventory.RemoveAll(i => i.Id == _selectedItem.Id);

                    RefreshDataGrid();
                    MessageBox.Show("Оборудование удалено!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    _selectedItem = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении оборудования: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RentButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null || _selectedItem.Status != "Доступно")
            {
                MessageBox.Show("Выберите доступное оборудование", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!UserSession.IsAdmin)
            {
                var result = MessageBox.Show($"Хотите взять в прокат:\n\n" +
                                           $"📦 {_selectedItem.Name}\n" +
                                           $"📊 Категория: {_selectedItem.Category}\n" +
                                           $"💰 Цена: {_selectedItem.DailyRate:N0} ₽/день\n\n" +
                                           $"Заявка будет отправлена администратору на подтверждение.",
                    "📋 Заявка на прокат",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    MessageBox.Show($"✅ Заявка на прокат отправлена!\n\n" +
                                  $"Оборудование: {_selectedItem.Name}\n" +
                                  $"Администратор рассмотрит вашу заявку в ближайшее время.",
                        "✅ Заявка отправлена",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show($"Оборудование '{_selectedItem.Name}' подготовлено к аренду.\nОткройте модуль прокатов для оформления.",
                    "Аренда оборудования",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void EditRowButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if ((sender as Button)?.DataContext is InventoryItemDto item)
            {
                InventoryGrid.SelectedItem = item;
                EditItemButton_Click(sender, e);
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

            if ((sender as Button)?.DataContext is InventoryItemDto item)
            {
                InventoryGrid.SelectedItem = item;
                DeleteItemButton_Click(sender, e);
            }
        }

        private void RentRowButton_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is InventoryItemDto item)
            {
                InventoryGrid.SelectedItem = item;
                RentButton_Click(sender, e);
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void ClearSearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Clear();
            if (CategoryFilter != null) CategoryFilter.SelectedIndex = 0;
            if (StatusFilter != null) StatusFilter.SelectedIndex = 0;

            _filteredInventory = new List<InventoryItemDto>(_inventory);
            RefreshDataGrid();
        }

        private void ApplyFilters()
        {
            string searchText = SearchBox.Text.ToLower();
            string selectedCategory = (CategoryFilter?.SelectedItem as string) ?? "Все категории";
            string selectedStatus = (StatusFilter?.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Все статусы";

            _filteredInventory = _inventory.Where(item =>
            {
                bool matchesSearch = string.IsNullOrWhiteSpace(searchText) ||
                                   item.Name.ToLower().Contains(searchText) ||
                                   (item.Description != null && item.Description.ToLower().Contains(searchText));

                bool matchesCategory = selectedCategory == "Все категории" ||
                                      item.Category == selectedCategory;

                bool matchesStatus = selectedStatus == "Все статусы" ||
                                    item.Status == selectedStatus;

                return matchesSearch && matchesCategory && matchesStatus;
            }).ToList();

            RefreshDataGrid();
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadInventory();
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