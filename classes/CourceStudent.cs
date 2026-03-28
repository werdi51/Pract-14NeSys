using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pract12.classes
{
    public class CourceStudent : ObservableObject
    {
        private int _courceId;
        public int CourceId
        {
            get => _courceId;
            set => SetProperty(ref _courceId, value);
        }
        private Cource _cource;
        public Cource Cource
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
        private DateOnly _startDate;
        public DateOnly StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }
        private DateOnly _endDate;
        public DateOnly EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }
    }
}
