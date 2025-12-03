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
    /// Логика взаимодействия для Cource.xaml
    /// </summary>
    public partial class Cource : Page
    {
        private CourceService _service = new();
        public Courcee? selectedCource { get; set; } = null;
        public Cource()
        {
            InitializeComponent();
            DataContext = _service;
            _service.GetAll();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCource == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _service.Remove(selectedCource);
                selectedCource = null;
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddCource());
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
