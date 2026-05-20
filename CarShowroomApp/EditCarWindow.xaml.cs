using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarShowroomApp
{
    public partial class EditCarWindow : Window
    {
        private readonly Car _car;

        public EditCarWindow(Car car)
        {
            InitializeComponent();
            _car = car;
            LoadSuppliers();
            FillFields();
        }

        private void LoadSuppliers()
        {
            var context = CarShowroomEntities.GetContext();
            CmbSupplier.ItemsSource = context.Suppliers.ToList();
        }

        private void FillFields()
        {
            TxtBrand.Text = _car.Brand;
            TxtModel.Text = _car.Model;
            TxtYear.Text = _car.Year.ToString();
            TxtConfiguration.Text = _car.Configuration;
            TxtPrice.Text = _car.Price.ToString();

            // Установка статуса
            foreach (ComboBoxItem item in CmbStatus.Items)
            {
                if (item.Content.ToString() == _car.Status)
                {
                    CmbStatus.SelectedItem = item;
                    break;
                }
            }

            // Установка поставщика
            var context = CarShowroomEntities.GetContext();
            var supplier = context.Suppliers.FirstOrDefault(s => s.SupplierID == _car.SupplierID);
            if (supplier != null)
                CmbSupplier.SelectedItem = supplier;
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

                _car.Brand = TxtBrand.Text.Trim();
                _car.Model = TxtModel.Text.Trim();
                _car.Year = year;
                _car.Configuration = TxtConfiguration.Text.Trim();
                _car.Price = price;
                _car.Status = statusItem.Content.ToString();
                _car.SupplierID = supplier.SupplierID;

                var context = CarShowroomEntities.GetContext();
                context.Entry(_car).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();

                MessageBox.Show("Автомобиль успешно обновлен!", "Успех",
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