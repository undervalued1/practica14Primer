using BDLyh.Data;
using BDLyh.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDLyh.Service
{
    public class CourceService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<Courcee> Cources { get; set; } = new();
        public int Commit() => _db.SaveChanges();
        public void Add(Courcee cource)
        {
            var _cource = new Courcee
            {
                Id = cource.Id,
                Title = cource.Title,
            };
            _db.Add<Courcee>(_cource);
            Commit();
            Cources.Add(_cource);
        }
        public void GetAll()
        {
            var cources = _db.Courses.ToList();
            Cources.Clear();
            foreach (var cource in cources)
            {
                Cources.Add(cource);
            }
        }
        public CourceService()
        {
            GetAll();
        }
        public void Remove(Courcee cource)
        {
            _db.Remove<Courcee>(cource);
            if (Commit() > 0)
                if (Cources.Contains(cource))
                    Cources.Remove(cource);
        }
    }
}
