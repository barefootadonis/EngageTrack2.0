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

                new User { UserId = 1012, UserName = "Lucas Bennett", UserEmail = "lucas.bennett.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1013, UserName = "Sofia Reynolds", UserEmail = "sofia.reynolds.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1014, UserName = "Ethan Cooper", UserEmail = "ethan.cooper.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1015, UserName = "Maya Robinson", UserEmail = "maya.robinson.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1016, UserName = "Daniel Kim", UserEmail = "daniel.kim.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1017, UserName = "Grace Turner", UserEmail = "grace.turner.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1018, UserName = "Henry Wallace", UserEmail = "henry.wallace.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1019, UserName = "Isla Mitchell", UserEmail = "isla.mitchell.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1020, UserName = "Jack Morgan", UserEmail = "jack.morgan.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1021, UserName = "Layla Foster", UserEmail = "layla.foster.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1022, UserName = "Oscar Brooks", UserEmail = "oscar.brooks.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1023, UserName = "Ruby Hughes", UserEmail = "ruby.hughes.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1024, UserName = "Leo Sanders", UserEmail = "leo.sanders.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1025, UserName = "Eva Collins", UserEmail = "eva.collins.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1026, UserName = "Ben Richardson", UserEmail = "ben.richardson.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1027, UserName = "Hannah Price", UserEmail = "hannah.price.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1028, UserName = "Adam Bailey", UserEmail = "adam.bailey.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1029, UserName = "Freya Cox", UserEmail = "freya.cox.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1030, UserName = "Ryan Ward", UserEmail = "ryan.ward.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1031, UserName = "Chloe Gray", UserEmail = "chloe.gray.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1032, UserName = "Mohammed Ali", UserEmail = "mohammed.ali.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1033, UserName = "Lily Scott", UserEmail = "lily.scott.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1034, UserName = "Thomas Green", UserEmail = "thomas.green.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1035, UserName = "Zoe Baker", UserEmail = "zoe.baker.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1036, UserName = "Nathan Hill", UserEmail = "nathan.hill.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1037, UserName = "Emily Adams", UserEmail = "emily.adams.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1038, UserName = "Jacob Carter", UserEmail = "jacob.carter.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1039, UserName = "Naomi Perry", UserEmail = "naomi.perry.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1040, UserName = "Sam Taylor", UserEmail = "sam.taylor.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1041, UserName = "Ella Russell", UserEmail = "ella.russell.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1042, UserName = "Callum Lewis", UserEmail = "callum.lewis.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1043, UserName = "Millie Edwards", UserEmail = "millie.edwards.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1044, UserName = "George Watson", UserEmail = "george.watson.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1045, UserName = "Poppy Wood", UserEmail = "poppy.wood.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1046, UserName = "Finn Roberts", UserEmail = "finn.roberts.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1047, UserName = "Daisy Hall", UserEmail = "daisy.hall.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1048, UserName = "Archie Wright", UserEmail = "archie.wright.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1049, UserName = "Matilda Moore", UserEmail = "matilda.moore.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1050, UserName = "William Evans", UserEmail = "william.evans.student@mail.shu.ac.uk", UserRole = "Student" },
                new User { UserId = 1051, UserName = "Alice King", UserEmail = "alice.king.student@mail.shu.ac.uk", UserRole = "Student" },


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
                },

                new Group { GroupId = 4003, GroupName = "Smart Schedule", ModuleName = "Advanced Software Engineering", ProjectName = "University Timetable Optimiser", ProjectSummary = "Build an application that creates conflict-free study schedules.", MaxMembers = 5, CurrentMembers = 4, SupervisorId = 2001, GroupIsActive = true, DateCreated = new DateTime(2026, 2, 5, 0, 0, 0, DateTimeKind.Utc) },
                new Group { GroupId = 4004, GroupName = "Wellbeing Dashboard", ModuleName = "Advanced Software Engineering", ProjectName = "Student Wellbeing Insights", ProjectSummary = "Create a dashboard for anonymous wellbeing trends.", MaxMembers = 5, CurrentMembers = 4, SupervisorId = 2002, GroupIsActive = true, DateCreated = new DateTime(2026, 2, 8, 0, 0, 0, DateTimeKind.Utc) },
                new Group { GroupId = 4005, GroupName = "Library Pulse", ModuleName = "Advanced Software Engineering", ProjectName = "Library Capacity Monitor", ProjectSummary = "Monitor and predict library space availability.", MaxMembers = 5, CurrentMembers = 4, SupervisorId = 2001, GroupIsActive = true, DateCreated = new DateTime(2026, 2, 12, 0, 0, 0, DateTimeKind.Utc) },
                new Group { GroupId = 4006, GroupName = "Travel Smart", ModuleName = "Advanced Software Engineering", ProjectName = "Green Commute Planner", ProjectSummary = "Recommend low-emission routes and transport options.", MaxMembers = 5, CurrentMembers = 4, SupervisorId = 2002, GroupIsActive = true, DateCreated = new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Utc) },
                new Group { GroupId = 4007, GroupName = "Code Mentors", ModuleName = "Advanced Software Engineering", ProjectName = "Peer Programming Network", ProjectSummary = "Match students with peers for programming support.", MaxMembers = 5, CurrentMembers = 4, SupervisorId = 2001, GroupIsActive = true, DateCreated = new DateTime(2026, 2, 18, 0, 0, 0, DateTimeKind.Utc) },
                new Group { GroupId = 4008, GroupName = "Event Horizon", ModuleName = "Advanced Software Engineering", ProjectName = "Campus Events Platform", ProjectSummary = "Help students discover and organise campus events.", MaxMembers = 5, CurrentMembers = 4, SupervisorId = 2002, GroupIsActive = true, DateCreated = new DateTime(2026, 2, 22, 0, 0, 0, DateTimeKind.Utc) },
                new Group { GroupId = 4009, GroupName = "Resource Reuse", ModuleName = "Advanced Software Engineering", ProjectName = "Student Materials Exchange", ProjectSummary = "Enable students to share and reuse course materials.", MaxMembers = 5, CurrentMembers = 4, SupervisorId = 2001, GroupIsActive = true, DateCreated = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc) },
                new Group { GroupId = 4010, GroupName = "Security Sentinel", ModuleName = "Advanced Software Engineering", ProjectName = "Campus Cyber Awareness", ProjectSummary = "Deliver personalised security awareness exercises.", MaxMembers = 5, CurrentMembers = 4, SupervisorId = 2002, GroupIsActive = true, DateCreated = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Group { GroupId = 4011, GroupName = "Food Forward", ModuleName = "Advanced Software Engineering", ProjectName = "Campus Food Redistribution", ProjectSummary = "Connect food providers with students who need support.", MaxMembers = 5, CurrentMembers = 4, SupervisorId = 2001, GroupIsActive = true, DateCreated = new DateTime(2026, 3, 4, 0, 0, 0, DateTimeKind.Utc) },
                new Group { GroupId = 4012, GroupName = "Data Bridge", ModuleName = "Advanced Software Engineering", ProjectName = "Open Research Discovery", ProjectSummary = "Create a searchable interface for public student research.", MaxMembers = 5, CurrentMembers = 4, SupervisorId = 2002, GroupIsActive = true, DateCreated = new DateTime(2026, 3, 8, 0, 0, 0, DateTimeKind.Utc) }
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
                },

                new GroupMembership { GroupId = 4003, StudentId = 1012, StudentJob = "Product Owner" },
                new GroupMembership { GroupId = 4003, StudentId = 1013, StudentJob = "Scrum master" },
                new GroupMembership { GroupId = 4003, StudentId = 1014, StudentJob = "developer" },
                new GroupMembership { GroupId = 4003, StudentId = 1015, StudentJob = "Designer" },
                new GroupMembership { GroupId = 4004, StudentId = 1016, StudentJob = "Product Owner" },
                new GroupMembership { GroupId = 4004, StudentId = 1017, StudentJob = "Scrum master" },
                new GroupMembership { GroupId = 4004, StudentId = 1018, StudentJob = "developer" },
                new GroupMembership { GroupId = 4004, StudentId = 1019, StudentJob = "Tester" },
                new GroupMembership { GroupId = 4005, StudentId = 1020, StudentJob = "Product Owner" },
                new GroupMembership { GroupId = 4005, StudentId = 1021, StudentJob = "Scrum master" },
                new GroupMembership { GroupId = 4005, StudentId = 1022, StudentJob = "developer" },
                new GroupMembership { GroupId = 4005, StudentId = 1023, StudentJob = "Designer" },
                new GroupMembership { GroupId = 4006, StudentId = 1024, StudentJob = "Product Owner" },
                new GroupMembership { GroupId = 4006, StudentId = 1025, StudentJob = "Scrum master" },
                new GroupMembership { GroupId = 4006, StudentId = 1026, StudentJob = "developer" },
                new GroupMembership { GroupId = 4006, StudentId = 1027, StudentJob = "Tester" },
                new GroupMembership { GroupId = 4007, StudentId = 1028, StudentJob = "Product Owner" },
                new GroupMembership { GroupId = 4007, StudentId = 1029, StudentJob = "Scrum master" },
                new GroupMembership { GroupId = 4007, StudentId = 1030, StudentJob = "developer" },
                new GroupMembership { GroupId = 4007, StudentId = 1031, StudentJob = "Designer" },
                new GroupMembership { GroupId = 4008, StudentId = 1032, StudentJob = "Product Owner" },
                new GroupMembership { GroupId = 4008, StudentId = 1033, StudentJob = "Scrum master" },
                new GroupMembership { GroupId = 4008, StudentId = 1034, StudentJob = "developer" },
                new GroupMembership { GroupId = 4008, StudentId = 1035, StudentJob = "Tester" },
                new GroupMembership { GroupId = 4009, StudentId = 1036, StudentJob = "Product Owner" },
                new GroupMembership { GroupId = 4009, StudentId = 1037, StudentJob = "Scrum master" },
                new GroupMembership { GroupId = 4009, StudentId = 1038, StudentJob = "developer" },
                new GroupMembership { GroupId = 4009, StudentId = 1039, StudentJob = "Designer" },
                new GroupMembership { GroupId = 4010, StudentId = 1040, StudentJob = "Product Owner" },
                new GroupMembership { GroupId = 4010, StudentId = 1041, StudentJob = "Scrum master" },
                new GroupMembership { GroupId = 4010, StudentId = 1042, StudentJob = "developer" },
                new GroupMembership { GroupId = 4010, StudentId = 1043, StudentJob = "Tester" },
                new GroupMembership { GroupId = 4011, StudentId = 1044, StudentJob = "Product Owner" },
                new GroupMembership { GroupId = 4011, StudentId = 1045, StudentJob = "Scrum master" },
                new GroupMembership { GroupId = 4011, StudentId = 1046, StudentJob = "developer" },
                new GroupMembership { GroupId = 4011, StudentId = 1047, StudentJob = "Designer" },
                new GroupMembership { GroupId = 4012, StudentId = 1048, StudentJob = "Product Owner" },
                new GroupMembership { GroupId = 4012, StudentId = 1049, StudentJob = "Scrum master" },
                new GroupMembership { GroupId = 4012, StudentId = 1050, StudentJob = "developer" },
                new GroupMembership { GroupId = 4012, StudentId = 1051, StudentJob = "Tester" }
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