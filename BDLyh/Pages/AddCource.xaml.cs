using BDLyh.Models;
using BDLyh.Service;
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

namespace BDLyh.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddCource.xaml
    /// </summary>
    public partial class AddCource : Page
    {
        private Courcee _cource = new();
        private CourceService _service = new();
        bool IsEdit = false;
        public AddCource(Courcee? cource = null)
        {
            InitializeComponent();
            if (cource != null)
            {
                _cource = cource;
                IsEdit = true;
            }
            DataContext = _cource;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_cource.Title))
            {
                MessageBox.Show("Введите название курса!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (IsEdit)
                {
                    _service.Commit();
                    MessageBox.Show("Курс успешно обновлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                { 
                    _service.Add(_cource);
                    MessageBox.Show("Курс успешно добавлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
