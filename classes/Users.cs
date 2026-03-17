using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract12True.classes
{
    public class Users:ObservableObject
    {

        private int _id;
        private string _login;
        private string _name;
        private string _email;
        private string _password;
        private DateTime _createdAt;




        public int Id
        {
            get=>_id; set =>SetProperty(ref _id,value);
        }
        public string Login
        {
            get => _login; set => SetProperty(ref _login, value);

        }
        public string Name
        {
            get => _name; set => SetProperty(ref _name, value);

        }
        public string Email
        {
            get => _email; set => SetProperty(ref _email, value);

        }
        public string Password
        {
            get => _password; set => SetProperty(ref _password, value);

        }
        public DateTime CreatedAt
        {
            get => _createdAt; set => SetProperty(ref _createdAt, value);

        }

        private UserProfile _userProfile;

        public UserProfile UserProfile
        {
            get => _userProfile;
            set => SetProperty(ref _userProfile, value);
        }

        private int _groupId;
        public int GroupId
        {
            get => _groupId;
            set=>SetProperty(ref _groupId, value);
        }
        private Group _group;
        public Group Group
        {
            get => _group;
            set=> SetProperty(ref _group, value);
        }

        private ObservableCollection<UserInterestGroup> _userInterestGroups;
        public ObservableCollection<UserInterestGroup> UserInterestGroups
        {
            get => _userInterestGroups;
            set => SetProperty(ref _userInterestGroups, value);
        }

    }
}
