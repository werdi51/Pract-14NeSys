using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pract12.classes
{
    public class Cource : ObservableObject
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        private int _title;
        public int Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }
        private ObservableCollection<CourceStudent> _courceStudents;
        public ObservableCollection<CourceStudent> CourceStudents
        {
            get => _courceStudents;
            set => SetProperty(ref _courceStudents, value);
        }

    }
}
