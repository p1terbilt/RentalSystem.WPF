using System;
using System.Windows;
using System.Text.RegularExpressions;
using RentalSystem.WPF.Models; // Добавляем using

namespace RentalSystem.WPF.Views
{
    public partial class ClientDialogWindow : Window
    {
        public ClientDto Client { get; private set; }

        public ClientDialogWindow()
        {
            InitializeComponent();
            Title = "Добавление клиента";
        }

        public ClientDialogWindow(ClientDto client)
        {
            InitializeComponent();
            Title = "Редактирование клиента";
            Client = client;

            // Заполняем поля данными
            FullNameBox.Text = client.FullName;
            PhoneBox.Text = client.Phone;
            EmailBox.Text = client.Email;
            DocumentBox.Text = client.DocumentNumber;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateForm())
            {
                Client = new ClientDto
                {
                    FullName = FullNameBox.Text.Trim(),
                    Phone = PhoneBox.Text.Trim(),
                    Email = EmailBox.Text.Trim(),
                    DocumentNumber = DocumentBox.Text.Trim()
                };

                DialogResult = true;
                Close();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool ValidateForm()
        {
            ClearErrors();

            if (string.IsNullOrWhiteSpace(FullNameBox.Text))
            {
                ShowError("Введите ФИО клиента");
                FullNameBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(PhoneBox.Text))
            {
                ShowError("Введите телефон клиента");
                PhoneBox.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(EmailBox.Text))
            {
                if (!IsValidEmail(EmailBox.Text))
                {
                    ShowError("Введите корректный email");
                    EmailBox.Focus();
                    return false;
                }
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void ShowError(string message)
        {
            if (ErrorMessage != null)
            {
                ErrorMessage.Text = message;
                ErrorMessage.Visibility = Visibility.Visible;
            }
        }

        private void ClearErrors()
        {
            if (ErrorMessage != null)
            {
                ErrorMessage.Visibility = Visibility.Collapsed;
            }
        }
    }
}