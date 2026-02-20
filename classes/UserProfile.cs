using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract12True.classes
{
    public class UserProfile : ObservableObject
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id,value);
        }

        private string? _avatarUrl;
        public string? AvatarUrl
        {
            get => _avatarUrl;
            set=> SetProperty(ref _avatarUrl,value);
        }

        private long? _phone;
        public long? Phone
        {
            get=>_phone;
            set=> SetProperty(ref _phone,value);
        }
        private DateTime? _birthdate;
        public DateTime? Birthdate
        {
            get => _birthdate;
            set=> SetProperty(ref _birthdate,value);
        }
        private string? _bio;
        public string? Bio
        {
            get => _bio;
            set=> SetProperty(ref _bio,value);
        }
        private int _userId;
        public int UserId
        {
            get=>_userId;
            set=> SetProperty(ref _userId,value);
        }

        private Users _user;
        public Users User
        {
            get=> _user;
            set=> SetProperty(ref _user,value);
        }
    }
}
