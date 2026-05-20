using System;
using System.Windows;

namespace CarShowroomApp
{
    public partial class EditEmployeeWindow : Window
    {
        private readonly Employee _employee;

        public EditEmployeeWindow(Employee employee)
        {
            InitializeComponent();
            _employee = employee;

            TxtFullName.Text = employee.FullName;
            TxtPosition.Text = employee.Position;
            TxtPhone.Text = employee.Phone;
            TxtEmail.Text = employee.Email;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFullName.Text) ||
                string.IsNullOrWhiteSpace(TxtPosition.Text))
            {
                MessageBox.Show("Пожалуйста, заполните обязательные поля",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _employee.FullName = TxtFullName.Text.Trim();
                _employee.Position = TxtPosition.Text.Trim();
                _employee.Phone = TxtPhone.Text.Trim();
                _employee.Email = TxtEmail.Text.Trim();

                var context = CarShowroomEntities.GetContext();
                context.Entry(_employee).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();

                MessageBox.Show("Сотрудник успешно обновлен!", "Успех",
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