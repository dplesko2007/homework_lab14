using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace homework_lab14
{
    /// <summary>
    /// Логика взаимодействия для LoginView.xaml
    /// </summary>
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void loginName_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        public void LoginClick(object sender, RoutedEventArgs e)
        {
            var passwordEntered = PasswordBox.Password;
            string? envPw = Environment.GetEnvironmentVariable("student");
            switch (envPw)
            {
                case null:
                    MessageBox.Show("Переменная среды не найдена!");
                    break;
                case var pw when pw == passwordEntered && loginName.Text == "student":
                    MessageBox.Show("Добро пожаловать, студент!");
                    PasswordBox.Clear();
                    loginName.Clear();
                    break;
                default:
                    MessageBox.Show("Неверные данные.");
                    break;
            }
        }
    }
}
