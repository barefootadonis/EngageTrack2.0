using System;
using Microsoft.EntityFrameworkCore.Migrations;


namespace EngageTrack.Migrations
{
    public partial class GitHubActivitySampleData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                @"INSERT IGNORE INTO `GitHubActivities` (`GitHubActivityId`, `ActivityType`, `Title`, `UserId`, `OccurredAt`, `Url`)
VALUES
(4, 'Commit', 'Updated project homepage', 1001, '2026-11-25 00:00:00', 'https://github.com'),
(5, 'Pull Request', 'Added student dashboard', 1001, '2026-11-24 00:00:00', 'https://github.com'),
(6, 'Commit', 'Fixed navigation layout', 1001, '2026-11-23 00:00:00', 'https://github.com');");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValues: new object[] { 4, 5, 6 });
        }
    }
}
