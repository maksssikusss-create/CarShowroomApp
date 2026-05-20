using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarShowroomApp
{
    public partial class AddRequestWindow : Window
    {
        public AddRequestWindow()
        {
            InitializeComponent();
            LoadData();
            DpRequestDate.SelectedDate = DateTime.Today;
        }

        private void LoadData()
        {
            var context = CarShowroomEntities.GetContext();
            CmbClient.ItemsSource = context.Clients.ToList();
            CmbCar.ItemsSource = context.Cars.Where(c => c.Status == "В наличии").ToList();
            CmbEmployee.ItemsSource = context.Employees.ToList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbClient.SelectedItem == null ||
                CmbCar.SelectedItem == null ||
                CmbEmployee.SelectedItem == null ||
                !DpRequestDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var client = (Client)CmbClient.SelectedItem;
                var car = (Car)CmbCar.SelectedItem;
                var employee = (Employee)CmbEmployee.SelectedItem;
                var requestTypeItem = (ComboBoxItem)CmbRequestType.SelectedItem;
                var statusItem = (ComboBoxItem)CmbStatus.SelectedItem;

                var request = new Request
                {
                    ClientID = client.ClientID,
                    CarID = car.CarID,
                    EmployeeID = employee.EmployeeID,
                    RequestType = requestTypeItem?.Content.ToString() ?? "Покупка",
                    RequestDate = DpRequestDate.SelectedDate.Value,
                    Status = statusItem?.Content.ToString() ?? "Активна"
                };

                var context = CarShowroomEntities.GetContext();
                context.Requests.Add(request);
                context.SaveChanges();

                MessageBox.Show("Заявка успешно добавлена!", "Успех",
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