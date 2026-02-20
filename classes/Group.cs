using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract12True.classes
{
    public class Group : ObservableObject
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id,value);
        }
        private string _role;
        public string Role
        {
            get => _role;
            set => SetProperty(ref _role, value);
        }

        private ObservableCollection<Users> _users;
        public ObservableCollection<Users> Users
        {
            get => _users;
            set=> SetProperty(ref _users, value);
        }
    }
}
