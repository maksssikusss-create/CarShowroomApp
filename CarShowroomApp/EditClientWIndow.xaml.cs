using System;
using System.Windows;

namespace CarShowroomApp
{
    public partial class EditClientWindow : Window
    {
        private readonly Client _client;

        public EditClientWindow(Client client)
        {
            InitializeComponent();
            _client = client;

            TxtFullName.Text = client.FullName;
            TxtPhone.Text = client.Phone;
            TxtEmail.Text = client.Email;
            TxtPassport.Text = client.Passport;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFullName.Text) ||
                string.IsNullOrWhiteSpace(TxtPhone.Text))
            {
                MessageBox.Show("Пожалуйста, заполните обязательные поля",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _client.FullName = TxtFullName.Text.Trim();
                _client.Phone = TxtPhone.Text.Trim();
                _client.Email = TxtEmail.Text.Trim();
                _client.Passport = TxtPassport.Text.Trim();

                var context = CarShowroomEntities.GetContext();
                context.Entry(_client).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();

                MessageBox.Show("Данные клиента успешно обновлены!", "Успех",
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