using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using RentalSystem.WPF.Models;

namespace RentalSystem.WPF.Views
{
    public partial class RentalsWindow : Window
    {
        private List<RentalDto> _rentals = new List<RentalDto>();
        private List<RentalDto> _filteredRentals = new List<RentalDto>();
        private RentalDto _selectedRental;

        public RentalsWindow()
        {
            InitializeComponent();
            Loaded += Window_Loaded;
            RentalsGrid.SelectionChanged += RentalsGrid_SelectionChanged;
        }

        private void ApplyRoleRestrictions()
        {
            if (!UserSession.IsAdmin)
            {
                if (NewRentalButton != null) NewRentalButton.Visibility = Visibility.Collapsed;
                if (EditRentalButton != null) EditRentalButton.Visibility = Visibility.Collapsed;
                if (CompleteRentalButton != null) CompleteRentalButton.Visibility = Visibility.Collapsed;
                if (CancelRentalButton != null) CancelRentalButton.Visibility = Visibility.Collapsed;
                if (DeleteRentalButton != null) DeleteRentalButton.Visibility = Visibility.Collapsed;

                var actionColumn = RentalsGrid.Columns.OfType<DataGridTemplateColumn>().FirstOrDefault();
                if (actionColumn != null)
                    actionColumn.Visibility = Visibility.Collapsed;

                this.Title = "Мои прокаты";
                if (TitleText != null)
                    TitleText.Text = "📋 Мои прокаты";

                if (StatusFilter != null)
                    StatusFilter.Visibility = Visibility.Collapsed;

                if (DateFromFilter != null)
                    DateFromFilter.Visibility = Visibility.Collapsed;
                if (DateToFilter != null)
                    DateToFilter.Visibility = Visibility.Collapsed;

                var dashText = FindName("DashText") as TextBlock;
                if (dashText != null)
                    dashText.Visibility = Visibility.Collapsed;
            }
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ApplyRoleRestrictions();
            await LoadRentals();
            UpdateStatistics();
        }

        private async Task LoadRentals()
        {
            try
            {
                var rentals = await App.ApiService.GetRentalsAsync();
                _rentals = ConvertApiRentalsToDisplayRentals(rentals ?? new List<RentalDto>());

                if (UserSession.IsAdmin)
                {
                    _filteredRentals = new List<RentalDto>(_rentals);
                }
                else
                {
                    _filteredRentals = _rentals.Where(r => r.UserId == UserSession.CurrentUserId).ToList();
                }

                RentalsGrid.ItemsSource = _filteredRentals;
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке прокатов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private List<RentalDto> ConvertApiRentalsToDisplayRentals(List<RentalDto> apiRentals)
        {
            return apiRentals.Select(rental => new RentalDto
            {
                Id = rental.Id,
                InventoryItemId = rental.InventoryItemId,
                InventoryItemName = rental.InventoryItemName,
                ItemId = rental.InventoryItemId,
                ItemName = rental.InventoryItemName,
                ClientId = rental.ClientId,
                ClientName = rental.ClientName,
                UserId = rental.UserId,
                UserName = rental.UserName,
                StartDate = rental.RentalDate,
                EndDate = rental.ExpectedReturnDate,
                RentalDate = rental.RentalDate,
                ExpectedReturnDate = rental.ExpectedReturnDate,
                Status = ConvertStatus(rental.Status),
                TotalPrice = rental.TotalCost ?? 0,
                TotalCost = rental.TotalCost,
                Deposit = 0,
                Notes = rental.Notes,
                CreatedAt = rental.RentalDate
            }).ToList();
        }

        private string ConvertStatus(string apiStatus)
        {
            return apiStatus switch
            {
                "Active" => "Активный",
                "Completed" => "Завершен",
                "Overdue" => "Просрочен",
                "Cancelled" => "Отменен",
                _ => apiStatus
            };
        }

        private string ConvertToApiStatus(string displayStatus)
        {
            return displayStatus switch
            {
                "Активный" => "Active",
                "Завершен" => "Completed",
                "Просрочен" => "Overdue",
                "Отменен" => "Cancelled",
                _ => displayStatus
            };
        }

        private void RefreshDataGrid()
        {
            RentalsGrid.ItemsSource = null;
            RentalsGrid.ItemsSource = _filteredRentals;
            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            if (StatusTextBlock != null)
            {
                if (UserSession.IsAdmin)
                {
                    StatusTextBlock.Text = $"Всего прокатов: {_rentals.Count}";
                }
                else
                {
                    int myRentals = _rentals.Count(r => r.UserId == UserSession.CurrentUserId);
                    StatusTextBlock.Text = $"Мои прокаты: {myRentals}";
                }
            }

            if (RevenueTextBlock != null)
            {
                decimal totalRevenue;
                if (UserSession.IsAdmin)
                {
                    totalRevenue = _rentals
                        .Where(r => r.Status == "Завершен")
                        .Sum(r => r.TotalPrice);
                    RevenueTextBlock.Text = $"Общий доход: {totalRevenue:N0} ₽";
                }
                else
                {
                    totalRevenue = _rentals
                        .Where(r => r.UserId == UserSession.CurrentUserId && r.Status == "Завершен")
                        .Sum(r => r.TotalPrice);
                    RevenueTextBlock.Text = $"Мои расходы: {totalRevenue:N0} ₽";
                }
            }

            if (ActiveRentalsText != null)
            {
                int activeCount;
                if (UserSession.IsAdmin)
                {
                    activeCount = _rentals.Count(r => r.Status == "Активный");
                }
                else
                {
                    activeCount = _rentals.Count(r => r.UserId == UserSession.CurrentUserId && r.Status == "Активный");
                }
                ActiveRentalsText.Text = $"Активных: {activeCount}";
            }

            if (OverdueRentalsText != null)
            {
                int overdueCount;
                if (UserSession.IsAdmin)
                {
                    overdueCount = _rentals.Count(r => r.Status == "Просрочен");
                }
                else
                {
                    overdueCount = _rentals.Count(r =>
                        r.UserId == UserSession.CurrentUserId && r.Status == "Просрочен");
                }
                OverdueRentalsText.Text = $"Просрочено: {overdueCount}";
            }
        }

        private void RentalsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedRental = RentalsGrid.SelectedItem as RentalDto;

            if (EditRentalButton != null)
                EditRentalButton.IsEnabled = _selectedRental != null && UserSession.IsAdmin;

            if (DeleteRentalButton != null)
                DeleteRentalButton.IsEnabled = _selectedRental != null && UserSession.IsAdmin;

            if (CompleteRentalButton != null)
                CompleteRentalButton.IsEnabled = _selectedRental != null && UserSession.IsAdmin &&
                    (_selectedRental.Status == "Активный" || _selectedRental.Status == "Просрочен");

            if (CancelRentalButton != null)
                CancelRentalButton.IsEnabled = _selectedRental != null && UserSession.IsAdmin &&
                    _selectedRental.Status == "Активный";
        }

        // ===== ОБРАБОТЧИКИ КНОПОК =====

        private void EditRentalButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedRental == null)
            {
                MessageBox.Show("Выберите прокат для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show("Редактирование прокатов в разработке", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void NewRentalButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var clients = await App.ApiService.GetClientsAsync();
                var items = await App.ApiService.GetAvailableInventoryItemsAsync();

                var dialog = new RentalDialogWindow();
                if (dialog.ShowDialog() == true)
                {
                    var newRentalDto = new CreateRentalDto
                    {
                        InventoryItemId = dialog.Rental.ItemId,
                        ClientId = dialog.Rental.ClientId,
                        ExpectedReturnDate = dialog.Rental.EndDate,
                        Notes = dialog.Rental.Notes
                    };

                    var createdRental = await App.ApiService.CreateRentalAsync(newRentalDto);

                    var displayRental = new RentalDto
                    {
                        Id = createdRental.Id,
                        InventoryItemId = createdRental.InventoryItemId,
                        InventoryItemName = createdRental.InventoryItemName,
                        ItemId = createdRental.InventoryItemId,
                        ItemName = createdRental.InventoryItemName,
                        ClientId = createdRental.ClientId,
                        ClientName = createdRental.ClientName,
                        UserId = createdRental.UserId,
                        UserName = createdRental.UserName,
                        StartDate = createdRental.RentalDate,
                        EndDate = createdRental.ExpectedReturnDate,
                        RentalDate = createdRental.RentalDate,
                        ExpectedReturnDate = createdRental.ExpectedReturnDate,
                        Status = ConvertStatus(createdRental.Status),
                        TotalPrice = createdRental.TotalCost ?? 0,
                        TotalCost = createdRental.TotalCost,
                        Notes = createdRental.Notes,
                        CreatedAt = createdRental.RentalDate
                    };

                    _rentals.Add(displayRental);
                    _filteredRentals.Add(displayRental);
                    RefreshDataGrid();

                    MessageBox.Show("Прокат успешно создан!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    RentalsGrid.SelectedItem = displayRental;
                    RentalsGrid.ScrollIntoView(displayRental);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании проката: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void CompleteRentalButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedRental == null || (_selectedRental.Status != "Активный" && _selectedRental.Status != "Просрочен"))
            {
                MessageBox.Show("Выберите активный или просроченный прокат для завершения", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Завершить прокат #{_selectedRental.Id}?\nКлиент: {_selectedRental.ClientName}\nОборудование: {_selectedRental.ItemName}",
                "Завершение проката",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var returnDto = new ReturnRentalDto
                    {
                        ActualReturnDate = DateTime.Now,
                        Notes = "Возврат через приложение"
                    };

                    await App.ApiService.ReturnRentalAsync(_selectedRental.Id, returnDto);

                    _selectedRental.Status = "Завершен";
                    _selectedRental.EndDate = DateTime.Now;

                    RefreshDataGrid();
                    MessageBox.Show("Прокат завершен успешно!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при завершении проката: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void CancelRentalButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedRental == null || _selectedRental.Status != "Активный")
            {
                MessageBox.Show("Выберите активный прокат для отмены", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Отменить прокат #{_selectedRental.Id}?\nКлиент: {_selectedRental.ClientName}\nОборудование: {_selectedRental.ItemName}",
                "Отмена проката",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // TODO: Добавить метод отмены в API
                    _selectedRental.Status = "Отменен";

                    RefreshDataGrid();
                    MessageBox.Show("Прокат отменен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при отмене проката: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void DeleteRentalButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedRental == null)
            {
                MessageBox.Show("Выберите прокат для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить прокат #{_selectedRental.Id}?\nКлиент: {_selectedRental.ClientName}\nОборудование: {_selectedRental.ItemName}",
                "Удаление проката",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await App.ApiService.DeleteRentalAsync(_selectedRental.Id);

                    _rentals.RemoveAll(r => r.Id == _selectedRental.Id);
                    _filteredRentals.RemoveAll(r => r.Id == _selectedRental.Id);

                    RefreshDataGrid();
                    MessageBox.Show("Прокат удален!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    _selectedRental = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении проката: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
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

            if ((sender as Button)?.DataContext is RentalDto rental)
            {
                RentalsGrid.SelectedItem = rental;
                EditRentalButton_Click(sender, e);
            }
        }

        private void CompleteRowButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if ((sender as Button)?.DataContext is RentalDto rental)
            {
                RentalsGrid.SelectedItem = rental;
                CompleteRentalButton_Click(sender, e);
            }
        }

        private void CancelRowButton_Click(object sender, RoutedEventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен. Требуются права администратора.", "Ошибка доступа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if ((sender as Button)?.DataContext is RentalDto rental)
            {
                RentalsGrid.SelectedItem = rental;
                CancelRentalButton_Click(sender, e);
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

            if ((sender as Button)?.DataContext is RentalDto rental)
            {
                RentalsGrid.SelectedItem = rental;
                DeleteRentalButton_Click(sender, e);
            }
        }

        // ===== ПОИСК И ФИЛЬТРАЦИЯ =====

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void ClearSearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Clear();
            if (StatusFilter != null) StatusFilter.SelectedIndex = 0;
            if (DateFromFilter != null) DateFromFilter.SelectedDate = null;
            if (DateToFilter != null) DateToFilter.SelectedDate = null;

            if (UserSession.IsAdmin)
            {
                _filteredRentals = new List<RentalDto>(_rentals);
            }
            else
            {
                _filteredRentals = _rentals.Where(r => r.UserId == UserSession.CurrentUserId).ToList();
            }

            RefreshDataGrid();
        }

        private void ApplyFilters()
        {
            string searchText = SearchBox.Text.ToLower();
            string selectedStatus = (StatusFilter?.SelectedItem as ComboBoxItem)?.Content.ToString();
            DateTime? dateFrom = DateFromFilter?.SelectedDate;
            DateTime? dateTo = DateToFilter?.SelectedDate;

            var sourceList = UserSession.IsAdmin ? _rentals : _rentals.Where(r => r.UserId == UserSession.CurrentUserId).ToList();

            _filteredRentals = sourceList.Where(rental =>
            {
                bool matchesSearch = string.IsNullOrWhiteSpace(searchText) ||
                                   rental.ClientName.ToLower().Contains(searchText) ||
                                   rental.ItemName.ToLower().Contains(searchText);

                bool matchesStatus = selectedStatus == "Все статусы" || rental.Status == selectedStatus;

                bool matchesDate = true;
                if (dateFrom.HasValue)
                    matchesDate = matchesDate && rental.StartDate >= dateFrom.Value;
                if (dateTo.HasValue)
                    matchesDate = matchesDate && rental.StartDate <= dateTo.Value;

                return matchesSearch && matchesStatus && matchesDate;
            }).ToList();

            RefreshDataGrid();
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadRentals();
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