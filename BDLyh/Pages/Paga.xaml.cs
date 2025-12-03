using BDLyh.Models;
using BDLyh.Pages;
using BDLyh.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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

namespace BDLyh
{
    /// <summary>
    /// Логика взаимодействия для Paga.xaml
    /// </summary>
    public partial class Paga : Page, INotifyPropertyChanged
    {
        public StudentService service { get; set; } = new();

        private Student? _student;
        public Student? Student
        {
            get => _student;
            set
            {
                if (_student == value) return;
                _student = value;

                if (_student != null)
                {
                    // Получаем курсы студента из сервиса
                    var courses = service.GetCourceStudentsForStudent(_student.Id);

                    // НЕ заменяем коллекцию, а очищаем и добавляем новые элементы
                    if (_student.CourceStudents == null)
                        _student.CourceStudents = new ObservableCollection<CourceStudent>();
                    else
                        _student.CourceStudents.Clear();

                    foreach (var cs in courses)
                        _student.CourceStudents.Add(cs);
                }

                // Обязательно уведомляем об изменении Student
                OnPropertyChanged(nameof(Student));
            }
        }

        private void go_form(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new StudentFormPage());
        }
        public void Edit(object sender, EventArgs e)
        {
            if (Student == null)
            {
                MessageBox.Show("Выберите элемент из списка!");
                return;
            }
            NavigationService.Navigate(new StudentFormPage(Student));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Student == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(Student);
                Student = null;
            }
        }

        private void go_Group(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GroupList());
        }

        private void go_Cource(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Cource());
        }

        private void go_Zapis(object sender, RoutedEventArgs e)
        {
            if (Student == null)
            {
                MessageBox.Show("Выберите студента из списка!");
                return;
            }
            NavigationService.Navigate(new StudentCource(Student));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

}

