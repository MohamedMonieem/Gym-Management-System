using Gym_Management_System.Entites;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Gym_Management_System.DB_Context
{
    public class GymDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;DataBase=GymDb;Trusted_Connection=true;TrustServerCertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


        #region Db_Sets
        public DbSet<Member> Members { get; set; }
        public DbSet<MemberShip> MembersShips { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Trainer> Trainers { get; set; }



        #endregion



    }
}
