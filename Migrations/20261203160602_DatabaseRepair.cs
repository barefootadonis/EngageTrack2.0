using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EngageTrack.Migrations
{
    /// <inheritdoc />
    public partial class DatabaseRepair : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4001, 1001 },
                column: "StudentJob",
                value: "Product Owner");

            migrationBuilder.UpdateData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4001, 1002 },
                column: "StudentJob",
                value: "Scrum master");

            migrationBuilder.UpdateData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4001, 1003 },
                column: "StudentJob",
                value: "developer");

            migrationBuilder.UpdateData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4002, 1004 },
                column: "StudentJob",
                value: "Product Owner");

            migrationBuilder.UpdateData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4002, 1005 },
                column: "StudentJob",
                value: "Scrum master");

            migrationBuilder.UpdateData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4002, 1006 },
                column: "StudentJob",
                value: "developer");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1007,
                column: "UserEmail",
                value: "priya.shah.student@mail.shu.ac.uk");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1008,
                column: "UserEmail",
                value: "ellis.thompson.student@mail.shu.ac.uk");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1009,
                column: "UserEmail",
                value: "mina.hassan.student@mail.shu.ac.uk");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1010,
                column: "UserEmail",
                value: "zara.adeyemi.student@mail.shu.ac.uk");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1011,
                column: "UserEmail",
                value: "noah.clarke.student@mail.shu.ac.uk");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2001,
                column: "UserEmail",
                value: "hannah.reed@shu.ac.uk");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2002,
                column: "UserEmail",
                value: "samir.ahmed@shu.ac.uk");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3001,
                column: "UserEmail",
                value: "maya.chen@shu.ac.uk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4001, 1001 },
                column: "StudentJob",
                value: null);

            migrationBuilder.UpdateData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4001, 1002 },
                column: "StudentJob",
                value: null);

            migrationBuilder.UpdateData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4001, 1003 },
                column: "StudentJob",
                value: null);

            migrationBuilder.UpdateData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4002, 1004 },
                column: "StudentJob",
                value: null);

            migrationBuilder.UpdateData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4002, 1005 },
                column: "StudentJob",
                value: null);

            migrationBuilder.UpdateData(
                table: "GroupMemberships",
                keyColumns: new[] { "GroupId", "StudentId" },
                keyValues: new object[] { 4002, 1006 },
                column: "StudentJob",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1007,
                column: "UserEmail",
                value: "priya.shah@gmail.com");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1008,
                column: "UserEmail",
                value: "ellis.thompson@gmail.com");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1009,
                column: "UserEmail",
                value: "mina.hassan@gmail.com");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1010,
                column: "UserEmail",
                value: "zara.adeyemi@gmail.com");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1011,
                column: "UserEmail",
                value: "noah.clarke@gmail.com");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2001,
                column: "UserEmail",
                value: "hannah.reed@gmail.com");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2002,
                column: "UserEmail",
                value: "samir.ahmed@gmail.com");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3001,
                column: "UserEmail",
                value: "maya.chen@gmail.com");
        }
    }
}
