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
    /// Логика взаимодействия для InterestsList.xaml
    /// </summary>
    public partial class InterestsList : Page
    {
        public UserInterestGroupService service { get; set; }
        public InterestGroup? SelectedInterest { get; set; } = null;

        public InterestsList(UserInterestGroupService service)
        {
            if (service != null)
                this.service = service;
            InitializeComponent();
            DataContext = this;

            //MessageBox.Show($"Количество элементов в InterestGroups: {service.InterestGroups.Count}");
            //foreach (var item in service.InterestGroups)
            //{
            //    MessageBox.Show($"ID: {item.Id}, Title: {item.Title}");
            //}
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddOrEditInterest(null, service));
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            if (SelectedInterest == null)
            {
                MessageBox.Show("Выберите интерес для удаления!", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить интерес '{SelectedInterest.Title}'?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                service.Remove(SelectedInterest);
            }
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddOrEditInterest(SelectedInterest, service));
        }

        private void Look(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterestUsers(SelectedInterest, service));
        }
    }
}
