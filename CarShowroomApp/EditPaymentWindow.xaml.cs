using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarShowroomApp
{
    public partial class EditPaymentWindow : Window
    {
        private readonly Payment _payment;

        public EditPaymentWindow(Payment payment)
        {
            InitializeComponent();
            _payment = payment;
            LoadContracts();
            FillFields();
        }

        private void LoadContracts()
        {
            var context = CarShowroomEntities.GetContext();
            CmbContract.ItemsSource = context.Contracts.ToList();
        }

        private void FillFields()
        {
            // Установка договора
            var context = CarShowroomEntities.GetContext();
            var contract = context.Contracts.FirstOrDefault(c => c.ContractID == _payment.ContractID);
            if (contract != null)
                CmbContract.SelectedItem = contract;

            // Установка даты
            DpPaymentDate.SelectedDate = _payment.PaymentDate;

            // Установка суммы
            TxtAmount.Text = _payment.Amount.ToString();

            // Установка статуса
            foreach (ComboBoxItem item in CmbPaymentStatus.Items)
            {
                if (item.Content.ToString() == _payment.PaymentStatus)
                {
                    CmbPaymentStatus.SelectedItem = item;
                    break;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbContract.SelectedItem == null ||
                !DpPaymentDate.SelectedDate.HasValue ||
                string.IsNullOrWhiteSpace(TxtAmount.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TxtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Некорректная сумма",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var contract = (Contract)CmbContract.SelectedItem;
                var statusItem = (ComboBoxItem)CmbPaymentStatus.SelectedItem;

                _payment.ContractID = contract.ContractID;
                _payment.PaymentDate = DpPaymentDate.SelectedDate.Value;
                _payment.Amount = amount;
                _payment.PaymentStatus = statusItem?.Content.ToString() ?? "Оплачено";

                var context = CarShowroomEntities.GetContext();
                context.Entry(_payment).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();

                MessageBox.Show("Платеж успешно обновлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                new MainWindow().ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().ShowDialog();
            this.Close();
        }
    }
}