using BDLyh.Data;
using BDLyh.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDLyh.Service
{
    public class CourceStudentService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public void Add(CourceStudent courceStudent)
        {
            var _courceStundent = new CourceStudent
            {
                CourceId = courceStudent.CourceId,
                Cource = courceStudent.Cource,
                StudentId = courceStudent.StudentId,
                Student = courceStudent.Student,
                StartDate = courceStudent.StartDate,
                EndDate = courceStudent.EndDate,
            };
            _db.Add<CourceStudent>(_courceStundent);
            _db.SaveChanges();
        }
    }
}
