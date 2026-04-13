using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        private const string FilePath = "notebook.txt";

        public AuthWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    MessageBox.Show("Файл не существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string[] lines = File.ReadAllLines(FilePath);
                string login = LoginTextBox.Text;
                string password = PasswordTextBox.Password;

                bool loginFound = false;
                bool passwordCorrect = false;

                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == login)
                    {
                        loginFound = true;
                        if (i + 1 < lines.Length && lines[i + 1].Trim() == password)
                        {
                            passwordCorrect = true;
                        }
                        break;
                    }
                }

                if (loginFound && passwordCorrect)
                {
                    MessageBox.Show("Авторизация прошла успешно", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин и пароль", "Успех", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при авторизации {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
