using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarShowroomApp
{
    public partial class EditContractWindow : Window
    {
        private readonly Contract _contract;

        public EditContractWindow(Contract contract)
        {
            InitializeComponent();
            _contract = contract;
            LoadData();
            FillFields();
        }

        private void LoadData()
        {
            var context = CarShowroomEntities.GetContext();
            CmbClient.ItemsSource = context.Clients.ToList();
            CmbCar.ItemsSource = context.Cars.ToList();
        }

        private void FillFields()
        {
            var context = CarShowroomEntities.GetContext();
            CmbClient.SelectedItem = context.Clients.FirstOrDefault(c => c.ClientID == _contract.ClientID);
            CmbCar.SelectedItem = context.Cars.FirstOrDefault(c => c.CarID == _contract.CarID);

            TxtContractNumber.Text = _contract.ContractNumber;
            DpContractDate.SelectedDate = _contract.ContractDate;
            TxtAmount.Text = _contract.Amount.ToString();

            foreach (ComboBoxItem item in CmbPaymentMethod.Items)
                if (item.Content.ToString() == _contract.PaymentMethod) { CmbPaymentMethod.SelectedItem = item; break; }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtContractNumber.Text) || CmbClient.SelectedItem == null ||
                CmbCar.SelectedItem == null || !DpContractDate.SelectedDate.HasValue || string.IsNullOrWhiteSpace(TxtAmount.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TxtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Некорректная сумма", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var client = (Client)CmbClient.SelectedItem;
                var car = (Car)CmbCar.SelectedItem;
                var paymentMethodItem = (ComboBoxItem)CmbPaymentMethod.SelectedItem;

                _contract.ContractNumber = TxtContractNumber.Text.Trim();
                _contract.ClientID = client.ClientID;
                _contract.CarID = car.CarID;
                _contract.ContractDate = DpContractDate.SelectedDate.Value;
                _contract.Amount = amount;
                _contract.PaymentMethod = paymentMethodItem?.Content.ToString() ?? "Полная";

                var context = CarShowroomEntities.GetContext();
                context.Entry(_contract).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();

                MessageBox.Show("Договор успешно обновлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                new MainWindow().ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().ShowDialog();
            this.Close();
        }
    }
}