using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace OrenburgEnergoApp
{
    public partial class RegisterWindow : Window
    {
        private OrenburgEnergoDBEntities db = new OrenburgEnergoDBEntities();

        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text;
            string login = LoginTextBox.Text;
            string passwordHash = GetSha256Hash(PasswordBox.Password);

            var exists = db.Users.Any(u => u.Login == login);
            if (exists)
            {
                MessageBox.Show("Пользователь с таким логином уже существует.");
                return;
            }

            db.Users.Add(new Users
            {
                FullName = fullName,
                Login = login,
                PasswordHash = passwordHash,
                Role = "Employee"
            });

            db.SaveChanges();
            MessageBox.Show("Сотрудник успешно зарегистрирован.");
            this.Close();
        }

        private string GetSha256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }
}
