using EngageTrack.Models;
using Microsoft.EntityFrameworkCore;
using EngageTrack.Slices.Models;

namespace EngageTrack.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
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

            builder.Entity<StudentProfile>()
                .HasOne(sp => sp.Group)
                .WithMany(g => g.Members)
                .HasForeignKey(sp => sp.GroupId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<GitHubActivity>()
                .HasOne(activity => activity.Author)
                .WithMany()
                .HasForeignKey(activity => activity.UserId);


            // ==========================
            // STUDENT, SUPERVISOR AND
            // MODULE LEADER SEED DATA
            // ==========================

            builder.Entity<User>().HasData(

                // Students

                new User
                {
                    UserId = 1001,
                    UserName = "Amara Okafor",
                    UserEmail = "amara.okafor.student@mail.shu.ac.uk",
                    UserRole = "Student"
                },

                new User
                {
                    UserId = 1002,
                    UserName = "Jamie Patel",
                    UserEmail = "jamie.patel.student@mail.shu.ac.uk",
                    UserRole = "Student"
                },

                new User
                {
                    UserId = 1003,
                    UserName = "Leila Morgan",
                    UserEmail = "leila.morgan.student@mail.shu.ac.uk",
                    UserRole = "Student"
                },

                new User
                {
                    UserId = 1004,
                    UserName = "Theo Williams",
                    UserEmail = "theo.williams.student@mail.shu.ac.uk",
                    UserRole = "Student"
                },

                new User
                {
                    UserId = 1005,
                    UserName = "Aisha Khan",
                    UserEmail = "aisha.khan.student@mail.shu.ac.uk",
                    UserRole = "Student"
                },

                new User
                {
                    UserId = 1006,
                    UserName = "Oliver James",
                    UserEmail = "oliver.james.student@mail.shu.ac.uk",
                    UserRole = "Student"
                },

                new User
                {
                    UserId = 1007,
                    UserName = "Priya Shah",
                    UserEmail = "priya.shah.student@mail.shu.ac.uk",
                    UserRole = "Student"
                },

                new User
                {
                    UserId = 1008,
                    UserName = "Ellis Thompson",
                    UserEmail = "ellis.thompson.student@mail.shu.ac.uk",
                    UserRole = "Student"
                },

                new User
                {
                    UserId = 1009,
                    UserName = "Mina Hassan",
                    UserEmail = "mina.hassan.student@mail.shu.ac.uk",
                    UserRole = "Student"
                },

                new User
                {
                    UserId = 1010,
                    UserName = "Zara Adeyemi",
                    UserEmail = "zara.adeyemi.student@mail.shu.ac.uk",
                    UserRole = "Student"
                },

                new User
                {
                    UserId = 1011,
                    UserName = "Noah Clarke",
                    UserEmail = "noah.clarke.student@mail.shu.ac.uk",
                    UserRole = "Student"
                },


                // Supervisors

                new User
                {
                    UserId = 2001,
                    UserName = "Hannah Reed",
                    UserEmail = "hannah.reed@shu.ac.uk",
                    UserRole = "Supervisor"
                },

                new User
                {
                    UserId = 2002,
                    UserName = "Samir Ahmed",
                    UserEmail = "samir.ahmed@shu.ac.uk",
                    UserRole = "Supervisor"
                },


                // Module Leader

                new User
                {
                    UserId = 3001,
                    UserName = "Maya Chen",
                    UserEmail = "maya.chen@shu.ac.uk",
                    UserRole = "ModuleLeader"
                }
            );


            // ==========================
            // GROUP SEED DATA
            // ==========================

            builder.Entity<Group>().HasData(

                new Group
                {
                    GroupId = 4001,
                    GroupName = "Green Energy Team",
                    ModuleName = "Advanced Software Engineering",
                    ProjectName = "Campus Solar Tracker",

                    ProjectSummary =
                        "Designing a dashboard to monitor campus solar energy production.",

                    MaxMembers = 5,
                    CurrentMembers = 3,
                    SupervisorId = 2001,
                    GroupIsActive = true,
                    GroupChangeRequest = false,

                    DateCreated = new DateTime(
                        2026, 1, 15, 0, 0, 0, DateTimeKind.Utc)
                },

                new Group
                {
                    GroupId = 4002,
                    GroupName = "Access for All",
                    ModuleName = "Advanced Software Engineering",
                    ProjectName = "Accessible Campus Map",

                    ProjectSummary =
                        "Creating an accessible map of campus facilities and routes.",

                    MaxMembers = 5,
                    CurrentMembers = 3,
                    SupervisorId = 2002,
                    GroupIsActive = true,
                    GroupChangeRequest = true,

                    DateCreated = new DateTime(
                        2026, 2, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );


            // ==========================
            // GROUP MEMBERSHIP SEED DATA
            // ==========================

            builder.Entity<GroupMembership>().HasData(

                new GroupMembership
                {
                    GroupId = 4001,
                    StudentId = 1001,
                    StudentJob = "Product Owner"
                },

                new GroupMembership
                {
                    GroupId = 4001,
                    StudentId = 1002,
                    StudentJob = "Scrum master"
                },

                new GroupMembership
                {
                    GroupId = 4001,
                    StudentId = 1003,
                    StudentJob = "developer"
                },

                new GroupMembership
                {
                    GroupId = 4002,
                    StudentId = 1004,
                    StudentJob = "Product Owner"
                },

                new GroupMembership
                {
                    GroupId = 4002,
                    StudentId = 1005,
                    StudentJob = "Scrum master"
                },

                new GroupMembership
                {
                    GroupId = 4002,
                    StudentId = 1006,
                    StudentJob = "developer"
                }
            );
        }


        // ==========================
        // DATABASE TABLES
        // ==========================

         public DbSet<User> Users { get; set; }

        public DbSet<Group> Groups { get; set; }

        public DbSet<StudentProfile> StudentProfiles { get; set; }

        public DbSet<GroupMembership> GroupMemberships { get; set; }

        public DbSet<GroupChangeRequest> GroupChangeRequests { get; set; }

        public DbSet<Timeline> Timelines { get; set; }

        public DbSet<GitHubActivity> GitHubActivities { get; set; }

        public DbSet<UserAuthentication> UserAuthentications { get; set; }

        public DbSet<SupportRequest> SupportRequests { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        public DbSet<GitHubSyncStatus> GitHubSyncStatuses { get; set; }

        public DbSet<JiraActivity> JiraActivities { get; set; }

        public DbSet<JiraSyncStatus> JiraSyncStatuses { get; set; }
        public DbSet<InactivityFollowUp> InactivityFollowUps { get; set; }
    }
}