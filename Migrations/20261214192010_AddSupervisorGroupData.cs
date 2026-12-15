using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EngageTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddSupervisorGroupData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Groups",
                columns: new[] { "GroupId", "CurrentMembers", "DateCreated", "GroupChangeRequest", "GroupIsActive", "GroupName", "MaxMembers", "ModuleName", "ProjectName", "ProjectSummary", "SupervisorId" },
                values: new object[,]
                {
                    { 4003, 4, new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Utc), false, true, "Smart Schedule", 5, "Advanced Software Engineering", "University Timetable Optimiser", "Build an application that creates conflict-free study schedules.", 2001 },
                    { 4004, 4, new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Utc), false, true, "Wellbeing Dashboard", 5, "Advanced Software Engineering", "Student Wellbeing Insights", "Create a dashboard for anonymous wellbeing trends.", 2002 },
                    { 4005, 4, new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Utc), false, true, "Library Pulse", 5, "Advanced Software Engineering", "Library Capacity Monitor", "Monitor and predict library space availability.", 2001 },
                    { 4006, 4, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), false, true, "Travel Smart", 5, "Advanced Software Engineering", "Green Commute Planner", "Recommend low-emission routes and transport options.", 2002 },
                    { 4007, 4, new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), false, true, "Code Mentors", 5, "Advanced Software Engineering", "Peer Programming Network", "Match students with peers for programming support.", 2001 },
                    { 4008, 4, new DateTime(2026, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), false, true, "Event Horizon", 5, "Advanced Software Engineering", "Campus Events Platform", "Help students discover and organise campus events.", 2002 },
                    { 4009, 4, new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), false, true, "Resource Reuse", 5, "Advanced Software Engineering", "Student Materials Exchange", "Enable students to share and reuse course materials.", 2001 },
                    { 4010, 4, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, true, "Security Sentinel", 5, "Advanced Software Engineering", "Campus Cyber Awareness", "Deliver personalised security awareness exercises.", 2002 },
                    { 4011, 4, new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Utc), false, true, "Food Forward", 5, "Advanced Software Engineering", "Campus Food Redistribution", "Connect food providers with students who need support.", 2001 },
                    { 4012, 4, new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), false, true, "Data Bridge", 5, "Advanced Software Engineering", "Open Research Discovery", "Create a searchable interface for public student research.", 2002 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "UserEmail", "UserName", "UserRole" },
                values: new object[,]
                {
                    { 1012, "lucas.bennett.student@mail.shu.ac.uk", "Lucas Bennett", "Student" },
                    { 1013, "sofia.reynolds.student@mail.shu.ac.uk", "Sofia Reynolds", "Student" },
                    { 1014, "ethan.cooper.student@mail.shu.ac.uk", "Ethan Cooper", "Student" },
                    { 1015, "maya.robinson.student@mail.shu.ac.uk", "Maya Robinson", "Student" },
                    { 1016, "daniel.kim.student@mail.shu.ac.uk", "Daniel Kim", "Student" },
                    { 1017, "grace.turner.student@mail.shu.ac.uk", "Grace Turner", "Student" },
                    { 1018, "henry.wallace.student@mail.shu.ac.uk", "Henry Wallace", "Student" },
                    { 1019, "isla.mitchell.student@mail.shu.ac.uk", "Isla Mitchell", "Student" },
                    { 1020, "jack.morgan.student@mail.shu.ac.uk", "Jack Morgan", "Student" },
                    { 1021, "layla.foster.student@mail.shu.ac.uk", "Layla Foster", "Student" },
                    { 1022, "oscar.brooks.student@mail.shu.ac.uk", "Oscar Brooks", "Student" },
                    { 1023, "ruby.hughes.student@mail.shu.ac.uk", "Ruby Hughes", "Student" },
                    { 1024, "leo.sanders.student@mail.shu.ac.uk", "Leo Sanders", "Student" },
                    { 1025, "eva.collins.student@mail.shu.ac.uk", "Eva Collins", "Student" },
                    { 1026, "ben.richardson.student@mail.shu.ac.uk", "Ben Richardson", "Student" },
                    { 1027, "hannah.price.student@mail.shu.ac.uk", "Hannah Price", "Student" },
                    { 1028, "adam.bailey.student@mail.shu.ac.uk", "Adam Bailey", "Student" },
                    { 1029, "freya.cox.student@mail.shu.ac.uk", "Freya Cox", "Student" },
                    { 1030, "ryan.ward.student@mail.shu.ac.uk", "Ryan Ward", "Student" },
                    { 1031, "chloe.gray.student@mail.shu.ac.uk", "Chloe Gray", "Student" },
                    { 1032, "mohammed.ali.student@mail.shu.ac.uk", "Mohammed Ali", "Student" },
                    { 1033, "lily.scott.student@mail.shu.ac.uk", "Lily Scott", "Student" },
                    { 1034, "thomas.green.student@mail.shu.ac.uk", "Thomas Green", "Student" },
                    { 1035, "zoe.baker.student@mail.shu.ac.uk", "Zoe Baker", "Student" },
                    { 1036, "nathan.hill.student@mail.shu.ac.uk", "Nathan Hill", "Student" },
                    { 1037, "emily.adams.student@mail.shu.ac.uk", "Emily Adams", "Student" },
                    { 1038, "jacob.carter.student@mail.shu.ac.uk", "Jacob Carter", "Student" },
                    { 1039, "naomi.perry.student@mail.shu.ac.uk", "Naomi Perry", "Student" },
                    { 1040, "sam.taylor.student@mail.shu.ac.uk", "Sam Taylor", "Student" },
                    { 1041, "ella.russell.student@mail.shu.ac.uk", "Ella Russell", "Student" },
                    { 1042, "callum.lewis.student@mail.shu.ac.uk", "Callum Lewis", "Student" },
                    { 1043, "millie.edwards.student@mail.shu.ac.uk", "Millie Edwards", "Student" },
                    { 1044, "george.watson.student@mail.shu.ac.uk", "George Watson", "Student" },
                    { 1045, "poppy.wood.student@mail.shu.ac.uk", "Poppy Wood", "Student" },
                    { 1046, "finn.roberts.student@mail.shu.ac.uk", "Finn Roberts", "Student" },
                    { 1047, "daisy.hall.student@mail.shu.ac.uk", "Daisy Hall", "Student" },
                    { 1048, "archie.wright.student@mail.shu.ac.uk", "Archie Wright", "Student" },
                    { 1049, "matilda.moore.student@mail.shu.ac.uk", "Matilda Moore", "Student" },
                    { 1050, "william.evans.student@mail.shu.ac.uk", "William Evans", "Student" },
                    { 1051, "alice.king.student@mail.shu.ac.uk", "Alice King", "Student" }
                });

            migrationBuilder.InsertData(
                table: "GroupMemberships",
                columns: new[] { "GroupId", "StudentId", "StudentJob" },
                values: new object[,]
                {
                    { 4003, 1012, "Product Owner" },
                    { 4003, 1013, "Scrum master" },
                    { 4003, 1014, "developer" },
                    { 4003, 1015, "Designer" },
                    { 4004, 1016, "Product Owner" },
                    { 4004, 1017, "Scrum master" },
                    { 4004, 1018, "developer" },
                    { 4004, 1019, "Tester" },
                    { 4005, 1020, "Product Owner" },
                    { 4005, 1021, "Scrum master" },
                    { 4005, 1022, "developer" },
                    { 4005, 1023, "Designer" },
                    { 4006, 1024, "Product Owner" },
                    { 4006, 1025, "Scrum master" },
                    { 4006, 1026, "developer" },
                    { 4006, 1027, "Tester" },
                    { 4007, 1028, "Product Owner" },
                    { 4007, 1029, "Scrum master" },
                    { 4007, 1030, "developer" },
                    { 4007, 1031, "Designer" },
                    { 4008, 1032, "Product Owner" },
                    { 4008, 1033, "Scrum master" },
                    { 4008, 1034, "developer" },
                    { 4008, 1035, "Tester" },
                    { 4009, 1036, "Product Owner" },
                    { 4009, 1037, "Scrum master" },
                    { 4009, 1038, "developer" },
                    { 4009, 1039, "Designer" },
                    { 4010, 1040, "Product Owner" },
                    { 4010, 1041, "Scrum master" },
                    { 4010, 1042, "developer" },
                    { 4010, 1043, "Tester" },
                    { 4011, 1044, "Product Owner" },
                    { 4011, 1045, "Scrum master" },
                    { 4011, 1046, "developer" },
                    { 4011, 1047, "Designer" },
                    { 4012, 1048, "Product Owner" },
                    { 4012, 1049, "Scrum master" },
                    { 4012, 1050, "developer" },
                    { 4012, 1051, "Tester" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4003, 1012 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4003, 1013 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4003, 1014 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4003, 1015 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4004, 1016 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4004, 1017 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4004, 1018 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4004, 1019 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4005, 1020 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4005, 1021 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4005, 1022 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4005, 1023 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4006, 1024 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4006, 1025 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4006, 1026 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4006, 1027 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4007, 1028 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4007, 1029 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4007, 1030 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4007, 1031 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4008, 1032 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4008, 1033 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4008, 1034 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4008, 1035 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4009, 1036 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4009, 1037 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4009, 1038 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4009, 1039 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4010, 1040 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4010, 1041 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4010, 1042 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4010, 1043 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4011, 1044 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4011, 1045 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4011, 1046 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4011, 1047 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4012, 1048 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4012, 1049 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4012, 1050 });

            migrationBuilder.DeleteData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4012, 1051 });

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "GroupId",
                keyValue: 4003);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "GroupId",
                keyValue: 4004);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "GroupId",
                keyValue: 4005);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "GroupId",
                keyValue: 4006);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "GroupId",
                keyValue: 4007);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "GroupId",
                keyValue: 4008);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "GroupId",
                keyValue: 4009);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "GroupId",
                keyValue: 4010);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "GroupId",
                keyValue: 4011);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "GroupId",
                keyValue: 4012);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1015);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1016);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1017);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1018);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1019);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1020);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1021);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1022);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1023);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1024);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1025);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1026);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1027);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1028);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1029);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1030);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1031);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1032);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1033);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1034);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1035);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1036);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1037);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1038);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1039);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1040);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1041);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1042);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1043);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1044);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1045);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1046);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1047);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1048);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1049);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1050);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1051);
        }
    }
}
