using BDLyh.Data;
using BDLyh.Models;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDLyh.Service
{
    public class StudentService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<Student> Students { get; set; } = new();
        public StudentService()
        {
            if (!_db.Groups.Any())
            {
                _db.Groups.Add(new Group { Title = "Пр-42" });
                _db.SaveChanges();
            }
            GetAll();
        }
        public ObservableCollection<CourceStudent> GetCourceStudentsForStudent(int studentId)
        {
            var courses = _db.CourcesStudents
                             .Include(cs => cs.Cource)
                             .Where(cs => cs.StudentId == studentId)
                             .ToList();
            return new ObservableCollection<CourceStudent>(courses);
        }
        public void Add(Student student)
        {
            var _student = new Student
            {
                FirstName = student.FirstName,
                lastName = student.lastName,
                MiddleName = student.MiddleName,
                Birthday = student.Birthday,
                Passport = student.Passport,
                GroupId = student.GroupId,
                Group = student.Group
            };
            _db.Add(_student);
            Commit();
            Students.Add(_student);
        }
        public int Commit() => _db.SaveChanges();
        public void GetAll()
        {
            var students = _db.Students
                .Include(s => s.Passport)
                 .Include(s => s.Group)
                  .Include(s => s.CourceStudents)
            .ThenInclude(cs => cs.Cource)
                .ToList();
            Students.Clear();
            foreach (var student in students)
            {
                Students.Add(student);
            }
        }
        public void Remove(Student student)
        {
            _db.Remove(student);
            if (Commit() > 0)
                if (Students.Contains(student))
                    Students.Remove(student);
        }
    }
}
