using System;
using System.Windows;

namespace CarShowroomApp
{
    public partial class AddEmployeeWindow : Window
    {
        public AddEmployeeWindow()
        {
            InitializeComponent();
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
                var employee = new Employee
                {
                    FullName = TxtFullName.Text.Trim(),
                    Position = TxtPosition.Text.Trim(),
                    Phone = TxtPhone.Text.Trim(),
                    Email = TxtEmail.Text.Trim()
                };

                var context = CarShowroomEntities.GetContext();
                context.Employees.Add(employee);
                context.SaveChanges();

                MessageBox.Show("Сотрудник успешно добавлен!", "Успех",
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