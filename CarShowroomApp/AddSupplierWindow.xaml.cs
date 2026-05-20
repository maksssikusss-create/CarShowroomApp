using System;
using System.Windows;
using System.Windows.Controls;

namespace CarShowroomApp
{
    public partial class AddSupplierWindow : Window
    {
        public AddSupplierWindow()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCompanyName.Text) ||
                string.IsNullOrWhiteSpace(TxtPhone.Text))
            {
                MessageBox.Show("Пожалуйста, заполните обязательные поля",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var partnerTypeItem = (ComboBoxItem)CmbPartnerType.SelectedItem;

                var supplier = new Supplier
                {
                    CompanyName = TxtCompanyName.Text.Trim(),
                    ContactPerson = TxtContactPerson.Text.Trim(),
                    Phone = TxtPhone.Text.Trim(),
                    PartnerType = partnerTypeItem?.Content.ToString() ?? "Официальный дилер"
                };

                var context = CarShowroomEntities.GetContext();
                context.Suppliers.Add(supplier);
                context.SaveChanges();

                MessageBox.Show("Поставщик успешно добавлен!", "Успех",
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