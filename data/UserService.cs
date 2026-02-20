using Microsoft.EntityFrameworkCore;
using pract12True.classes;
using pract12True.service;
using pract12True.Validation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract12True.data
{
    public class UserService
    {
        private readonly DataBaseSinQ _db = BaseDbService.Instance.Context;

        public ObservableCollection<Users> User { get; set; } = new ObservableCollection<Users>();

        public UserService()
        {
            GetAll();
        }

        public void Add(Users SomeUser)
        {
            var _user = new Users()
            {
                Login = SomeUser.Login,
                Name = SomeUser.Name,
                Email = SomeUser.Email,
                Password = SomeUser.Password,
                CreatedAt = DateTime.Now,
                UserProfile = SomeUser.UserProfile,
                GroupId = SomeUser.GroupId,
                Group = SomeUser.Group,
            };
            _db.Add<Users>(_user);
            Commit();
            User.Add(_user);

        }
        public int Commit() => _db.SaveChanges();

        public void GetAll()
        {
            var users = _db.userss.Include(s=>s.UserProfile).Include(s=>s.Group).ToList();
            User.Clear();
            foreach (var user in users)
            {
                User.Add(user);
            }
        }
        public void Remove(Users deleted)
        {
            _db.Remove<Users>(deleted);
            if (Commit() > 0)
                if (User.Contains(deleted))
                    User.Remove(deleted);
        }
        public bool CheckLoginUnique(string login, int? excludeId = null)
        {
            var loginLower = login.ToLower();
            var query = _db.userss.Where(u => u.Login.ToLower() == loginLower);

            if (excludeId.HasValue)
            {
                query = query.Where(u => u.Id != excludeId.Value);
            }

            return !query.Any();
        }

        public bool CheckEmailUnique(string email, int? excludeId = null)
        {
            var emailLower = email.ToLower();
            var query = _db.userss.Where(u => u.Email.ToLower() == emailLower);

            if (excludeId.HasValue)
            {
                query = query.Where(u => u.Id != excludeId.Value);
            }

            return !query.Any();
        }
        // Метод для загрузки данных в ValidationData
        public void LoadValidationData()
        {
            // Очищаем старые данные
            ValidationData.AllLogins.Clear();
            ValidationData.AllEmails.Clear();

            // Загружаем все логины и email из базы
            var allUsers = _db.userss.ToList();
                
            foreach (var user in allUsers)
            {
                ValidationData.AllLogins.Add(user.Login);
                ValidationData.AllEmails.Add(user.Email);
            }

        }
    }

}
