using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDLyh.Models
{
    public class CourceStudent : ObservableObject
    {
        private int _courceId;
        public int CourceId
        {
            get => _courceId;
            set => SetProperty(ref _courceId, value);
        }
        private Courcee _cource;
        public Courcee Cource
        {
            get => _cource;
            set => SetProperty(ref _cource, value);
        }
        private int _studentId;
        public int StudentId
        {
            get => _studentId;
            set => SetProperty(ref _studentId, value);
        }
        private Student _student;
        public Student Student
        {
            get => _student;
            set => SetProperty(ref _student, value);
        }
        private DateTime _startDate;
        public DateTime StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }
        private DateTime _endDate;
        public DateTime EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }
    }
}
