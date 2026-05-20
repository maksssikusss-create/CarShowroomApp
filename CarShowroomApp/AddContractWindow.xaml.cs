using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarShowroomApp
{
    public partial class AddContractWindow : Window
    {
        public AddContractWindow()
        {
            InitializeComponent();
            LoadData();
            DpContractDate.SelectedDate = DateTime.Today;
        }

        private void LoadData()
        {
            var context = CarShowroomEntities.GetContext();
            CmbClient.ItemsSource = context.Clients.ToList();
            CmbCar.ItemsSource = context.Cars.Where(c => c.Status == "В наличии").ToList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtContractNumber.Text) ||
                CmbClient.SelectedItem == null ||
                CmbCar.SelectedItem == null ||
                !DpContractDate.SelectedDate.HasValue ||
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
                var client = (Client)CmbClient.SelectedItem;
                var car = (Car)CmbCar.SelectedItem;
                var paymentMethodItem = (ComboBoxItem)CmbPaymentMethod.SelectedItem;

                var contract = new Contract
                {
                    ContractNumber = TxtContractNumber.Text.Trim(),
                    ClientID = client.ClientID,
                    CarID = car.CarID,
                    ContractDate = DpContractDate.SelectedDate.Value,
                    Amount = amount,
                    PaymentMethod = paymentMethodItem?.Content.ToString() ?? "Полная"
                };

                var context = CarShowroomEntities.GetContext();
                context.Contracts.Add(contract);
                context.SaveChanges();

                MessageBox.Show("Договор успешно добавлен!", "Успех",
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