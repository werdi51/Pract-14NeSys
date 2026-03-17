using pract12True.classes;
using pract12True.data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace pract12True.Pages.Interests
{
    /// <summary>
    /// Логика взаимодействия для UserInterestsList.xaml
    /// </summary>
    public partial class UserInterestsList : Page
    {
        public Users User { get; set; }

        public ObservableCollection<UserInterestGroup> UserInterests { get; set; } = new();

        private UserInterestGroupService _service;
        public UserInterestsList(Users user, UserInterestGroupService service)
        {
            if (service != null)
                _service = service;

            User = user ?? throw new ArgumentNullException(nameof(user));
            
            LoadUserInterests();

            InitializeComponent();

            DataContext = this;

        }
        private void LoadUserInterests()
        {
            UserInterests.Clear();
            var links = _service.GetUserInterestLinks(User.Id);
            foreach (var link in links)
            {
                UserInterests.Add(link);
            }
        }

        private void BackBTN(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
