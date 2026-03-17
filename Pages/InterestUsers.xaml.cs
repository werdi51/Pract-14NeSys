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

namespace pract12True.Pages
{
    /// <summary>
    /// Логика взаимодействия для InterestUsers.xaml
    /// </summary>
    public partial class InterestUsers : Page
    {
        public InterestGroup CurrentInterest { get; set; }

        public ObservableCollection<UserInterestGroup> Subscribers { get; set; } = new();

        private UserInterestGroupService _service;

        public InterestUsers(InterestGroup group, UserInterestGroupService service)
        {
            CurrentInterest = group ?? throw new ArgumentNullException(nameof(group));
            _service = service ?? throw new ArgumentNullException(nameof(service));

            LoadSubscribers();

            InitializeComponent();
            DataContext = this;
        }

        private void LoadSubscribers()
        {
            Subscribers.Clear();
            var subscribers = _service.GetSubscribersByGroup(CurrentInterest.Id);
            foreach (var sub in subscribers)
            {
                Subscribers.Add(sub);
            }
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var subscription = button?.DataContext as UserInterestGroup;
            if (subscription == null) return;

            subscription.IsModerator = !subscription.IsModerator;

            try
            {
                _service.Commit();

                // LoadSubscribers(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка  {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                subscription.IsModerator = !subscription.IsModerator;
            }
        }
    }
}
