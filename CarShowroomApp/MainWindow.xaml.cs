using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarShowroomApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var context = CarShowroomEntities.GetContext();

            // Теперь эти свойства СУЩЕСТВУЮТ, так как мы пересоздали модель
            DataGridClients.ItemsSource = context.Clients.ToList();
            DataGridCars.ItemsSource = context.Cars.ToList();
            DataGridEmployees.ItemsSource = context.Employees.ToList();
            DataGridSuppliers.ItemsSource = context.Suppliers.ToList();
            DataGridRequests.ItemsSource = context.Requests.ToList();
            DataGridContracts.ItemsSource = context.Contracts.ToList();
            DataGridPayments.ItemsSource = context.Payments.ToList();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            MessageBox.Show("Данные обновлены!", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        #region Client Operations

        private void BtnAddClient_Click(object sender, RoutedEventArgs e)
        {
            new AddClientWindow().ShowDialog();
            LoadData();
        }

        private void BtnEditClient_Click(object sender, RoutedEventArgs e)
        {
            var client = (Client)((Button)e.Source).Tag;
            new EditClientWindow(client).ShowDialog();
            LoadData();
        }

        private void BtnDeleteClient_Click(object sender, RoutedEventArgs e)
        {
            var client = (Client)((Button)e.Source).Tag;

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить клиента {client.FullName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = CarShowroomEntities.GetContext();
                    context.Clients.Remove(client);
                    context.SaveChanges();

                    MessageBox.Show("Клиент успешно удален!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

        #region Car Operations

        // === АВТОМОБИЛИ ===
        private void BtnAddCar_Click(object sender, RoutedEventArgs e)
        {
            new AddCarWindow().ShowDialog();
            LoadData();
        }

        private void BtnEditCar_Click(object sender, RoutedEventArgs e)
        {
            var car = (Car)((Button)e.Source).Tag;
            new EditCarWindow(car).ShowDialog();
            LoadData();
        }

        private void BtnDeleteCar_Click(object sender, RoutedEventArgs e)
        {
            var car = (Car)((Button)e.Source).Tag;
            if (MessageBox.Show($"Удалить автомобиль {car.Brand} {car.Model}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    var context = CarShowroomEntities.GetContext();
                    context.Cars.Remove(car);
                    context.SaveChanges();
                    MessageBox.Show("Автомобиль удалён!", "Успех");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}\nВозможно, автомобиль используется в заявках или договорах.", "Ошибка");
                }
            }
        }


        #endregion

        #region Employee Operations

        private void BtnAddEmployee_Click(object sender, RoutedEventArgs e)
        {
            new AddEmployeeWindow().ShowDialog();
            LoadData();
        }

        private void BtnEditEmployee_Click(object sender, RoutedEventArgs e)
        {
            var emp = (Employee)((Button)e.Source).Tag;
            new EditEmployeeWindow(emp).ShowDialog();
            LoadData();
        }

        private void BtnDeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            var emp = (Employee)((Button)e.Source).Tag;
            if (MessageBox.Show($"Удалить сотрудника {emp.FullName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    var context = CarShowroomEntities.GetContext();
                    context.Employees.Remove(emp);
                    context.SaveChanges();
                    MessageBox.Show("Сотрудник удалён!", "Успех");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка");
                }
            }
        }

        #endregion

        #region Supplier Operations

        // Метод для кнопки "Добавить поставщика"
        private void BtnAddSupplier_Click(object sender, RoutedEventArgs e)
        {
            new AddSupplierWindow().ShowDialog();
            LoadData();
        }

        // Метод для кнопки "Изменить поставщика" (карандаш в таблице)
        private void BtnEditSupplier_Click(object sender, RoutedEventArgs e)
        {
            var supplier = (Supplier)((Button)e.Source).Tag;
            new EditSupplierWindow(supplier).ShowDialog();
            LoadData();
        }

        // Метод для кнопки "Удалить поставщика" (корзина в таблице)
        private void BtnDeleteSupplier_Click(object sender, RoutedEventArgs e)
        {
            var supplier = (Supplier)((Button)e.Source).Tag;
            if (MessageBox.Show($"Удалить поставщика {supplier.CompanyName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var context = CarShowroomEntities.GetContext();
                context.Suppliers.Remove(supplier);
                context.SaveChanges();
                LoadData();
            }
        }

        #endregion

        #region Request Operations

        private void BtnAddRequest_Click(object sender, RoutedEventArgs e)
        {
            new AddRequestWindow().ShowDialog();
            LoadData();
        }

        private void BtnEditRequest_Click(object sender, RoutedEventArgs e)
        {
            var request = (Request)((Button)e.Source).Tag;
            new EditRequestWindow(request).ShowDialog();
            LoadData();
        }

        private void BtnDeleteRequest_Click(object sender, RoutedEventArgs e)
        {
            var request = (Request)((Button)e.Source).Tag;

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить заявку №{request.RequestID}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = CarShowroomEntities.GetContext();
                    context.Requests.Remove(request);
                    context.SaveChanges();

                    MessageBox.Show("Заявка успешно удалена!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

        #region Contract Operations

        private void BtnAddContract_Click(object sender, RoutedEventArgs e)
        {
            new AddContractWindow().ShowDialog();
            LoadData();
        }

        private void BtnEditContract_Click(object sender, RoutedEventArgs e)
        {
            var contract = (Contract)((Button)e.Source).Tag;
            new EditContractWindow(contract).ShowDialog();
            LoadData();
        }

        private void BtnDeleteContract_Click(object sender, RoutedEventArgs e)
        {
            var contract = (Contract)((Button)e.Source).Tag;

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить договор №{contract.ContractNumber}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = CarShowroomEntities.GetContext();
                    context.Contracts.Remove(contract);
                    context.SaveChanges();

                    MessageBox.Show("Договор успешно удален!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

        #region Payment Operations

        private void BtnAddPayment_Click(object sender, RoutedEventArgs e)
        {
            new AddPaymentWindow().ShowDialog();
            LoadData();
        }

        private void BtnEditPayment_Click(object sender, RoutedEventArgs e)
        {
            var payment = (Payment)((Button)e.Source).Tag;
            new EditPaymentWindow(payment).ShowDialog();
            LoadData();
        }

        private void BtnDeletePayment_Click(object sender, RoutedEventArgs e)
        {
            var payment = (Payment)((Button)e.Source).Tag;

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить платеж №{payment.PaymentID}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = CarShowroomEntities.GetContext();
                    context.Payments.Remove(payment);
                    context.SaveChanges();

                    MessageBox.Show("Платеж успешно удален!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion
    }
}