using System;
using System.Windows;
using System.Windows.Controls;

namespace CarShowroomApp
{
    public partial class EditSupplierWindow : Window
    {
        private readonly Supplier _supplier;

        public EditSupplierWindow(Supplier supplier)
        {
            InitializeComponent();
            _supplier = supplier;
            FillFields();
        }

        private void FillFields()
        {
            TxtCompanyName.Text = _supplier.CompanyName;
            TxtContactPerson.Text = _supplier.ContactPerson;
            TxtPhone.Text = _supplier.Phone;

            foreach (ComboBoxItem item in CmbPartnerType.Items)
            {
                if (item.Content.ToString() == _supplier.PartnerType)
                {
                    CmbPartnerType.SelectedItem = item;
                    break;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCompanyName.Text) || string.IsNullOrWhiteSpace(TxtPhone.Text))
            {
                MessageBox.Show("Пожалуйста, заполните обязательные поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var partnerTypeItem = (ComboBoxItem)CmbPartnerType.SelectedItem;

                _supplier.CompanyName = TxtCompanyName.Text.Trim();
                _supplier.ContactPerson = TxtContactPerson.Text.Trim();
                _supplier.Phone = TxtPhone.Text.Trim();
                _supplier.PartnerType = partnerTypeItem?.Content.ToString() ?? "Официальный дилер";

                var context = CarShowroomEntities.GetContext();
                context.Entry(_supplier).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();

                MessageBox.Show("Поставщик успешно обновлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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