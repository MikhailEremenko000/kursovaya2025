using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OrenburgEnergoApp
{
    public partial class AddClientWindow : Window
    {
        private OrenburgEnergoDBEntities db = new OrenburgEnergoDBEntities();

        public AddClientWindow()
        {
            InitializeComponent();
            TariffComboBox.ItemsSource = db.Tariffs.ToList();
            TariffComboBox.DisplayMemberPath = "PricePerKWh";
        }

        private void RecalculateTotal(object sender, EventArgs e)
        {
            if (decimal.TryParse(EnergyUsedTextBox.Text, out decimal energyUsed) &&
                TariffComboBox.SelectedItem != null)
            {
                var tariff = (Tariffs)TariffComboBox.SelectedItem;
                decimal total = energyUsed * (tariff.PricePerKWh ?? 0);
                TotalAmountTextBox.Text = total.ToString("0.00");
            }
            else
            {
                TotalAmountTextBox.Text = "";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Consumers newConsumer = new Consumers
                {
                    FullName = FullNameTextBox.Text,
                    ConsumerType = ((ComboBoxItem)ConsumerTypeComboBox.SelectedItem)?.Content.ToString(),
                    INN = INNTextBox.Text,
                    Address = AddressTextBox.Text,
                    Phone = PhoneTextBox.Text
                };

                db.Consumers.Add(newConsumer);
                db.SaveChanges();

                Accounts newAccount = new Accounts
                {
                    ConsumerID = newConsumer.ConsumerID,
                    AccountNumber = AccountNumberTextBox.Text,
                    IsActive = true
                };

                db.Accounts.Add(newAccount);
                db.SaveChanges();

                Bills newBill = new Bills
                {
                    AccountID = newAccount.AccountID,
                    TariffID = ((Tariffs)TariffComboBox.SelectedItem).TariffID,
                    EnergyUsed = decimal.Parse(EnergyUsedTextBox.Text),
                    BillingMonth = BillingMonthPicker.SelectedDate ?? DateTime.Now
                };
                db.Bills.Add(newBill);
                db.SaveChanges();

                Payments newPayment = new Payments
                {
                    AccountID = newAccount.AccountID,
                    AmountPaid = decimal.Parse(PaidTextBox.Text),
                    PaymentDate = DateTime.Now
                };
                db.Payments.Add(newPayment);
                db.SaveChanges();

                MessageBox.Show("Клиент успешно добавлен!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}
