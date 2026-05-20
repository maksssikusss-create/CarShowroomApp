using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarShowroomApp
{
    public partial class AddPaymentWindow : Window
    {
        public AddPaymentWindow()
        {
            InitializeComponent();
            LoadData();
            DpPaymentDate.SelectedDate = DateTime.Today;
        }

        private void LoadData()
        {
            var context = CarShowroomEntities.GetContext();
            CmbContract.ItemsSource = context.Contracts.ToList();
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

                var payment = new Payment
                {
                    ContractID = contract.ContractID,
                    PaymentDate = DpPaymentDate.SelectedDate.Value,
                    Amount = amount,
                    PaymentStatus = statusItem?.Content.ToString() ?? "Оплачено"
                };

                var context = CarShowroomEntities.GetContext();
                context.Payments.Add(payment);
                context.SaveChanges();

                MessageBox.Show("Платеж успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                new MainWindow().ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}",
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