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
    /// Логика взаимодействия для InputWindow.xaml
    /// </summary>
    public partial class InputWindow : Window
    {
        private const string FilePath = "notebook.txt";

        public InputWindow()
        {
            InitializeComponent();
            LoadFileContent();
        }

        private void LoadFileContent()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    InputTextBox.Text = File.ReadAllText(FilePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки файла: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                File.WriteAllText(FilePath, InputTextBox.Text);
                MessageBox.Show("Текст успешно сохранен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения файла {ex.Message}", "Успех", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
