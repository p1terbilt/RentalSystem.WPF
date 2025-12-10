using RentalSystem.WPF.Models;
using RentalSystem.WPF.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace RentalSystem.WPF.Views
{
    public partial class InventoryItemDialogWindow : Window
    {
        private List<CategoryDto> _categories = new List<CategoryDto>();

        public InventoryItemDto Item { get; private set; }

        public InventoryItemDialogWindow()
        {
            InitializeComponent();
            Title = "Добавление оборудования";
            StatusBox.SelectedIndex = 0;
            Loaded += Window_Loaded;
        }

        public InventoryItemDialogWindow(InventoryItemDto item)
        {
            InitializeComponent();
            Title = "Редактирование оборудования";
            Item = item;
            Loaded += Window_Loaded;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await LoadCategoriesAsync();

                if (Item != null)
                {
                    LoadItemData();
                }
                else
                {
                    if (CategoryBox.Items.Count > 0)
                        CategoryBox.SelectedIndex = 0;
                    if (StatusBox.Items.Count > 0)
                        StatusBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                _categories = await App.ApiService.GetCategoriesAsync() ?? new List<CategoryDto>();

                // Заполняем ComboBox категорий
                CategoryBox.Items.Clear();
                foreach (var category in _categories)
                {
                    CategoryBox.Items.Add(category);
                }

                CategoryBox.DisplayMemberPath = "Name";
                CategoryBox.SelectedValuePath = "Id";
            }
            catch (Exception ex)
            {
                throw new Exception($"Не удалось загрузить категории: {ex.Message}");
            }
        }

        private void LoadItemData()
        {
            NameBox.Text = Item.Name;
            DescriptionBox.Text = Item.Description;
            PriceBox.Text = Item.Price.ToString("F2");
            QuantityBox.Text = Item.Quantity.ToString();
            SerialNumberBox.Text = Item.SerialNumber;

            // Устанавливаем категорию
            var category = _categories.FirstOrDefault(c => c.Id == Item.CategoryId);
            if (category != null)
            {
                CategoryBox.SelectedItem = category;
            }

            // Устанавливаем статус
            var statusItem = StatusBox.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(i => i.Content.ToString() == Item.Status);
            if (statusItem != null)
            {
                StatusBox.SelectedItem = statusItem;
            }
        }

        // Остальные методы без изменений...
        // SaveButton_Click, ValidateForm, etc.
    }
}