using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarShowroomApp
{
    public partial class EditRequestWindow : Window
    {
        private readonly Request _request;

        public EditRequestWindow(Request request)
        {
            InitializeComponent();
            _request = request;
            LoadData();
            FillFields();
        }

        private void LoadData()
        {
            var context = CarShowroomEntities.GetContext();
            CmbClient.ItemsSource = context.Clients.ToList();
            CmbCar.ItemsSource = context.Cars.ToList();
            CmbEmployee.ItemsSource = context.Employees.ToList();
        }

        private void FillFields()
        {
            var context = CarShowroomEntities.GetContext();

            CmbClient.SelectedItem = context.Clients.FirstOrDefault(c => c.ClientID == _request.ClientID);
            CmbCar.SelectedItem = context.Cars.FirstOrDefault(c => c.CarID == _request.CarID);
            CmbEmployee.SelectedItem = context.Employees.FirstOrDefault(e => e.EmployeeID == _request.EmployeeID);

            DpRequestDate.SelectedDate = _request.RequestDate;

            foreach (ComboBoxItem item in CmbRequestType.Items)
                if (item.Content.ToString() == _request.RequestType) { CmbRequestType.SelectedItem = item; break; }

            foreach (ComboBoxItem item in CmbStatus.Items)
                if (item.Content.ToString() == _request.Status) { CmbStatus.SelectedItem = item; break; }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbClient.SelectedItem == null || CmbCar.SelectedItem == null ||
                CmbEmployee.SelectedItem == null || !DpRequestDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var client = (Client)CmbClient.SelectedItem;
                var car = (Car)CmbCar.SelectedItem;
                var employee = (Employee)CmbEmployee.SelectedItem;
                var requestTypeItem = (ComboBoxItem)CmbRequestType.SelectedItem;
                var statusItem = (ComboBoxItem)CmbStatus.SelectedItem;

                _request.ClientID = client.ClientID;
                _request.CarID = car.CarID;
                _request.EmployeeID = employee.EmployeeID;
                _request.RequestType = requestTypeItem?.Content.ToString() ?? "Покупка";
                _request.RequestDate = DpRequestDate.SelectedDate.Value;
                _request.Status = statusItem?.Content.ToString() ?? "Активна";

                var context = CarShowroomEntities.GetContext();
                context.Entry(_request).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();

                MessageBox.Show("Заявка успешно обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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