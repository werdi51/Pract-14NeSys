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
    /// Логика взаимодействия для AddUserToInterest.xaml
    /// </summary>
    public partial class AddUserToInterest : Page
    {
        public Users User { get; set; }

        private UserInterestGroupService _service;

        public ObservableCollection<InterestGroup> InterestGroups { get; set; }
        public AddUserToInterest(Users user, UserInterestGroupService service)
        {
            InterestGroups = new ObservableCollection<InterestGroup>();

            if (service != null)
                _service = service;

            User = user ?? throw new ArgumentNullException(nameof(user));

            foreach (var interest in _service.InterestGroups)
            {
                InterestGroups.Add(interest);
            }

            InitializeComponent();

            DataContext = this;
        }

        private void AddToInterest(object sender, RoutedEventArgs e)
        {
            
            var selectedGroup = InterestsListView.SelectedItem as InterestGroup;

            if (selectedGroup == null)
            {
                MessageBox.Show("Выберите интерес");
                return;
            }

            
            DateTime startDate = StartDatePicker.SelectedDate ?? DateTime.Now;

            try
            {
                
                _service.AddUserToInterest(User, selectedGroup, startDate);

                MessageBox.Show("Интере добавлен");

                
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void BackBTN(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
