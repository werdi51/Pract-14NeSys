using Microsoft.Win32;
using pract12True.classes;
using pract12True.data;
using pract12True.Validation;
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

namespace pract12True.Pages
{
    /// <summary>
    /// Логика взаимодействия для UsersPage.xaml
    /// </summary>
    public partial class UsersPage : Page
    {
        private UserService service = new();

        public Users _user = new Users();
        bool isEdit = false;

        public UsersPage(Users? _editUser=null, UserService? userService = null)
        {
            InitializeComponent();

            if (userService != null)
                service = userService;

            service.LoadValidationData();

            if (_editUser != null)
            {
                _user = _editUser;
                isEdit = true;

                ValidationData.CurrentUserLogin = _user.Login;
                ValidationData.CurrentUserEmail = _user.Email;

            }
            else
            {
                ValidationData.CurrentUserLogin = null;
                ValidationData.CurrentUserEmail = null;
            }
            if (_user.UserProfile == null)
            {
                _user.UserProfile = new UserProfile();
            }
                DataContext = _user;
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            LoginTextBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            NameTextBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            //EmailTextBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            //PasswordTextBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            EmailTextBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            PasswordTextBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();

            bool error = false;

            if (System.Windows.Controls.Validation.GetHasError(LoginTextBox) ||
                System.Windows.Controls.Validation.GetHasError(NameTextBox) ||
                System.Windows.Controls.Validation.GetHasError(EmailTextBox) ||
                System.Windows.Controls.Validation.GetHasError(PasswordTextBox))
            {
                error = true;
            }


            if (error)
            {
                MessageBox.Show("Исправьте ошибки");
                return;
            }

            if (_user.UserProfile.AvatarUrl==null)
            {
                _user.UserProfile.AvatarUrl = "C:\\Users\\anton\\Desktop\\pract12True\\Images\\noimage.png";
            }

            if (isEdit)
                service.Commit();
            else
                service.Add(_user);

            NavigationService.GoBack();
        }


        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Choser(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();

            dialog.Title = "выерите фотку";

            if (dialog.ShowDialog() == true)
            {
                _user.UserProfile.AvatarUrl = dialog.FileName;
            }
            //else
            //{
            //    _user.UserProfile.AvatarUrl = "C:\\Users\\anton\\Desktop\\pract12True\\Images\\noimage.png";
            //}
        }
    }
}
