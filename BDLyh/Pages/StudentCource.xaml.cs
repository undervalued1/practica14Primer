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
    /// Логика взаимодействия для StudentCource.xaml
    /// </summary>
    public partial class StudentCource : Page
    {
        private CourceStudentService _service = new();
        private CourceService _courceService = new();
        private Student _student;
        public Student Student { get; set; }

        public List<Courcee> Courc { get; set; }
        public Courcee SelectedCource { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public StudentCource(Student student)
        {
            InitializeComponent();
            Student = student;
            _student = student;

            _courceService.GetAll();
           Courc = _courceService.Cources.ToList();

            StartDate = DateTime.Today;

            DataContext = this;
        }

       
        private void save(object sender, RoutedEventArgs e)
        {
            if (SelectedCource == null)
            {
                MessageBox.Show("Выберите курс из списка!");
                return;
            }

            if (StartDate == null)
            {
                MessageBox.Show("Выберите дату начала!");
                return;
            }

            try
            {
                var courceStudent = new CourceStudent
                {
                    CourceId = SelectedCource.Id,
                    Cource = SelectedCource,
                    StudentId = _student.Id,
                    Student = _student,
                    StartDate = StartDate.Value, // DateTime напрямую
                    EndDate = EndDate ?? StartDate.Value.AddYears(1) // DateTime напрямую
                };

                _service.Add(courceStudent);

                MessageBox.Show("Студент успешно записан на курс!");
                back(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
