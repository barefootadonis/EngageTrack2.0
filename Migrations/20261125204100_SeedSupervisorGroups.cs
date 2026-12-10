
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EngageTrack.Migrations
{
    public partial class SeedSupervisorGroups : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT IGNORE INTO `Groups`
    (`GroupId`, `CurrentMembers`, `DateCreated`, `GroupChangeRequest`, `GroupIsActive`, `GroupName`, `MaxMembers`, `ProjectName`, `ProjectSummary`, `SupervisorId`)
VALUES
    (4001, 3, '2026-01-15 00:00:00', FALSE, TRUE, 'Green Energy Team', 5, 'Campus Solar Tracker', 'Designing a dashboard to monitor campus solar energy production.', 2001),
    (4002, 3, '2026-02-01 00:00:00', TRUE, TRUE, 'Access for All', 5, 'Accessible Campus Map', 'Creating an accessible map of campus facilities and routes.', 2002);");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1001,
                column: "UserEmail",
                value: "amara.okafor.student@mail.shu.ac.uk");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1002,
                column: "UserEmail",
                value: "jamie.patel.student@mail.shu.ac.uk");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1003,
                column: "UserEmail",
                value: "leila.morgan.student@mail.shu.ac.uk");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1004,
                column: "UserEmail",
                value: "theo.williams.student@mail.shu.ac.uk");

            migrationBuilder.Sql(@"
INSERT IGNORE INTO `Users` (`UserId`, `UserEmail`, `UserName`, `UserRole`)
VALUES
    (1005, 'aisha.khan.student@mail.shu.ac.uk', 'Aisha Khan', 'Student'),
    (1006, 'oliver.james.student@mail.shu.ac.uk', 'Oliver James', 'Student');");

            migrationBuilder.Sql(@"
INSERT IGNORE INTO `GroupMemberships` (`GroupId`, `StudentId`, `StudentJob`)
VALUES
    (4001, 1001, NULL),
    (4001, 1002, NULL),
    (4001, 1003, NULL),
    (4002, 1004, NULL),
    (4002, 1005, NULL),
    (4002, 1006, NULL);");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1001,
                column: "UserEmail",
                value: "amara.okafor@gmail.com");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1002,
                column: "UserEmail",
                value: "jamie.patel@gmail.com");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1003,
                column: "UserEmail",
                value: "leila.morgan@gmail.com");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1004,
                column: "UserEmail",
                value: "theo.williams@gmail.com");
        }
    }
}

