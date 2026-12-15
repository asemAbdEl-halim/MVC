using Microsoft.EntityFrameworkCore;
using MVC.Configrations;
using MVC.Entities;
using System.Numerics;
using System.Reflection.Emit;
using static System.Collections.Specialized.BitVector32;

namespace MVC
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }


        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Session> Sessions { get; set; }



        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer(
        //        "Server=.\\SQLEXPRESS;Database=GymSystemDB;Trusted_Connection=True;TrustServerCertificate=True;");
        //}


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new TrainerConfigration());
            modelBuilder.ApplyConfiguration(new MemberConfigration());
            modelBuilder.ApplyConfiguration(new PlanConfigration());
            modelBuilder.ApplyConfiguration(new MembershipConfigration());
            modelBuilder.ApplyConfiguration(new SessionConfigration());
        }
    }
}
