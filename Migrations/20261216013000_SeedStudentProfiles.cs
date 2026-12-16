using System;
using EngageTrack.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EngageTrack.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261216013000_SeedStudentProfiles")]
    public partial class SeedStudentProfiles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                INSERT INTO `StudentProfiles`
                    (`UserId`, `StudentId`, `GroupId`, `FirstName`, `LastName`,
                     `Email`, `PhoneNumber`, `Skills`, `LastUpdated`)
                SELECT u.`UserId`, u.`UserId`,
                    (SELECT CASE WHEN COUNT(*) = 1 THEN MAX(g.`GroupId`) ELSE NULL END
                     FROM `GroupMemberships` AS m
                     INNER JOIN `Groups` AS g ON g.`GroupId` = m.`GroupId`
                     WHERE m.`StudentId` = u.`UserId` AND g.`GroupIsActive` = 1),
                    SUBSTRING_INDEX(u.`UserName`, ' ', 1),
                    TRIM(SUBSTRING(u.`UserName`, LENGTH(SUBSTRING_INDEX(u.`UserName`, ' ', 1)) + 1)),
                    u.`UserEmail`, '', 'C#, SQL', UTC_TIMESTAMP(6)
                FROM `Users` AS u
                WHERE u.`UserRole` = 'Student'
                    AND u.`UserId` BETWEEN 1001 AND 1051
                    AND NOT EXISTS (
                        SELECT 1 FROM `StudentProfiles` AS p WHERE p.`UserId` = u.`UserId`
                    );
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException("Seeded student profiles may have been edited and cannot be safely deleted automatically.");
        }
    }
}
