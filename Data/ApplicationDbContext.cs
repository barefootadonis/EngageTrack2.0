using EngageTrack.Models;
using Microsoft.EntityFrameworkCore;
using EngageTrack.Slices.Models;

namespace EngageTrack.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<UserAuthentication>()
    .HasOne(a => a.User)
    .WithOne()
    .HasForeignKey<UserAuthentication>(a => a.UserId)
    .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<SupportRequest>()
                .HasKey(s => s.RequestId);

            builder.Entity<SupportRequest>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<SupportRequest>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(s => s.SupervisorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Notification>()
                .HasOne<SupportRequest>()
                .WithMany()
                .HasForeignKey(n => n.RequestId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Notification>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(n => n.RecipientId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<GroupMembership>()
                .HasKey(membership => new
                {
                    membership.GroupId,
                    membership.StudentId
                });

            builder.Entity<GitHubActivity>()
                .HasOne(activity => activity.Author)
                .WithMany()
                .HasForeignKey(activity => activity.UserId);

            builder.Entity<User>().HasData(
                new User
                {
                    UserId = 1001,
                    UserName = "Amara Okafor",
                    UserEmail = "amara.okafor@gmail.com",
                    UserRole = "Student"
                },
                new User
                {
                    UserId = 1002,
                    UserName = "Jamie Patel",
                    UserEmail = "jamie.patel@gmail.com",
                    UserRole = "Student"
                },
                new User
                {
                    UserId = 1003,
                    UserName = "Leila Morgan",
                    UserEmail = "leila.morgan@gmail.com",
                    UserRole = "Student"
                },
                new User
                {
                    UserId = 1004,
                    UserName = "Theo Williams",
                    UserEmail = "theo.williams@gmail.com",
                    UserRole = "Student"
                },
                new User
                {
                    UserId = 1005,
                    UserName = "Zara Adeyemi",
                    UserEmail = "zara.adeyemi@gmail.com",
                    UserRole = "Student"
                },
                new User
                {
                    UserId = 1006,
                    UserName = "Noah Clarke",
                    UserEmail = "noah.clarke@gmail.com",
                    UserRole = "Student"
                },
                new User
                {
                    UserId = 1007,
                    UserName = "Priya Shah",
                    UserEmail = "priya.shah@gmail.com",
                    UserRole = "Student"
                },
                new User
                {
                    UserId = 1008,
                    UserName = "Ellis Thompson",
                    UserEmail = "ellis.thompson@gmail.com",
                    UserRole = "Student"
                },
                new User
                {
                    UserId = 1009,
                    UserName = "Mina Hassan",
                    UserEmail = "mina.hassan@gmail.com",
                    UserRole = "Student"
                },
                new User
                {
                    UserId = 2001,
                    UserName = "Hannah Reed",
                    UserEmail = "hannah.reed@gmail.com",
                    UserRole = "Supervisor"
                },
                new User
                {
                    UserId = 2002,
                    UserName = "Samir Ahmed",
                    UserEmail = "samir.ahmed@gmail.com",
                    UserRole = "Supervisor"
                },
                new User
                {
                    UserId = 3001,
                    UserName = "Maya Chen",
                    UserEmail = "maya.chen@gmail.com",
                    UserRole = "ModuleLeader"
                }
            );
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupMembership> GroupMemberships { get; set; }
        public DbSet<GroupChangeRequest> GroupChangeRequests { get; set; }
        public DbSet<Timeline> Timelines { get; set; }
        public DbSet<GitHubActivity> GitHubActivities { get; set; }
        public DbSet<UserAuthentication> UserAuthentications { get; set; }

        public DbSet<SupportRequest> SupportRequests { get; set; }

        public DbSet<Notification> Notifications { get; set; }
    }
}
