using OfficeOpenXml;
using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace OrenburgEnergoApp
{
    public partial class MainWindow : Window
    {
        private OrenburgEnergoDBEntities db = new OrenburgEnergoDBEntities();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var consumers = from c in db.Consumers
                            join a in db.Accounts on c.ConsumerID equals a.ConsumerID
                            select new
                            {
                                c.FullName,
                                c.INN,
                                c.ConsumerType,
                                c.Address,
                                c.Phone,
                                a.AccountNumber,
                                a.IsActive,
                                c.ConsumerID // нужно для удаления
                            };
            ConsumersDataGrid.ItemsSource = consumers.ToList();
        }

        private void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            string filter = FilterTextBox.Text.ToLower();
            if (string.IsNullOrWhiteSpace(filter)) return;

            var selected = (FilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            var consumers = from c in db.Consumers
                            join a in db.Accounts on c.ConsumerID equals a.ConsumerID
                            select new
                            {
                                c.FullName,
                                c.INN,
                                c.ConsumerType,
                                c.Address,
                                c.Phone,
                                a.AccountNumber,
                                a.IsActive,
                                c.ConsumerID
                            };

            if (selected == "По ФИО")
            {
                consumers = consumers.Where(x => x.FullName.ToLower().Contains(filter));
            }
            else if (selected == "По лицевому счёту")
            {
                consumers = consumers.Where(x => x.AccountNumber.ToLower().Contains(filter));
            }

            ConsumersDataGrid.ItemsSource = consumers.ToList();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            FilterTextBox.Text = "";
            FilterComboBox.SelectedIndex = -1;
            LoadData();
        }

        private void AddClientButton_Click(object sender, RoutedEventArgs e)
        {
            AddClientWindow addClientWindow = new AddClientWindow();
            addClientWindow.ShowDialog();
            LoadData();
        }

        private void DeleteClientButton_Click(object sender, RoutedEventArgs e)
        {
            if (ConsumersDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите клиента для удаления.");
                return;
            }

            if (db.Consumers.Count() <= 1)
            {
                MessageBox.Show("Нельзя удалить последнего клиента в системе!");
                return;
            }

            dynamic selected = ConsumersDataGrid.SelectedItem;
            int consumerId = selected.ConsumerID;

            var consumer = db.Consumers.FirstOrDefault(c => c.ConsumerID == consumerId);
            if (consumer != null)
            {
                var result = MessageBox.Show(
                    $"Вы действительно хотите удалить клиента: {consumer.FullName}?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result != MessageBoxResult.Yes)
                    return;

                var accounts = db.Accounts.Where(a => a.ConsumerID == consumerId).ToList();
                foreach (var acc in accounts)
                {
                    var bills = db.Bills.Where(b => b.AccountID == acc.AccountID).ToList();
                    db.Bills.RemoveRange(bills);

                    var payments = db.Payments.Where(p => p.AccountID == acc.AccountID).ToList();
                    db.Payments.RemoveRange(payments);

                    db.Accounts.Remove(acc);
                }

                db.Consumers.Remove(consumer);
                db.SaveChanges();
                MessageBox.Show("Клиент успешно удалён.");
                LoadData();
            }
        }

        private void Button_Click(string connectionString, string tableName, string outputPath)
        {
            try
            {
                // Установка лицензии EPPlus (для некоммерческого использования)
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Получение данных из таблицы
                    string query = $"SELECT * FROM {tableName}";
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        // Создание Excel пакета
                        using (var package = new ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add(tableName);

                            // Заголовки столбцов
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                worksheet.Cells[1, i + 1].Value = reader.GetName(i);
                            }

                            // Данные
                            int row = 2;
                            while (reader.Read())
                            {
                                for (int col = 0; col < reader.FieldCount; col++)
                                {
                                    worksheet.Cells[row, col + 1].Value = reader[col]?.ToString() ?? "";
                                }
                                row++;
                            }

                            // Сохранение файла
                            package.SaveAs(new System.IO.FileInfo(outputPath));
                        }
                    }
                }

                Console.WriteLine($"Таблица '{tableName}' успешно экспортирована в '{outputPath}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
