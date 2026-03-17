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

namespace pract12True.Pages.Interests
{
    /// <summary>
    /// Логика взаимодействия для AddOrEditInterest.xaml
    /// </summary>
    public partial class AddOrEditInterest : Page
    {
        private InterestGroup _interest = new InterestGroup();

        private UserInterestGroupService _service = new UserInterestGroupService();

        public AddOrEditInterest(InterestGroup group = null, UserInterestGroupService service = null)
        {
            if (service != null)
                _service = service;

            if (group != null)
                _interest = group;

            InitializeComponent();

            DataContext = _interest;
        }

        private void AddOrEdit(object sender, RoutedEventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(_interest.Title))
            {
                MessageBox.Show("Введите название группы!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_interest.Id == 0) 
                {
                    _service.Add(_interest);
                }
                else 
                {
                    _service.Commit();
                }



                NavigationService.GoBack();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
