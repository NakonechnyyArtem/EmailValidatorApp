using System;
using System.Windows;
using System.Windows.Controls;
using EmailValidatorLibrary;

namespace EmailValidatorApp
{
    public partial class MainWindow : Window
    {
        private readonly IEmailValidator _emailValidator;

        public MainWindow()
        {
            InitializeComponent();
            _emailValidator = new EmailValidator();
        }

        private void ValidateButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailInputTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowEmptyEmailWarning();
                return;
            }

            // Выполняем валидацию
            var result = _emailValidator.ValidateWithDetails(email);

            // Обновляем UI с результатами
            UpdateUIWithResults(result);
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            EmailInputTextBox.Clear();
            ClearResults();
            UpdateFooterStatus("Поля очищены");
        }

        private void ExampleButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null)
            {
                EmailInputTextBox.Text = button.Tag.ToString();
                ValidateButton_Click(sender, e);
            }
        }

        private void ShowEmptyEmailWarning()
        {
            MessageBox.Show("Пожалуйста, введите email для проверки",
                          "Пустой ввод",
                          MessageBoxButton.OK,
                          MessageBoxImage.Warning);
        }

        private void UpdateUIWithResults(EmailValidationResult result)
        {
            // Очищаем предыдущие результаты
            ClearResults();

            // Обновляем статус
            if (result.IsValid)
            {
                StatusTextBlock.Text = "✓ Email корректен";
                StatusTextBlock.Style = (Style)FindResource("ResultValidText");
            }
            else
            {
                StatusTextBlock.Text = "✗ Email некорректен";
                StatusTextBlock.Style = (Style)FindResource("ResultInvalidText");
            }

            // Обновляем части email
            LocalPartTextBlock.Text = string.IsNullOrEmpty(result.LocalPart) ? "-" : result.LocalPart;
            DomainPartTextBlock.Text = string.IsNullOrEmpty(result.DomainPart) ? "-" : result.DomainPart;
            NormalizedEmailTextBlock.Text = result.NormalizedEmail ?? "-";

            // Заполняем ошибки
            foreach (var error in result.Errors)
            {
                ErrorsItemsControl.Items.Add(error);
            }

            // Заполняем предупреждения
            foreach (var warning in result.Warnings)
            {
                WarningsItemsControl.Items.Add(warning);
            }

            // Обновляем статус в футере
            UpdateFooterStatus(result.ToString());
        }

        private void ClearResults()
        {
            StatusTextBlock.Text = "Ожидание ввода...";
            StatusTextBlock.Style = null;

            LocalPartTextBlock.Text = "-";
            DomainPartTextBlock.Text = "-";
            NormalizedEmailTextBlock.Text = "-";

            ErrorsItemsControl.Items.Clear();
            WarningsItemsControl.Items.Clear();
        }

        private void UpdateFooterStatus(string message)
        {
            FooterStatusTextBlock.Text = $"[{DateTime.Now:HH:mm:ss}] {message}";
        }

        private void EmailInputTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                ValidateButton_Click(sender, e);
            }
        }
    }
}