using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarShowroomApp
{
    public partial class AddCarWindow : Window
    {
        public AddCarWindow()
        {
            InitializeComponent();
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            var context = CarShowroomEntities.GetContext();
            CmbSupplier.ItemsSource = context.Suppliers.ToList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtBrand.Text) ||
                string.IsNullOrWhiteSpace(TxtModel.Text) ||
                string.IsNullOrWhiteSpace(TxtYear.Text) ||
                string.IsNullOrWhiteSpace(TxtPrice.Text) ||
                CmbSupplier.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, заполните обязательные поля",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtYear.Text, out int year) || year < 1900 || year > 2026)
            {
                MessageBox.Show("Некорректный год выпуска",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TxtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Некорректная цена",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var supplier = (Supplier)CmbSupplier.SelectedItem;
                var statusItem = (ComboBoxItem)CmbStatus.SelectedItem;

                var car = new Car
                {
                    Brand = TxtBrand.Text.Trim(),
                    Model = TxtModel.Text.Trim(),
                    Year = year,
                    Configuration = TxtConfiguration.Text.Trim(),
                    Price = price,
                    Status = statusItem.Content.ToString(),
                    SupplierID = supplier.SupplierID
                };

                var context = CarShowroomEntities.GetContext();
                context.Cars.Add(car);
                context.SaveChanges();

                MessageBox.Show("Автомобиль успешно добавлен!", "Успех",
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