using pract12True.classes;
using pract12True.data;
using System;
using System.Collections.Generic;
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
using pract12True.Pages.Interests;

namespace pract12True.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public UserService service { get; set; }=new ();

        public Users? user { get; set; } = null;

        public UserInterestGroupService interestService { get; set; } = new();

        public MainPage()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void Remake(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("выберите");
                return;
            }
            NavigationService.Navigate(new UsersPage(user,service));
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UsersPage(null, service));
        }

        private void Remove(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(user);
            }
        }

        private void GroupListGo(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GroupList());

        }

        private void GroupFormGo(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GroupForm());

        }

        private void InteresListBtn(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterestsList(interestService));

        }

        private void AddOrRemakeInteresBtn(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddOrEditInterest(null, interestService));

        }

        private void AddUserToInterestBtn(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя!");
                return;
            }
            NavigationService.Navigate(new AddUserToInterest(user, interestService));
        }

        private void CheckInterestsUserBtn(object sender, RoutedEventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите пользователя!");
                return;
            }
            NavigationService.Navigate(new UserInterestsList(user, interestService));
        }
    }
}
