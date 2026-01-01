using HabitTracker.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Core tables
        public DbSet<User> Users { get; set; }
        public DbSet<Habit> Habits { get; set; }
        public DbSet<HabitLog> HabitLogs { get; set; }

        // Group module
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }
        public DbSet<GroupHabit> GroupHabits { get; set; }
        public DbSet<GroupHabitLog> GroupHabitLogs { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // GroupMember → User
            modelBuilder.Entity<GroupMember>()
                .HasOne(gm => gm.User)
                .WithMany()
                .HasForeignKey(gm => gm.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // GroupHabitLog → User
            modelBuilder.Entity<GroupHabitLog>()
                .HasOne(ghl => ghl.User)
                .WithMany()
                .HasForeignKey(ghl => ghl.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // GroupHabit → Group
            modelBuilder.Entity<GroupHabit>()
                .HasOne(gh => gh.Group)
                .WithMany(g => g.Habits)
                .HasForeignKey(gh => gh.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Habit>()
                  .Property(h => h.Title)
                  .HasColumnName("Name")   
                  .IsRequired();
        }
    }
}
