using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OrenburgEnergoApp
{
    public partial class AdminWindow : Window
    {
        OrenburgEnergoDBEntities db = new OrenburgEnergoDBEntities();

        public AdminWindow()
        {
            InitializeComponent();
            LoadUsers();
            LoadConsumers();
        }

        private void LoadUsers()
        {
            UsersDataGrid.ItemsSource = db.Users.ToList();
        }

        private void LoadConsumers()
        {
            ConsumersDataGrid.ItemsSource = db.Consumers.ToList();
        }

        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = UsersDataGrid.SelectedItem as Users;
            if (selectedUser != null)
            {
                if (MessageBox.Show("Вы действительно хотите удалить выбранного сотрудника?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    db.Users.Remove(selectedUser);
                    db.SaveChanges();
                    LoadUsers();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника для удаления.");
            }
        }

        private void UsersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
