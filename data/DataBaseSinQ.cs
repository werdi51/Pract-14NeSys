using Microsoft.EntityFrameworkCore;
using pract12True.classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract12True.data
{
    public class DataBaseSinQ : DbContext
    {
        public DbSet<Users> userss { get; set; }

        public DbSet<UserProfile> userprofile { get; set; }

        public DbSet<Group> groups { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = smh\\POPA; Database = UsersInf; Trusted_Connection = True; TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>().HasOne(s=>s.UserProfile).WithOne(ps=>ps.User).HasForeignKey<UserProfile>(ps=>ps.UserId);

            modelBuilder.Entity<Group>().HasMany(g=>g.Users).WithOne(s=>s.Group).HasForeignKey(s=>s.GroupId);
        }
    }
}
