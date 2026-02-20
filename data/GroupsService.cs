using pract12True.classes;
using pract12True.data;
using pract12True.service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace pract12True.data
{
    public class GroupsService
    {
        private readonly DataBaseSinQ _db = BaseDbService.Instance.Context;
        public static ObservableCollection<Group> Groups { get; set; } = new();
        public void GetAll()
        {
            var groups = _db.groups.ToList();
            GroupsService.Groups.Clear();
            foreach (var group in groups)
                GroupsService.Groups.Add(group);
        }
        public int Commit() => _db.SaveChanges();
        public GroupsService()
        {
            GetAll();
        }
        public void Add(Group group)
        {
            var _group = new Group
            {
                Role = group.Role,
            };
            _db.Add<Group>(_group);
            Commit();
            Groups.Add(_group);
        }
        public void Remove(Group group)
        {
            _db.Remove<Group>(group);
            if (Commit() > 0)
                if (Groups.Contains(group))
                    Groups.Remove(group);
        }
        public void LoadRelation(Group group, string relation)
        {
            var entry = _db.Entry(group);
            var navigation = entry.Metadata.FindNavigation(relation)?? throw new InvalidOperationException($"Navigation '{relation}' notfound");

            if (navigation.IsCollection)
            {
                entry.Collection(relation).Load();
            }
            else
            {
                entry.Reference(relation).Load();
            }
        }
    }
}
