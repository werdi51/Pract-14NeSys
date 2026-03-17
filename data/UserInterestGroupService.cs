using Microsoft.EntityFrameworkCore;
using pract12True.classes;
using pract12True.service;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract12True.data
{
    public class UserInterestGroupService
    {
        private readonly DataBaseSinQ _db = BaseDbService.Instance.Context;

        public ObservableCollection<InterestGroup> InterestGroups { get; set; } = new();

        public int Commit() => _db.SaveChanges();

        public void Add(InterestGroup interest)
        {
            var _interest = new InterestGroup()
            {
                Id= interest.Id,
                Title=interest.Title,
                Description=interest.Description,
            };
            _db.Add<InterestGroup>(_interest);
            Commit();
            InterestGroups.Add(_interest);
        }

        public void GetAll()
        {
            var interests = _db.interestgroups.Include(c => c.UserInterestGroups).ThenInclude(cs => cs.Users).ToList();

            InterestGroups.Clear();
            foreach (var interest in interests)
            {
                InterestGroups.Add(interest);
            }
        }

        public UserInterestGroupService()
        {
            GetAll();
        }

        public void Remove(InterestGroup Igroup)
        {
            _db.Remove<InterestGroup>(Igroup);
            if (Commit() > 0)
            {
                if (InterestGroups.Contains(Igroup))
                {
                    InterestGroups.Remove(Igroup);
                }
            }
        }

        public void AddUserToInterest(Users user, InterestGroup group, DateTime startDate)
        {
            var existing = _db.UserInterestGroups
        .FirstOrDefault(uig => uig.UserId == user.Id && uig.InterestGroupId == group.Id);

            if (existing == null)
            {
                bool isFirst = !_db.UserInterestGroups.Any(uig => uig.InterestGroupId == group.Id);

                var link = new UserInterestGroup
                {
                    UserId = user.Id,
                    InterestGroupId = group.Id,
                    JoinedAt = DateOnly.FromDateTime(startDate),
                    IsModerator = isFirst 
                };
                _db.UserInterestGroups.Add(link);
                Commit();
            }
            else
            {
                existing.JoinedAt = DateOnly.FromDateTime(startDate);
                Commit();
            }
        }

        public List<InterestGroup> GetUserInterests(int userId)
        {
            //return _db.UserInterestGroups
            //    .Where(uig => uig.UserId == userId)
            //    .Select(uig => uig.InterestGroup)
            //    .ToList();


            return _db.UserInterestGroups
                .Where(uig => uig.UserId == userId)
                .Select(uig => uig.InterestGroup)
                .ToList();
        }

        public List<UserInterestGroup> GetUserInterestLinks(int userId)
        {
            return _db.UserInterestGroups
                .Where(uig => uig.UserId == userId)
                .Include(uig => uig.InterestGroup)
                .ToList();
        }
        public List<UserInterestGroup> GetSubscribersByGroup(int groupId)
        {
            return _db.UserInterestGroups
                .Where(uig => uig.InterestGroupId == groupId)
                .Include(uig => uig.Users)
                .ThenInclude(u => u.UserProfile)
                .ToList();
        }
    }
}
