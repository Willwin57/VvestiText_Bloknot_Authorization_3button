using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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


namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string FilePath = "notebook.txt";
        private string lastKnownContent = "";

        public MainWindow()
        {
            InitializeComponent();
            UpdateLastKnownContent();
        }

        private void UpdateLastKnownContent()
        {
            if (File.Exists(FilePath))
            {
                lastKnownContent = File.ReadAllText(FilePath);
            }
        }

        private void InputTextButton_Click(object sender, RoutedEventArgs e)
        {
            InputWindow inputWindow = new InputWindow();
            inputWindow.ShowDialog();
            UpdateLastKnownContent();
        }

        private void CheckChangesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    StatusTextBlock.Text = "Файл не существует";
                    return;
                }

                Process.Start("notepad.exe", FilePath);

                string currentContent = File.ReadAllText(FilePath);
                if (currentContent != lastKnownContent)
                {
                    StatusTextBlock.Text = "Изменения были внесены";
                    lastKnownContent = currentContent;
                }
                else
                {
                    StatusTextBlock.Text = "Изменений не обнаружено";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия или проверки файла {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AuthorizeButton_Click(object sender, RoutedEventArgs e)
        {
            AuthWindow authWindow = new AuthWindow();
            authWindow.ShowDialog();
        }
    }

}
