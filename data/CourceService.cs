using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Pract12.classes;
using Pract12.Service;

namespace Pract12.data
{
    public class CourceService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<Cource> Cources { get; set; } = new();
        public int Commit() => _db.SaveChanges();
        public void Add(Cource cource)
        {
            var _cource = new Cource
            {
                Id = cource.Id,
                Title = cource.Title,
            };
            _db.Add<Cource>(_cource);
            Commit();
            Cources.Add(_cource);
        }
        public void GetAll()
        {
            var cources = _db.Courses.Include(c=>c.CourceStudents).ThenInclude(cs=>cs.Student).ToList();
            Cources.Clear();
            foreach (var cource in cources)
            {
                Cources.Add(cource);
            }
        }
        CourceService()
        {
            GetAll();
        }
        public void Remove(Cource cource)
        {
            _db.Remove<Cource>(cource);
            if (Commit() > 0)
                if (Cources.Contains(cource))
                    Cources.Remove(cource);
        }
    }
}
