using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EngageTrack.Migrations
{
    /// <inheritdoc />
    public partial class SeedFixedStudentActivityData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT IGNORE INTO `Users` (`UserId`, `UserEmail`, `UserName`, `UserRole`)
VALUES
    (1010, 'zara.adeyemi.student@mail.shu.ac.uk', 'Zara Adeyemi', 'Student'),
    (1011, 'noah.clarke.student@mail.shu.ac.uk', 'Noah Clarke', 'Student');");

            migrationBuilder.InsertData(
                table: "GitHubActivities",
                columns: new[] { "GitHubActivityId", "ActivityType", "OccurredAt", "Title", "Url", "UserId" },
                values: new object[,]
                {
                    { 50000, "Commit", new DateTime(2026, 12, 14, 2, 45, 0, 0, DateTimeKind.Utc), "Implement Campus Solar Tracker core features", "https://github.com", 1001 },
                    { 50001, "Pull Request", new DateTime(2026, 12, 12, 2, 58, 0, 0, DateTimeKind.Utc), "Review Green Energy Team pull request", "https://github.com", 1001 },
                    { 50002, "Commit", new DateTime(2026, 12, 10, 2, 12, 0, 0, DateTimeKind.Utc), "Refine Campus Solar Tracker as Product Owner", "https://github.com", 1001 },
                    { 50003, "Commit", new DateTime(2026, 12, 13, 2, 52, 0, 0, DateTimeKind.Utc), "Implement Campus Solar Tracker core features", "https://github.com", 1002 },
                    { 50004, "Pull Request", new DateTime(2026, 12, 11, 2, 6, 0, 0, DateTimeKind.Utc), "Review Green Energy Team pull request", "https://github.com", 1002 },
                    { 50005, "Commit", new DateTime(2026, 12, 9, 2, 19, 0, 0, DateTimeKind.Utc), "Refine Campus Solar Tracker as Scrum master", "https://github.com", 1002 },
                    { 50006, "Commit", new DateTime(2026, 12, 12, 2, 0, 0, 0, DateTimeKind.Utc), "Implement Campus Solar Tracker core features", "https://github.com", 1003 },
                    { 50007, "Pull Request", new DateTime(2026, 12, 10, 2, 13, 0, 0, DateTimeKind.Utc), "Review Green Energy Team pull request", "https://github.com", 1003 },
                    { 50008, "Commit", new DateTime(2026, 12, 8, 2, 26, 0, 0, DateTimeKind.Utc), "Refine Campus Solar Tracker as developer", "https://github.com", 1003 },
                    { 50009, "Commit", new DateTime(2026, 12, 5, 2, 7, 0, 0, DateTimeKind.Utc), "Implement Accessible Campus Map core features", "https://github.com", 1004 },
                    { 50010, "Pull Request", new DateTime(2026, 12, 3, 2, 20, 0, 0, DateTimeKind.Utc), "Review Access for All pull request", "https://github.com", 1004 },
                    { 50011, "Commit", new DateTime(2026, 12, 1, 2, 33, 0, 0, DateTimeKind.Utc), "Refine Accessible Campus Map as Product Owner", "https://github.com", 1004 },
                    { 50012, "Commit", new DateTime(2026, 12, 15, 2, 14, 0, 0, DateTimeKind.Utc), "Implement Accessible Campus Map core features", "https://github.com", 1005 },
                    { 50013, "Pull Request", new DateTime(2026, 12, 13, 2, 27, 0, 0, DateTimeKind.Utc), "Review Access for All pull request", "https://github.com", 1005 },
                    { 50014, "Commit", new DateTime(2026, 12, 11, 2, 40, 0, 0, DateTimeKind.Utc), "Refine Accessible Campus Map as Scrum master", "https://github.com", 1005 },
                    { 50015, "Commit", new DateTime(2026, 12, 14, 2, 21, 0, 0, DateTimeKind.Utc), "Implement Accessible Campus Map core features", "https://github.com", 1006 },
                    { 50016, "Pull Request", new DateTime(2026, 12, 12, 2, 34, 0, 0, DateTimeKind.Utc), "Review Access for All pull request", "https://github.com", 1006 },
                    { 50017, "Commit", new DateTime(2026, 12, 10, 2, 47, 0, 0, DateTimeKind.Utc), "Refine Accessible Campus Map as developer", "https://github.com", 1006 },
                    { 50018, "Commit", new DateTime(2026, 12, 13, 2, 28, 0, 0, DateTimeKind.Utc), "Implement Student Portfolio Project core features", "https://github.com", 1007 },
                    { 50019, "Pull Request", new DateTime(2026, 12, 11, 2, 41, 0, 0, DateTimeKind.Utc), "Review Individual Project pull request", "https://github.com", 1007 },
                    { 50020, "Commit", new DateTime(2026, 12, 9, 2, 54, 0, 0, DateTimeKind.Utc), "Refine Student Portfolio Project as developer", "https://github.com", 1007 },
                    { 50021, "Commit", new DateTime(2026, 12, 7, 2, 35, 0, 0, DateTimeKind.Utc), "Implement Student Portfolio Project core features", "https://github.com", 1008 },
                    { 50022, "Pull Request", new DateTime(2026, 12, 5, 2, 48, 0, 0, DateTimeKind.Utc), "Review Individual Project pull request", "https://github.com", 1008 },
                    { 50023, "Commit", new DateTime(2026, 12, 3, 2, 2, 0, 0, DateTimeKind.Utc), "Refine Student Portfolio Project as developer", "https://github.com", 1008 },
                    { 50024, "Commit", new DateTime(2026, 12, 11, 2, 42, 0, 0, DateTimeKind.Utc), "Implement Student Portfolio Project core features", "https://github.com", 1009 },
                    { 50025, "Pull Request", new DateTime(2026, 12, 9, 2, 55, 0, 0, DateTimeKind.Utc), "Review Individual Project pull request", "https://github.com", 1009 },
                    { 50026, "Commit", new DateTime(2026, 12, 7, 2, 9, 0, 0, DateTimeKind.Utc), "Refine Student Portfolio Project as developer", "https://github.com", 1009 },
                    { 50027, "Commit", new DateTime(2026, 12, 15, 2, 49, 0, 0, DateTimeKind.Utc), "Implement Student Portfolio Project core features", "https://github.com", 1010 },
                    { 50028, "Pull Request", new DateTime(2026, 12, 13, 2, 3, 0, 0, DateTimeKind.Utc), "Review Individual Project pull request", "https://github.com", 1010 },
                    { 50029, "Commit", new DateTime(2026, 12, 11, 2, 16, 0, 0, DateTimeKind.Utc), "Refine Student Portfolio Project as developer", "https://github.com", 1010 },
                    { 50030, "Commit", new DateTime(2026, 12, 14, 2, 56, 0, 0, DateTimeKind.Utc), "Implement Student Portfolio Project core features", "https://github.com", 1011 },
                    { 50031, "Pull Request", new DateTime(2026, 12, 12, 2, 10, 0, 0, DateTimeKind.Utc), "Review Individual Project pull request", "https://github.com", 1011 },
                    { 50032, "Commit", new DateTime(2026, 12, 10, 2, 23, 0, 0, DateTimeKind.Utc), "Refine Student Portfolio Project as developer", "https://github.com", 1011 },
                    { 50033, "Commit", new DateTime(2026, 12, 6, 2, 4, 0, 0, DateTimeKind.Utc), "Implement University Timetable Optimiser core features", "https://github.com", 1012 },
                    { 50034, "Pull Request", new DateTime(2026, 12, 4, 2, 17, 0, 0, DateTimeKind.Utc), "Review Smart Schedule pull request", "https://github.com", 1012 },
                    { 50035, "Commit", new DateTime(2026, 12, 2, 2, 30, 0, 0, DateTimeKind.Utc), "Refine University Timetable Optimiser as Product Owner", "https://github.com", 1012 },
                    { 50036, "Commit", new DateTime(2026, 12, 12, 2, 11, 0, 0, DateTimeKind.Utc), "Implement University Timetable Optimiser core features", "https://github.com", 1013 },
                    { 50037, "Pull Request", new DateTime(2026, 12, 10, 2, 24, 0, 0, DateTimeKind.Utc), "Review Smart Schedule pull request", "https://github.com", 1013 },
                    { 50038, "Commit", new DateTime(2026, 12, 8, 2, 37, 0, 0, DateTimeKind.Utc), "Refine University Timetable Optimiser as Scrum master", "https://github.com", 1013 },
                    { 50039, "Commit", new DateTime(2026, 12, 11, 2, 18, 0, 0, DateTimeKind.Utc), "Implement University Timetable Optimiser core features", "https://github.com", 1014 },
                    { 50040, "Pull Request", new DateTime(2026, 12, 9, 2, 31, 0, 0, DateTimeKind.Utc), "Review Smart Schedule pull request", "https://github.com", 1014 },
                    { 50041, "Commit", new DateTime(2026, 12, 7, 2, 44, 0, 0, DateTimeKind.Utc), "Refine University Timetable Optimiser as developer", "https://github.com", 1014 },
                    { 50042, "Commit", new DateTime(2026, 12, 15, 2, 25, 0, 0, DateTimeKind.Utc), "Implement University Timetable Optimiser core features", "https://github.com", 1015 },
                    { 50043, "Pull Request", new DateTime(2026, 12, 13, 2, 38, 0, 0, DateTimeKind.Utc), "Review Smart Schedule pull request", "https://github.com", 1015 },
                    { 50044, "Commit", new DateTime(2026, 12, 11, 2, 51, 0, 0, DateTimeKind.Utc), "Refine University Timetable Optimiser as Designer", "https://github.com", 1015 },
                    { 50045, "Commit", new DateTime(2026, 12, 5, 2, 32, 0, 0, DateTimeKind.Utc), "Implement Student Wellbeing Insights core features", "https://github.com", 1016 },
                    { 50046, "Pull Request", new DateTime(2026, 12, 3, 2, 45, 0, 0, DateTimeKind.Utc), "Review Wellbeing Dashboard pull request", "https://github.com", 1016 },
                    { 50047, "Commit", new DateTime(2026, 12, 1, 2, 58, 0, 0, DateTimeKind.Utc), "Refine Student Wellbeing Insights as Product Owner", "https://github.com", 1016 },
                    { 50048, "Commit", new DateTime(2026, 12, 13, 2, 39, 0, 0, DateTimeKind.Utc), "Implement Student Wellbeing Insights core features", "https://github.com", 1017 },
                    { 50049, "Pull Request", new DateTime(2026, 12, 11, 2, 52, 0, 0, DateTimeKind.Utc), "Review Wellbeing Dashboard pull request", "https://github.com", 1017 },
                    { 50050, "Commit", new DateTime(2026, 12, 9, 2, 6, 0, 0, DateTimeKind.Utc), "Refine Student Wellbeing Insights as Scrum master", "https://github.com", 1017 },
                    { 50051, "Commit", new DateTime(2026, 12, 12, 2, 46, 0, 0, DateTimeKind.Utc), "Implement Student Wellbeing Insights core features", "https://github.com", 1018 },
                    { 50052, "Pull Request", new DateTime(2026, 12, 10, 2, 0, 0, 0, DateTimeKind.Utc), "Review Wellbeing Dashboard pull request", "https://github.com", 1018 },
                    { 50053, "Commit", new DateTime(2026, 12, 8, 2, 13, 0, 0, DateTimeKind.Utc), "Refine Student Wellbeing Insights as developer", "https://github.com", 1018 },
                    { 50054, "Commit", new DateTime(2026, 12, 11, 2, 53, 0, 0, DateTimeKind.Utc), "Implement Student Wellbeing Insights core features", "https://github.com", 1019 },
                    { 50055, "Pull Request", new DateTime(2026, 12, 9, 2, 7, 0, 0, DateTimeKind.Utc), "Review Wellbeing Dashboard pull request", "https://github.com", 1019 },
                    { 50056, "Commit", new DateTime(2026, 12, 7, 2, 20, 0, 0, DateTimeKind.Utc), "Refine Student Wellbeing Insights as Designer", "https://github.com", 1019 },
                    { 50057, "Commit", new DateTime(2026, 12, 7, 2, 1, 0, 0, DateTimeKind.Utc), "Implement Library Capacity Monitor core features", "https://github.com", 1020 },
                    { 50058, "Pull Request", new DateTime(2026, 12, 5, 2, 14, 0, 0, DateTimeKind.Utc), "Review Library Pulse pull request", "https://github.com", 1020 },
                    { 50059, "Commit", new DateTime(2026, 12, 3, 2, 27, 0, 0, DateTimeKind.Utc), "Refine Library Capacity Monitor as Product Owner", "https://github.com", 1020 },
                    { 50060, "Commit", new DateTime(2026, 12, 14, 2, 8, 0, 0, DateTimeKind.Utc), "Implement Library Capacity Monitor core features", "https://github.com", 1021 },
                    { 50061, "Pull Request", new DateTime(2026, 12, 12, 2, 21, 0, 0, DateTimeKind.Utc), "Review Library Pulse pull request", "https://github.com", 1021 },
                    { 50062, "Commit", new DateTime(2026, 12, 10, 2, 34, 0, 0, DateTimeKind.Utc), "Refine Library Capacity Monitor as Scrum master", "https://github.com", 1021 },
                    { 50063, "Commit", new DateTime(2026, 12, 13, 2, 15, 0, 0, DateTimeKind.Utc), "Implement Library Capacity Monitor core features", "https://github.com", 1022 },
                    { 50064, "Pull Request", new DateTime(2026, 12, 11, 2, 28, 0, 0, DateTimeKind.Utc), "Review Library Pulse pull request", "https://github.com", 1022 },
                    { 50065, "Commit", new DateTime(2026, 12, 9, 2, 41, 0, 0, DateTimeKind.Utc), "Refine Library Capacity Monitor as developer", "https://github.com", 1022 },
                    { 50066, "Commit", new DateTime(2026, 12, 12, 2, 22, 0, 0, DateTimeKind.Utc), "Implement Library Capacity Monitor core features", "https://github.com", 1023 },
                    { 50067, "Pull Request", new DateTime(2026, 12, 10, 2, 35, 0, 0, DateTimeKind.Utc), "Review Library Pulse pull request", "https://github.com", 1023 },
                    { 50068, "Commit", new DateTime(2026, 12, 8, 2, 48, 0, 0, DateTimeKind.Utc), "Refine Library Capacity Monitor as Designer", "https://github.com", 1023 },
                    { 50069, "Commit", new DateTime(2026, 12, 6, 2, 29, 0, 0, DateTimeKind.Utc), "Implement Green Commute Planner core features", "https://github.com", 1024 },
                    { 50070, "Pull Request", new DateTime(2026, 12, 4, 2, 42, 0, 0, DateTimeKind.Utc), "Review Travel Smart pull request", "https://github.com", 1024 },
                    { 50071, "Commit", new DateTime(2026, 12, 2, 2, 55, 0, 0, DateTimeKind.Utc), "Refine Green Commute Planner as Product Owner", "https://github.com", 1024 },
                    { 50072, "Commit", new DateTime(2026, 12, 15, 2, 36, 0, 0, DateTimeKind.Utc), "Implement Green Commute Planner core features", "https://github.com", 1025 },
                    { 50073, "Pull Request", new DateTime(2026, 12, 13, 2, 49, 0, 0, DateTimeKind.Utc), "Review Travel Smart pull request", "https://github.com", 1025 },
                    { 50074, "Commit", new DateTime(2026, 12, 11, 2, 3, 0, 0, DateTimeKind.Utc), "Refine Green Commute Planner as Scrum master", "https://github.com", 1025 },
                    { 50075, "Commit", new DateTime(2026, 12, 14, 2, 43, 0, 0, DateTimeKind.Utc), "Implement Green Commute Planner core features", "https://github.com", 1026 },
                    { 50076, "Pull Request", new DateTime(2026, 12, 12, 2, 56, 0, 0, DateTimeKind.Utc), "Review Travel Smart pull request", "https://github.com", 1026 },
                    { 50077, "Commit", new DateTime(2026, 12, 10, 2, 10, 0, 0, DateTimeKind.Utc), "Refine Green Commute Planner as developer", "https://github.com", 1026 },
                    { 50078, "Commit", new DateTime(2026, 12, 13, 2, 50, 0, 0, DateTimeKind.Utc), "Implement Green Commute Planner core features", "https://github.com", 1027 },
                    { 50079, "Pull Request", new DateTime(2026, 12, 11, 2, 4, 0, 0, DateTimeKind.Utc), "Review Travel Smart pull request", "https://github.com", 1027 },
                    { 50080, "Commit", new DateTime(2026, 12, 9, 2, 17, 0, 0, DateTimeKind.Utc), "Refine Green Commute Planner as Designer", "https://github.com", 1027 },
                    { 50081, "Commit", new DateTime(2026, 12, 5, 2, 57, 0, 0, DateTimeKind.Utc), "Implement Peer Programming Network core features", "https://github.com", 1028 },
                    { 50082, "Pull Request", new DateTime(2026, 12, 3, 2, 11, 0, 0, DateTimeKind.Utc), "Review Code Mentors pull request", "https://github.com", 1028 },
                    { 50083, "Commit", new DateTime(2026, 12, 1, 2, 24, 0, 0, DateTimeKind.Utc), "Refine Peer Programming Network as Product Owner", "https://github.com", 1028 },
                    { 50084, "Commit", new DateTime(2026, 12, 11, 2, 5, 0, 0, DateTimeKind.Utc), "Implement Peer Programming Network core features", "https://github.com", 1029 },
                    { 50085, "Pull Request", new DateTime(2026, 12, 9, 2, 18, 0, 0, DateTimeKind.Utc), "Review Code Mentors pull request", "https://github.com", 1029 },
                    { 50086, "Commit", new DateTime(2026, 12, 7, 2, 31, 0, 0, DateTimeKind.Utc), "Refine Peer Programming Network as Scrum master", "https://github.com", 1029 },
                    { 50087, "Commit", new DateTime(2026, 12, 15, 2, 12, 0, 0, DateTimeKind.Utc), "Implement Peer Programming Network core features", "https://github.com", 1030 },
                    { 50088, "Pull Request", new DateTime(2026, 12, 13, 2, 25, 0, 0, DateTimeKind.Utc), "Review Code Mentors pull request", "https://github.com", 1030 },
                    { 50089, "Commit", new DateTime(2026, 12, 11, 2, 38, 0, 0, DateTimeKind.Utc), "Refine Peer Programming Network as developer", "https://github.com", 1030 },
                    { 50090, "Commit", new DateTime(2026, 12, 14, 2, 19, 0, 0, DateTimeKind.Utc), "Implement Peer Programming Network core features", "https://github.com", 1031 },
                    { 50091, "Pull Request", new DateTime(2026, 12, 12, 2, 32, 0, 0, DateTimeKind.Utc), "Review Code Mentors pull request", "https://github.com", 1031 },
                    { 50092, "Commit", new DateTime(2026, 12, 10, 2, 45, 0, 0, DateTimeKind.Utc), "Refine Peer Programming Network as Designer", "https://github.com", 1031 },
                    { 50093, "Commit", new DateTime(2026, 12, 7, 2, 26, 0, 0, DateTimeKind.Utc), "Implement Campus Events Platform core features", "https://github.com", 1032 },
                    { 50094, "Pull Request", new DateTime(2026, 12, 5, 2, 39, 0, 0, DateTimeKind.Utc), "Review Event Horizon pull request", "https://github.com", 1032 },
                    { 50095, "Commit", new DateTime(2026, 12, 3, 2, 52, 0, 0, DateTimeKind.Utc), "Refine Campus Events Platform as Product Owner", "https://github.com", 1032 },
                    { 50096, "Commit", new DateTime(2026, 12, 12, 2, 33, 0, 0, DateTimeKind.Utc), "Implement Campus Events Platform core features", "https://github.com", 1033 },
                    { 50097, "Pull Request", new DateTime(2026, 12, 10, 2, 46, 0, 0, DateTimeKind.Utc), "Review Event Horizon pull request", "https://github.com", 1033 },
                    { 50098, "Commit", new DateTime(2026, 12, 8, 2, 0, 0, 0, DateTimeKind.Utc), "Refine Campus Events Platform as Scrum master", "https://github.com", 1033 },
                    { 50099, "Commit", new DateTime(2026, 12, 11, 2, 40, 0, 0, DateTimeKind.Utc), "Implement Campus Events Platform core features", "https://github.com", 1034 },
                    { 50100, "Pull Request", new DateTime(2026, 12, 9, 2, 53, 0, 0, DateTimeKind.Utc), "Review Event Horizon pull request", "https://github.com", 1034 },
                    { 50101, "Commit", new DateTime(2026, 12, 7, 2, 7, 0, 0, DateTimeKind.Utc), "Refine Campus Events Platform as developer", "https://github.com", 1034 },
                    { 50102, "Commit", new DateTime(2026, 12, 15, 2, 47, 0, 0, DateTimeKind.Utc), "Implement Campus Events Platform core features", "https://github.com", 1035 },
                    { 50103, "Pull Request", new DateTime(2026, 12, 13, 2, 1, 0, 0, DateTimeKind.Utc), "Review Event Horizon pull request", "https://github.com", 1035 },
                    { 50104, "Commit", new DateTime(2026, 12, 11, 2, 14, 0, 0, DateTimeKind.Utc), "Refine Campus Events Platform as Designer", "https://github.com", 1035 },
                    { 50105, "Commit", new DateTime(2026, 12, 6, 2, 54, 0, 0, DateTimeKind.Utc), "Implement Student Materials Exchange core features", "https://github.com", 1036 },
                    { 50106, "Pull Request", new DateTime(2026, 12, 4, 2, 8, 0, 0, DateTimeKind.Utc), "Review Resource Reuse pull request", "https://github.com", 1036 },
                    { 50107, "Commit", new DateTime(2026, 12, 2, 2, 21, 0, 0, DateTimeKind.Utc), "Refine Student Materials Exchange as Product Owner", "https://github.com", 1036 },
                    { 50108, "Commit", new DateTime(2026, 12, 13, 2, 2, 0, 0, DateTimeKind.Utc), "Implement Student Materials Exchange core features", "https://github.com", 1037 },
                    { 50109, "Pull Request", new DateTime(2026, 12, 11, 2, 15, 0, 0, DateTimeKind.Utc), "Review Resource Reuse pull request", "https://github.com", 1037 },
                    { 50110, "Commit", new DateTime(2026, 12, 9, 2, 28, 0, 0, DateTimeKind.Utc), "Refine Student Materials Exchange as Scrum master", "https://github.com", 1037 },
                    { 50111, "Commit", new DateTime(2026, 12, 12, 2, 9, 0, 0, DateTimeKind.Utc), "Implement Student Materials Exchange core features", "https://github.com", 1038 },
                    { 50112, "Pull Request", new DateTime(2026, 12, 10, 2, 22, 0, 0, DateTimeKind.Utc), "Review Resource Reuse pull request", "https://github.com", 1038 },
                    { 50113, "Commit", new DateTime(2026, 12, 8, 2, 35, 0, 0, DateTimeKind.Utc), "Refine Student Materials Exchange as developer", "https://github.com", 1038 },
                    { 50114, "Commit", new DateTime(2026, 12, 11, 2, 16, 0, 0, DateTimeKind.Utc), "Implement Student Materials Exchange core features", "https://github.com", 1039 },
                    { 50115, "Pull Request", new DateTime(2026, 12, 9, 2, 29, 0, 0, DateTimeKind.Utc), "Review Resource Reuse pull request", "https://github.com", 1039 },
                    { 50116, "Commit", new DateTime(2026, 12, 7, 2, 42, 0, 0, DateTimeKind.Utc), "Refine Student Materials Exchange as Designer", "https://github.com", 1039 },
                    { 50117, "Commit", new DateTime(2026, 12, 5, 2, 23, 0, 0, DateTimeKind.Utc), "Implement Campus Cyber Awareness core features", "https://github.com", 1040 },
                    { 50118, "Pull Request", new DateTime(2026, 12, 3, 2, 36, 0, 0, DateTimeKind.Utc), "Review Security Sentinel pull request", "https://github.com", 1040 },
                    { 50119, "Commit", new DateTime(2026, 12, 1, 2, 49, 0, 0, DateTimeKind.Utc), "Refine Campus Cyber Awareness as Product Owner", "https://github.com", 1040 },
                    { 50120, "Commit", new DateTime(2026, 12, 14, 2, 30, 0, 0, DateTimeKind.Utc), "Implement Campus Cyber Awareness core features", "https://github.com", 1041 },
                    { 50121, "Pull Request", new DateTime(2026, 12, 12, 2, 43, 0, 0, DateTimeKind.Utc), "Review Security Sentinel pull request", "https://github.com", 1041 },
                    { 50122, "Commit", new DateTime(2026, 12, 10, 2, 56, 0, 0, DateTimeKind.Utc), "Refine Campus Cyber Awareness as Scrum master", "https://github.com", 1041 },
                    { 50123, "Commit", new DateTime(2026, 12, 13, 2, 37, 0, 0, DateTimeKind.Utc), "Implement Campus Cyber Awareness core features", "https://github.com", 1042 },
                    { 50124, "Pull Request", new DateTime(2026, 12, 11, 2, 50, 0, 0, DateTimeKind.Utc), "Review Security Sentinel pull request", "https://github.com", 1042 },
                    { 50125, "Commit", new DateTime(2026, 12, 9, 2, 4, 0, 0, DateTimeKind.Utc), "Refine Campus Cyber Awareness as developer", "https://github.com", 1042 },
                    { 50126, "Commit", new DateTime(2026, 12, 12, 2, 44, 0, 0, DateTimeKind.Utc), "Implement Campus Cyber Awareness core features", "https://github.com", 1043 },
                    { 50127, "Pull Request", new DateTime(2026, 12, 10, 2, 57, 0, 0, DateTimeKind.Utc), "Review Security Sentinel pull request", "https://github.com", 1043 },
                    { 50128, "Commit", new DateTime(2026, 12, 8, 2, 11, 0, 0, DateTimeKind.Utc), "Refine Campus Cyber Awareness as Designer", "https://github.com", 1043 },
                    { 50129, "Commit", new DateTime(2026, 12, 7, 2, 51, 0, 0, DateTimeKind.Utc), "Implement Campus Food Redistribution core features", "https://github.com", 1044 },
                    { 50130, "Pull Request", new DateTime(2026, 12, 5, 2, 5, 0, 0, DateTimeKind.Utc), "Review Food Forward pull request", "https://github.com", 1044 },
                    { 50131, "Commit", new DateTime(2026, 12, 3, 2, 18, 0, 0, DateTimeKind.Utc), "Refine Campus Food Redistribution as Product Owner", "https://github.com", 1044 },
                    { 50132, "Commit", new DateTime(2026, 12, 15, 2, 58, 0, 0, DateTimeKind.Utc), "Implement Campus Food Redistribution core features", "https://github.com", 1045 },
                    { 50133, "Pull Request", new DateTime(2026, 12, 13, 2, 12, 0, 0, DateTimeKind.Utc), "Review Food Forward pull request", "https://github.com", 1045 },
                    { 50134, "Commit", new DateTime(2026, 12, 11, 2, 25, 0, 0, DateTimeKind.Utc), "Refine Campus Food Redistribution as Scrum master", "https://github.com", 1045 },
                    { 50135, "Commit", new DateTime(2026, 12, 14, 2, 6, 0, 0, DateTimeKind.Utc), "Implement Campus Food Redistribution core features", "https://github.com", 1046 },
                    { 50136, "Pull Request", new DateTime(2026, 12, 12, 2, 19, 0, 0, DateTimeKind.Utc), "Review Food Forward pull request", "https://github.com", 1046 },
                    { 50137, "Commit", new DateTime(2026, 12, 10, 2, 32, 0, 0, DateTimeKind.Utc), "Refine Campus Food Redistribution as developer", "https://github.com", 1046 },
                    { 50138, "Commit", new DateTime(2026, 12, 13, 2, 13, 0, 0, DateTimeKind.Utc), "Implement Campus Food Redistribution core features", "https://github.com", 1047 },
                    { 50139, "Pull Request", new DateTime(2026, 12, 11, 2, 26, 0, 0, DateTimeKind.Utc), "Review Food Forward pull request", "https://github.com", 1047 },
                    { 50140, "Commit", new DateTime(2026, 12, 9, 2, 39, 0, 0, DateTimeKind.Utc), "Refine Campus Food Redistribution as Designer", "https://github.com", 1047 },
                    { 50141, "Commit", new DateTime(2026, 12, 6, 2, 20, 0, 0, DateTimeKind.Utc), "Implement Open Research Discovery core features", "https://github.com", 1048 },
                    { 50142, "Pull Request", new DateTime(2026, 12, 4, 2, 33, 0, 0, DateTimeKind.Utc), "Review Data Bridge pull request", "https://github.com", 1048 },
                    { 50143, "Commit", new DateTime(2026, 12, 2, 2, 46, 0, 0, DateTimeKind.Utc), "Refine Open Research Discovery as Product Owner", "https://github.com", 1048 },
                    { 50144, "Commit", new DateTime(2026, 12, 11, 2, 27, 0, 0, DateTimeKind.Utc), "Implement Open Research Discovery core features", "https://github.com", 1049 },
                    { 50145, "Pull Request", new DateTime(2026, 12, 9, 2, 40, 0, 0, DateTimeKind.Utc), "Review Data Bridge pull request", "https://github.com", 1049 },
                    { 50146, "Commit", new DateTime(2026, 12, 7, 2, 53, 0, 0, DateTimeKind.Utc), "Refine Open Research Discovery as Scrum master", "https://github.com", 1049 },
                    { 50147, "Commit", new DateTime(2026, 12, 15, 2, 34, 0, 0, DateTimeKind.Utc), "Implement Open Research Discovery core features", "https://github.com", 1050 },
                    { 50148, "Pull Request", new DateTime(2026, 12, 13, 2, 47, 0, 0, DateTimeKind.Utc), "Review Data Bridge pull request", "https://github.com", 1050 },
                    { 50149, "Commit", new DateTime(2026, 12, 11, 2, 1, 0, 0, DateTimeKind.Utc), "Refine Open Research Discovery as developer", "https://github.com", 1050 },
                    { 50150, "Commit", new DateTime(2026, 12, 14, 2, 41, 0, 0, DateTimeKind.Utc), "Implement Open Research Discovery core features", "https://github.com", 1051 },
                    { 50151, "Pull Request", new DateTime(2026, 12, 12, 2, 54, 0, 0, DateTimeKind.Utc), "Review Data Bridge pull request", "https://github.com", 1051 },
                    { 50152, "Commit", new DateTime(2026, 12, 10, 2, 8, 0, 0, DateTimeKind.Utc), "Refine Open Research Discovery as Designer", "https://github.com", 1051 }
                });

            migrationBuilder.InsertData(
                table: "GitHubSyncStatuses",
                columns: new[] { "GitHubSyncStatusId", "ErrorMessage", "IsConnected", "LastSuccessfulSync", "LastSyncSuccessful", "UserId" },
                values: new object[,]
                {
                    { 70000, "", true, new DateTime(2026, 12, 16, 0, 57, 0, 0, DateTimeKind.Utc), true, 1001 },
                    { 70001, "", true, new DateTime(2026, 12, 16, 0, 58, 0, 0, DateTimeKind.Utc), true, 1002 },
                    { 70002, "", true, new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Utc), true, 1003 },
                    { 70003, "", true, new DateTime(2026, 12, 16, 0, 1, 0, 0, DateTimeKind.Utc), true, 1004 },
                    { 70004, "", true, new DateTime(2026, 12, 16, 0, 2, 0, 0, DateTimeKind.Utc), true, 1005 },
                    { 70005, "", true, new DateTime(2026, 12, 16, 0, 3, 0, 0, DateTimeKind.Utc), true, 1006 },
                    { 70006, "", true, new DateTime(2026, 12, 16, 0, 4, 0, 0, DateTimeKind.Utc), true, 1007 },
                    { 70007, "", true, new DateTime(2026, 12, 16, 0, 5, 0, 0, DateTimeKind.Utc), true, 1008 },
                    { 70008, "", true, new DateTime(2026, 12, 16, 0, 6, 0, 0, DateTimeKind.Utc), true, 1009 },
                    { 70009, "", true, new DateTime(2026, 12, 16, 0, 7, 0, 0, DateTimeKind.Utc), true, 1010 },
                    { 70010, "", true, new DateTime(2026, 12, 16, 0, 8, 0, 0, DateTimeKind.Utc), true, 1011 },
                    { 70011, "", true, new DateTime(2026, 12, 16, 0, 9, 0, 0, DateTimeKind.Utc), true, 1012 },
                    { 70012, "", true, new DateTime(2026, 12, 16, 0, 10, 0, 0, DateTimeKind.Utc), true, 1013 },
                    { 70013, "", true, new DateTime(2026, 12, 16, 0, 11, 0, 0, DateTimeKind.Utc), true, 1014 },
                    { 70014, "", true, new DateTime(2026, 12, 16, 0, 12, 0, 0, DateTimeKind.Utc), true, 1015 },
                    { 70015, "", true, new DateTime(2026, 12, 16, 0, 13, 0, 0, DateTimeKind.Utc), true, 1016 },
                    { 70016, "", true, new DateTime(2026, 12, 16, 0, 14, 0, 0, DateTimeKind.Utc), true, 1017 },
                    { 70017, "", true, new DateTime(2026, 12, 16, 0, 15, 0, 0, DateTimeKind.Utc), true, 1018 },
                    { 70018, "", true, new DateTime(2026, 12, 16, 0, 16, 0, 0, DateTimeKind.Utc), true, 1019 },
                    { 70019, "", true, new DateTime(2026, 12, 16, 0, 17, 0, 0, DateTimeKind.Utc), true, 1020 },
                    { 70020, "", true, new DateTime(2026, 12, 16, 0, 18, 0, 0, DateTimeKind.Utc), true, 1021 },
                    { 70021, "", true, new DateTime(2026, 12, 16, 0, 19, 0, 0, DateTimeKind.Utc), true, 1022 },
                    { 70022, "", true, new DateTime(2026, 12, 16, 0, 20, 0, 0, DateTimeKind.Utc), true, 1023 },
                    { 70023, "", true, new DateTime(2026, 12, 16, 0, 21, 0, 0, DateTimeKind.Utc), true, 1024 },
                    { 70024, "", true, new DateTime(2026, 12, 16, 0, 22, 0, 0, DateTimeKind.Utc), true, 1025 },
                    { 70025, "", true, new DateTime(2026, 12, 16, 0, 23, 0, 0, DateTimeKind.Utc), true, 1026 },
                    { 70026, "", true, new DateTime(2026, 12, 16, 0, 24, 0, 0, DateTimeKind.Utc), true, 1027 },
                    { 70027, "", true, new DateTime(2026, 12, 16, 0, 25, 0, 0, DateTimeKind.Utc), true, 1028 },
                    { 70028, "", true, new DateTime(2026, 12, 16, 0, 26, 0, 0, DateTimeKind.Utc), true, 1029 },
                    { 70029, "", true, new DateTime(2026, 12, 16, 0, 27, 0, 0, DateTimeKind.Utc), true, 1030 },
                    { 70030, "", true, new DateTime(2026, 12, 16, 0, 28, 0, 0, DateTimeKind.Utc), true, 1031 },
                    { 70031, "", true, new DateTime(2026, 12, 16, 0, 29, 0, 0, DateTimeKind.Utc), true, 1032 },
                    { 70032, "", true, new DateTime(2026, 12, 16, 0, 30, 0, 0, DateTimeKind.Utc), true, 1033 },
                    { 70033, "", true, new DateTime(2026, 12, 16, 0, 31, 0, 0, DateTimeKind.Utc), true, 1034 },
                    { 70034, "", true, new DateTime(2026, 12, 16, 0, 32, 0, 0, DateTimeKind.Utc), true, 1035 },
                    { 70035, "", true, new DateTime(2026, 12, 16, 0, 33, 0, 0, DateTimeKind.Utc), true, 1036 },
                    { 70036, "", true, new DateTime(2026, 12, 16, 0, 34, 0, 0, DateTimeKind.Utc), true, 1037 },
                    { 70037, "", true, new DateTime(2026, 12, 16, 0, 35, 0, 0, DateTimeKind.Utc), true, 1038 },
                    { 70038, "", true, new DateTime(2026, 12, 16, 0, 36, 0, 0, DateTimeKind.Utc), true, 1039 },
                    { 70039, "", true, new DateTime(2026, 12, 16, 0, 37, 0, 0, DateTimeKind.Utc), true, 1040 },
                    { 70040, "", true, new DateTime(2026, 12, 16, 0, 38, 0, 0, DateTimeKind.Utc), true, 1041 },
                    { 70041, "", true, new DateTime(2026, 12, 16, 0, 39, 0, 0, DateTimeKind.Utc), true, 1042 },
                    { 70042, "", true, new DateTime(2026, 12, 16, 0, 40, 0, 0, DateTimeKind.Utc), true, 1043 },
                    { 70043, "", true, new DateTime(2026, 12, 16, 0, 41, 0, 0, DateTimeKind.Utc), true, 1044 },
                    { 70044, "", true, new DateTime(2026, 12, 16, 0, 42, 0, 0, DateTimeKind.Utc), true, 1045 },
                    { 70045, "", true, new DateTime(2026, 12, 16, 0, 43, 0, 0, DateTimeKind.Utc), true, 1046 },
                    { 70046, "", true, new DateTime(2026, 12, 16, 0, 44, 0, 0, DateTimeKind.Utc), true, 1047 },
                    { 70047, "", true, new DateTime(2026, 12, 16, 0, 45, 0, 0, DateTimeKind.Utc), true, 1048 },
                    { 70048, "", true, new DateTime(2026, 12, 16, 0, 46, 0, 0, DateTimeKind.Utc), true, 1049 },
                    { 70049, "", true, new DateTime(2026, 12, 16, 0, 47, 0, 0, DateTimeKind.Utc), true, 1050 },
                    { 70050, "", true, new DateTime(2026, 12, 16, 0, 48, 0, 0, DateTimeKind.Utc), true, 1051 }
                });

            migrationBuilder.InsertData(
                table: "InactivityFollowUps",
                columns: new[] { "InactivityFollowUpId", "CreatedAt", "IsDismissed", "Note", "StudentId", "SupervisorId" },
                values: new object[,]
                {
                    { 90000, new DateTime(2026, 12, 15, 2, 57, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1001, 2001 },
                    { 90003, new DateTime(2026, 12, 15, 2, 1, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1004, 2002 },
                    { 90004, new DateTime(2026, 12, 15, 2, 2, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1005, 2002 },
                    { 90011, new DateTime(2026, 12, 15, 2, 9, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1012, 2001 },
                    { 90012, new DateTime(2026, 12, 15, 2, 10, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1013, 2001 },
                    { 90015, new DateTime(2026, 12, 15, 2, 13, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1016, 2002 },
                    { 90016, new DateTime(2026, 12, 15, 2, 14, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1017, 2002 },
                    { 90019, new DateTime(2026, 12, 15, 2, 17, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1020, 2001 },
                    { 90020, new DateTime(2026, 12, 15, 2, 18, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1021, 2001 },
                    { 90023, new DateTime(2026, 12, 15, 2, 21, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1024, 2002 },
                    { 90024, new DateTime(2026, 12, 15, 2, 22, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1025, 2002 },
                    { 90027, new DateTime(2026, 12, 15, 2, 25, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1028, 2001 },
                    { 90028, new DateTime(2026, 12, 15, 2, 26, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1029, 2001 },
                    { 90031, new DateTime(2026, 12, 15, 2, 29, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1032, 2002 },
                    { 90032, new DateTime(2026, 12, 15, 2, 30, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1033, 2002 },
                    { 90035, new DateTime(2026, 12, 15, 2, 33, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1036, 2001 },
                    { 90036, new DateTime(2026, 12, 15, 2, 34, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1037, 2001 },
                    { 90039, new DateTime(2026, 12, 15, 2, 37, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1040, 2002 },
                    { 90040, new DateTime(2026, 12, 15, 2, 38, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1041, 2002 },
                    { 90043, new DateTime(2026, 12, 15, 2, 41, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1044, 2001 },
                    { 90044, new DateTime(2026, 12, 15, 2, 42, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1045, 2001 },
                    { 90047, new DateTime(2026, 12, 15, 2, 45, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1048, 2002 },
                    { 90048, new DateTime(2026, 12, 15, 2, 46, 0, 0, DateTimeKind.Utc), false, "Demo follow-up: check in with the student about recent activity.", 1049, 2002 }
                });

            migrationBuilder.InsertData(
                table: "JiraActivities",
                columns: new[] { "JiraActivityId", "ActivityType", "OccurredAt", "TaskKey", "Title", "Url", "UserId" },
                values: new object[,]
                {
                    { 60000, "Assigned", new DateTime(2026, 12, 5, 2, 37, 0, 0, DateTimeKind.Utc), "ENG-13003", "Build Campus Solar Tracker workflow", "https://jira.example.com", 1001 },
                    { 60001, "Completed", new DateTime(2026, 12, 3, 2, 54, 0, 0, DateTimeKind.Utc), "ENG-13004", "Document Campus Solar Tracker acceptance criteria", "https://jira.example.com", 1001 },
                    { 60002, "Assigned", new DateTime(2026, 12, 1, 2, 12, 0, 0, DateTimeKind.Utc), "ENG-13005", "Test Green Energy Team deliverable", "https://jira.example.com", 1001 },
                    { 60003, "Assigned", new DateTime(2026, 12, 11, 2, 48, 0, 0, DateTimeKind.Utc), "ENG-13006", "Build Campus Solar Tracker workflow", "https://jira.example.com", 1002 },
                    { 60004, "Completed", new DateTime(2026, 12, 9, 2, 6, 0, 0, DateTimeKind.Utc), "ENG-13007", "Document Campus Solar Tracker acceptance criteria", "https://jira.example.com", 1002 },
                    { 60005, "Assigned", new DateTime(2026, 12, 7, 2, 23, 0, 0, DateTimeKind.Utc), "ENG-13008", "Test Green Energy Team deliverable", "https://jira.example.com", 1002 },
                    { 60006, "Assigned", new DateTime(2026, 12, 15, 2, 0, 0, 0, DateTimeKind.Utc), "ENG-13009", "Build Campus Solar Tracker workflow", "https://jira.example.com", 1003 },
                    { 60007, "Completed", new DateTime(2026, 12, 13, 2, 17, 0, 0, DateTimeKind.Utc), "ENG-13010", "Document Campus Solar Tracker acceptance criteria", "https://jira.example.com", 1003 },
                    { 60008, "Assigned", new DateTime(2026, 12, 11, 2, 34, 0, 0, DateTimeKind.Utc), "ENG-13011", "Test Green Energy Team deliverable", "https://jira.example.com", 1003 },
                    { 60009, "Assigned", new DateTime(2026, 12, 14, 2, 11, 0, 0, DateTimeKind.Utc), "ENG-13012", "Build Accessible Campus Map workflow", "https://jira.example.com", 1004 },
                    { 60010, "Completed", new DateTime(2026, 12, 12, 2, 28, 0, 0, DateTimeKind.Utc), "ENG-13013", "Document Accessible Campus Map acceptance criteria", "https://jira.example.com", 1004 },
                    { 60011, "Assigned", new DateTime(2026, 12, 10, 2, 45, 0, 0, DateTimeKind.Utc), "ENG-13014", "Test Access for All deliverable", "https://jira.example.com", 1004 },
                    { 60012, "Assigned", new DateTime(2026, 12, 7, 2, 22, 0, 0, DateTimeKind.Utc), "ENG-13015", "Build Accessible Campus Map workflow", "https://jira.example.com", 1005 },
                    { 60013, "Completed", new DateTime(2026, 12, 5, 2, 39, 0, 0, DateTimeKind.Utc), "ENG-13016", "Document Accessible Campus Map acceptance criteria", "https://jira.example.com", 1005 },
                    { 60014, "Assigned", new DateTime(2026, 12, 3, 2, 56, 0, 0, DateTimeKind.Utc), "ENG-13017", "Test Access for All deliverable", "https://jira.example.com", 1005 },
                    { 60015, "Assigned", new DateTime(2026, 12, 12, 2, 33, 0, 0, DateTimeKind.Utc), "ENG-13018", "Build Accessible Campus Map workflow", "https://jira.example.com", 1006 },
                    { 60016, "Completed", new DateTime(2026, 12, 10, 2, 50, 0, 0, DateTimeKind.Utc), "ENG-13019", "Document Accessible Campus Map acceptance criteria", "https://jira.example.com", 1006 },
                    { 60017, "Assigned", new DateTime(2026, 12, 8, 2, 8, 0, 0, DateTimeKind.Utc), "ENG-13020", "Test Access for All deliverable", "https://jira.example.com", 1006 },
                    { 60018, "Assigned", new DateTime(2026, 12, 11, 2, 44, 0, 0, DateTimeKind.Utc), "ENG-13021", "Build Student Portfolio Project workflow", "https://jira.example.com", 1007 },
                    { 60019, "Completed", new DateTime(2026, 12, 9, 2, 2, 0, 0, DateTimeKind.Utc), "ENG-13022", "Document Student Portfolio Project acceptance criteria", "https://jira.example.com", 1007 },
                    { 60020, "Assigned", new DateTime(2026, 12, 7, 2, 19, 0, 0, DateTimeKind.Utc), "ENG-13023", "Test Individual Project deliverable", "https://jira.example.com", 1007 },
                    { 60021, "Assigned", new DateTime(2026, 12, 15, 2, 55, 0, 0, DateTimeKind.Utc), "ENG-13024", "Build Student Portfolio Project workflow", "https://jira.example.com", 1008 },
                    { 60022, "Completed", new DateTime(2026, 12, 13, 2, 13, 0, 0, DateTimeKind.Utc), "ENG-13025", "Document Student Portfolio Project acceptance criteria", "https://jira.example.com", 1008 },
                    { 60023, "Assigned", new DateTime(2026, 12, 11, 2, 30, 0, 0, DateTimeKind.Utc), "ENG-13026", "Test Individual Project deliverable", "https://jira.example.com", 1008 },
                    { 60024, "Assigned", new DateTime(2026, 12, 6, 2, 7, 0, 0, DateTimeKind.Utc), "ENG-13027", "Build Student Portfolio Project workflow", "https://jira.example.com", 1009 },
                    { 60025, "Completed", new DateTime(2026, 12, 4, 2, 24, 0, 0, DateTimeKind.Utc), "ENG-13028", "Document Student Portfolio Project acceptance criteria", "https://jira.example.com", 1009 },
                    { 60026, "Assigned", new DateTime(2026, 12, 2, 2, 41, 0, 0, DateTimeKind.Utc), "ENG-13029", "Test Individual Project deliverable", "https://jira.example.com", 1009 },
                    { 60027, "Assigned", new DateTime(2026, 12, 13, 2, 18, 0, 0, DateTimeKind.Utc), "ENG-13030", "Build Student Portfolio Project workflow", "https://jira.example.com", 1010 },
                    { 60028, "Completed", new DateTime(2026, 12, 11, 2, 35, 0, 0, DateTimeKind.Utc), "ENG-13031", "Document Student Portfolio Project acceptance criteria", "https://jira.example.com", 1010 },
                    { 60029, "Assigned", new DateTime(2026, 12, 9, 2, 52, 0, 0, DateTimeKind.Utc), "ENG-13032", "Test Individual Project deliverable", "https://jira.example.com", 1010 },
                    { 60030, "Assigned", new DateTime(2026, 12, 12, 2, 29, 0, 0, DateTimeKind.Utc), "ENG-13033", "Build Student Portfolio Project workflow", "https://jira.example.com", 1011 },
                    { 60031, "Completed", new DateTime(2026, 12, 10, 2, 46, 0, 0, DateTimeKind.Utc), "ENG-13034", "Document Student Portfolio Project acceptance criteria", "https://jira.example.com", 1011 },
                    { 60032, "Assigned", new DateTime(2026, 12, 8, 2, 4, 0, 0, DateTimeKind.Utc), "ENG-13035", "Test Individual Project deliverable", "https://jira.example.com", 1011 },
                    { 60033, "Assigned", new DateTime(2026, 12, 11, 2, 40, 0, 0, DateTimeKind.Utc), "ENG-13036", "Build University Timetable Optimiser workflow", "https://jira.example.com", 1012 },
                    { 60034, "Completed", new DateTime(2026, 12, 9, 2, 57, 0, 0, DateTimeKind.Utc), "ENG-13037", "Document University Timetable Optimiser acceptance criteria", "https://jira.example.com", 1012 },
                    { 60035, "Assigned", new DateTime(2026, 12, 7, 2, 15, 0, 0, DateTimeKind.Utc), "ENG-13038", "Test Smart Schedule deliverable", "https://jira.example.com", 1012 },
                    { 60036, "Assigned", new DateTime(2026, 12, 5, 2, 51, 0, 0, DateTimeKind.Utc), "ENG-13039", "Build University Timetable Optimiser workflow", "https://jira.example.com", 1013 },
                    { 60037, "Completed", new DateTime(2026, 12, 3, 2, 9, 0, 0, DateTimeKind.Utc), "ENG-13040", "Document University Timetable Optimiser acceptance criteria", "https://jira.example.com", 1013 },
                    { 60038, "Assigned", new DateTime(2026, 12, 1, 2, 26, 0, 0, DateTimeKind.Utc), "ENG-13041", "Test Smart Schedule deliverable", "https://jira.example.com", 1013 },
                    { 60039, "Assigned", new DateTime(2026, 12, 14, 2, 3, 0, 0, DateTimeKind.Utc), "ENG-13042", "Build University Timetable Optimiser workflow", "https://jira.example.com", 1014 },
                    { 60040, "Completed", new DateTime(2026, 12, 12, 2, 20, 0, 0, DateTimeKind.Utc), "ENG-13043", "Document University Timetable Optimiser acceptance criteria", "https://jira.example.com", 1014 },
                    { 60041, "Assigned", new DateTime(2026, 12, 10, 2, 37, 0, 0, DateTimeKind.Utc), "ENG-13044", "Test Smart Schedule deliverable", "https://jira.example.com", 1014 },
                    { 60042, "Assigned", new DateTime(2026, 12, 13, 2, 14, 0, 0, DateTimeKind.Utc), "ENG-13045", "Build University Timetable Optimiser workflow", "https://jira.example.com", 1015 },
                    { 60043, "Completed", new DateTime(2026, 12, 11, 2, 31, 0, 0, DateTimeKind.Utc), "ENG-13046", "Document University Timetable Optimiser acceptance criteria", "https://jira.example.com", 1015 },
                    { 60044, "Assigned", new DateTime(2026, 12, 9, 2, 48, 0, 0, DateTimeKind.Utc), "ENG-13047", "Test Smart Schedule deliverable", "https://jira.example.com", 1015 },
                    { 60045, "Assigned", new DateTime(2026, 12, 12, 2, 25, 0, 0, DateTimeKind.Utc), "ENG-13048", "Build Student Wellbeing Insights workflow", "https://jira.example.com", 1016 },
                    { 60046, "Completed", new DateTime(2026, 12, 10, 2, 42, 0, 0, DateTimeKind.Utc), "ENG-13049", "Document Student Wellbeing Insights acceptance criteria", "https://jira.example.com", 1016 },
                    { 60047, "Assigned", new DateTime(2026, 12, 8, 2, 0, 0, 0, DateTimeKind.Utc), "ENG-13050", "Test Wellbeing Dashboard deliverable", "https://jira.example.com", 1016 },
                    { 60048, "Assigned", new DateTime(2026, 12, 7, 2, 36, 0, 0, DateTimeKind.Utc), "ENG-13051", "Build Student Wellbeing Insights workflow", "https://jira.example.com", 1017 },
                    { 60049, "Completed", new DateTime(2026, 12, 5, 2, 53, 0, 0, DateTimeKind.Utc), "ENG-13052", "Document Student Wellbeing Insights acceptance criteria", "https://jira.example.com", 1017 },
                    { 60050, "Assigned", new DateTime(2026, 12, 3, 2, 11, 0, 0, DateTimeKind.Utc), "ENG-13053", "Test Wellbeing Dashboard deliverable", "https://jira.example.com", 1017 },
                    { 60051, "Assigned", new DateTime(2026, 12, 15, 2, 47, 0, 0, DateTimeKind.Utc), "ENG-13054", "Build Student Wellbeing Insights workflow", "https://jira.example.com", 1018 },
                    { 60052, "Completed", new DateTime(2026, 12, 13, 2, 5, 0, 0, DateTimeKind.Utc), "ENG-13055", "Document Student Wellbeing Insights acceptance criteria", "https://jira.example.com", 1018 },
                    { 60053, "Assigned", new DateTime(2026, 12, 11, 2, 22, 0, 0, DateTimeKind.Utc), "ENG-13056", "Test Wellbeing Dashboard deliverable", "https://jira.example.com", 1018 },
                    { 60054, "Assigned", new DateTime(2026, 12, 14, 2, 58, 0, 0, DateTimeKind.Utc), "ENG-13057", "Build Student Wellbeing Insights workflow", "https://jira.example.com", 1019 },
                    { 60055, "Completed", new DateTime(2026, 12, 12, 2, 16, 0, 0, DateTimeKind.Utc), "ENG-13058", "Document Student Wellbeing Insights acceptance criteria", "https://jira.example.com", 1019 },
                    { 60056, "Assigned", new DateTime(2026, 12, 10, 2, 33, 0, 0, DateTimeKind.Utc), "ENG-13059", "Test Wellbeing Dashboard deliverable", "https://jira.example.com", 1019 },
                    { 60057, "Assigned", new DateTime(2026, 12, 13, 2, 10, 0, 0, DateTimeKind.Utc), "ENG-13060", "Build Library Capacity Monitor workflow", "https://jira.example.com", 1020 },
                    { 60058, "Completed", new DateTime(2026, 12, 11, 2, 27, 0, 0, DateTimeKind.Utc), "ENG-13061", "Document Library Capacity Monitor acceptance criteria", "https://jira.example.com", 1020 },
                    { 60059, "Assigned", new DateTime(2026, 12, 9, 2, 44, 0, 0, DateTimeKind.Utc), "ENG-13062", "Test Library Pulse deliverable", "https://jira.example.com", 1020 },
                    { 60060, "Assigned", new DateTime(2026, 12, 6, 2, 21, 0, 0, DateTimeKind.Utc), "ENG-13063", "Build Library Capacity Monitor workflow", "https://jira.example.com", 1021 },
                    { 60061, "Completed", new DateTime(2026, 12, 4, 2, 38, 0, 0, DateTimeKind.Utc), "ENG-13064", "Document Library Capacity Monitor acceptance criteria", "https://jira.example.com", 1021 },
                    { 60062, "Assigned", new DateTime(2026, 12, 2, 2, 55, 0, 0, DateTimeKind.Utc), "ENG-13065", "Test Library Pulse deliverable", "https://jira.example.com", 1021 },
                    { 60063, "Assigned", new DateTime(2026, 12, 11, 2, 32, 0, 0, DateTimeKind.Utc), "ENG-13066", "Build Library Capacity Monitor workflow", "https://jira.example.com", 1022 },
                    { 60064, "Completed", new DateTime(2026, 12, 9, 2, 49, 0, 0, DateTimeKind.Utc), "ENG-13067", "Document Library Capacity Monitor acceptance criteria", "https://jira.example.com", 1022 },
                    { 60065, "Assigned", new DateTime(2026, 12, 7, 2, 7, 0, 0, DateTimeKind.Utc), "ENG-13068", "Test Library Pulse deliverable", "https://jira.example.com", 1022 },
                    { 60066, "Assigned", new DateTime(2026, 12, 15, 2, 43, 0, 0, DateTimeKind.Utc), "ENG-13069", "Build Library Capacity Monitor workflow", "https://jira.example.com", 1023 },
                    { 60067, "Completed", new DateTime(2026, 12, 13, 2, 1, 0, 0, DateTimeKind.Utc), "ENG-13070", "Document Library Capacity Monitor acceptance criteria", "https://jira.example.com", 1023 },
                    { 60068, "Assigned", new DateTime(2026, 12, 11, 2, 18, 0, 0, DateTimeKind.Utc), "ENG-13071", "Test Library Pulse deliverable", "https://jira.example.com", 1023 },
                    { 60069, "Assigned", new DateTime(2026, 12, 14, 2, 54, 0, 0, DateTimeKind.Utc), "ENG-13072", "Build Green Commute Planner workflow", "https://jira.example.com", 1024 },
                    { 60070, "Completed", new DateTime(2026, 12, 12, 2, 12, 0, 0, DateTimeKind.Utc), "ENG-13073", "Document Green Commute Planner acceptance criteria", "https://jira.example.com", 1024 },
                    { 60071, "Assigned", new DateTime(2026, 12, 10, 2, 29, 0, 0, DateTimeKind.Utc), "ENG-13074", "Test Travel Smart deliverable", "https://jira.example.com", 1024 },
                    { 60072, "Assigned", new DateTime(2026, 12, 5, 2, 6, 0, 0, DateTimeKind.Utc), "ENG-13075", "Build Green Commute Planner workflow", "https://jira.example.com", 1025 },
                    { 60073, "Completed", new DateTime(2026, 12, 3, 2, 23, 0, 0, DateTimeKind.Utc), "ENG-13076", "Document Green Commute Planner acceptance criteria", "https://jira.example.com", 1025 },
                    { 60074, "Assigned", new DateTime(2026, 12, 1, 2, 40, 0, 0, DateTimeKind.Utc), "ENG-13077", "Test Travel Smart deliverable", "https://jira.example.com", 1025 },
                    { 60075, "Assigned", new DateTime(2026, 12, 12, 2, 17, 0, 0, DateTimeKind.Utc), "ENG-13078", "Build Green Commute Planner workflow", "https://jira.example.com", 1026 },
                    { 60076, "Completed", new DateTime(2026, 12, 10, 2, 34, 0, 0, DateTimeKind.Utc), "ENG-13079", "Document Green Commute Planner acceptance criteria", "https://jira.example.com", 1026 },
                    { 60077, "Assigned", new DateTime(2026, 12, 8, 2, 51, 0, 0, DateTimeKind.Utc), "ENG-13080", "Test Travel Smart deliverable", "https://jira.example.com", 1026 },
                    { 60078, "Assigned", new DateTime(2026, 12, 11, 2, 28, 0, 0, DateTimeKind.Utc), "ENG-13081", "Build Green Commute Planner workflow", "https://jira.example.com", 1027 },
                    { 60079, "Completed", new DateTime(2026, 12, 9, 2, 45, 0, 0, DateTimeKind.Utc), "ENG-13082", "Document Green Commute Planner acceptance criteria", "https://jira.example.com", 1027 },
                    { 60080, "Assigned", new DateTime(2026, 12, 7, 2, 3, 0, 0, DateTimeKind.Utc), "ENG-13083", "Test Travel Smart deliverable", "https://jira.example.com", 1027 },
                    { 60081, "Assigned", new DateTime(2026, 12, 15, 2, 39, 0, 0, DateTimeKind.Utc), "ENG-13084", "Build Peer Programming Network workflow", "https://jira.example.com", 1028 },
                    { 60082, "Completed", new DateTime(2026, 12, 13, 2, 56, 0, 0, DateTimeKind.Utc), "ENG-13085", "Document Peer Programming Network acceptance criteria", "https://jira.example.com", 1028 },
                    { 60083, "Assigned", new DateTime(2026, 12, 11, 2, 14, 0, 0, DateTimeKind.Utc), "ENG-13086", "Test Code Mentors deliverable", "https://jira.example.com", 1028 },
                    { 60084, "Assigned", new DateTime(2026, 12, 7, 2, 50, 0, 0, DateTimeKind.Utc), "ENG-13087", "Build Peer Programming Network workflow", "https://jira.example.com", 1029 },
                    { 60085, "Completed", new DateTime(2026, 12, 5, 2, 8, 0, 0, DateTimeKind.Utc), "ENG-13088", "Document Peer Programming Network acceptance criteria", "https://jira.example.com", 1029 },
                    { 60086, "Assigned", new DateTime(2026, 12, 3, 2, 25, 0, 0, DateTimeKind.Utc), "ENG-13089", "Test Code Mentors deliverable", "https://jira.example.com", 1029 },
                    { 60087, "Assigned", new DateTime(2026, 12, 13, 2, 2, 0, 0, DateTimeKind.Utc), "ENG-13090", "Build Peer Programming Network workflow", "https://jira.example.com", 1030 },
                    { 60088, "Completed", new DateTime(2026, 12, 11, 2, 19, 0, 0, DateTimeKind.Utc), "ENG-13091", "Document Peer Programming Network acceptance criteria", "https://jira.example.com", 1030 },
                    { 60089, "Assigned", new DateTime(2026, 12, 9, 2, 36, 0, 0, DateTimeKind.Utc), "ENG-13092", "Test Code Mentors deliverable", "https://jira.example.com", 1030 },
                    { 60090, "Assigned", new DateTime(2026, 12, 12, 2, 13, 0, 0, DateTimeKind.Utc), "ENG-13093", "Build Peer Programming Network workflow", "https://jira.example.com", 1031 },
                    { 60091, "Completed", new DateTime(2026, 12, 10, 2, 30, 0, 0, DateTimeKind.Utc), "ENG-13094", "Document Peer Programming Network acceptance criteria", "https://jira.example.com", 1031 },
                    { 60092, "Assigned", new DateTime(2026, 12, 8, 2, 47, 0, 0, DateTimeKind.Utc), "ENG-13095", "Test Code Mentors deliverable", "https://jira.example.com", 1031 },
                    { 60093, "Assigned", new DateTime(2026, 12, 11, 2, 24, 0, 0, DateTimeKind.Utc), "ENG-13096", "Build Campus Events Platform workflow", "https://jira.example.com", 1032 },
                    { 60094, "Completed", new DateTime(2026, 12, 9, 2, 41, 0, 0, DateTimeKind.Utc), "ENG-13097", "Document Campus Events Platform acceptance criteria", "https://jira.example.com", 1032 },
                    { 60095, "Assigned", new DateTime(2026, 12, 7, 2, 58, 0, 0, DateTimeKind.Utc), "ENG-13098", "Test Event Horizon deliverable", "https://jira.example.com", 1032 },
                    { 60096, "Assigned", new DateTime(2026, 12, 6, 2, 35, 0, 0, DateTimeKind.Utc), "ENG-13099", "Build Campus Events Platform workflow", "https://jira.example.com", 1033 },
                    { 60097, "Completed", new DateTime(2026, 12, 4, 2, 52, 0, 0, DateTimeKind.Utc), "ENG-13100", "Document Campus Events Platform acceptance criteria", "https://jira.example.com", 1033 },
                    { 60098, "Assigned", new DateTime(2026, 12, 2, 2, 10, 0, 0, DateTimeKind.Utc), "ENG-13101", "Test Event Horizon deliverable", "https://jira.example.com", 1033 },
                    { 60099, "Assigned", new DateTime(2026, 12, 14, 2, 46, 0, 0, DateTimeKind.Utc), "ENG-13102", "Build Campus Events Platform workflow", "https://jira.example.com", 1034 },
                    { 60100, "Completed", new DateTime(2026, 12, 12, 2, 4, 0, 0, DateTimeKind.Utc), "ENG-13103", "Document Campus Events Platform acceptance criteria", "https://jira.example.com", 1034 },
                    { 60101, "Assigned", new DateTime(2026, 12, 10, 2, 21, 0, 0, DateTimeKind.Utc), "ENG-13104", "Test Event Horizon deliverable", "https://jira.example.com", 1034 },
                    { 60102, "Assigned", new DateTime(2026, 12, 13, 2, 57, 0, 0, DateTimeKind.Utc), "ENG-13105", "Build Campus Events Platform workflow", "https://jira.example.com", 1035 },
                    { 60103, "Completed", new DateTime(2026, 12, 11, 2, 15, 0, 0, DateTimeKind.Utc), "ENG-13106", "Document Campus Events Platform acceptance criteria", "https://jira.example.com", 1035 },
                    { 60104, "Assigned", new DateTime(2026, 12, 9, 2, 32, 0, 0, DateTimeKind.Utc), "ENG-13107", "Test Event Horizon deliverable", "https://jira.example.com", 1035 },
                    { 60105, "Assigned", new DateTime(2026, 12, 12, 2, 9, 0, 0, DateTimeKind.Utc), "ENG-13108", "Build Student Materials Exchange workflow", "https://jira.example.com", 1036 },
                    { 60106, "Completed", new DateTime(2026, 12, 10, 2, 26, 0, 0, DateTimeKind.Utc), "ENG-13109", "Document Student Materials Exchange acceptance criteria", "https://jira.example.com", 1036 },
                    { 60107, "Assigned", new DateTime(2026, 12, 8, 2, 43, 0, 0, DateTimeKind.Utc), "ENG-13110", "Test Resource Reuse deliverable", "https://jira.example.com", 1036 },
                    { 60108, "Assigned", new DateTime(2026, 12, 5, 2, 20, 0, 0, DateTimeKind.Utc), "ENG-13111", "Build Student Materials Exchange workflow", "https://jira.example.com", 1037 },
                    { 60109, "Completed", new DateTime(2026, 12, 3, 2, 37, 0, 0, DateTimeKind.Utc), "ENG-13112", "Document Student Materials Exchange acceptance criteria", "https://jira.example.com", 1037 },
                    { 60110, "Assigned", new DateTime(2026, 12, 1, 2, 54, 0, 0, DateTimeKind.Utc), "ENG-13113", "Test Resource Reuse deliverable", "https://jira.example.com", 1037 },
                    { 60111, "Assigned", new DateTime(2026, 12, 15, 2, 31, 0, 0, DateTimeKind.Utc), "ENG-13114", "Build Student Materials Exchange workflow", "https://jira.example.com", 1038 },
                    { 60112, "Completed", new DateTime(2026, 12, 13, 2, 48, 0, 0, DateTimeKind.Utc), "ENG-13115", "Document Student Materials Exchange acceptance criteria", "https://jira.example.com", 1038 },
                    { 60113, "Assigned", new DateTime(2026, 12, 11, 2, 6, 0, 0, DateTimeKind.Utc), "ENG-13116", "Test Resource Reuse deliverable", "https://jira.example.com", 1038 },
                    { 60114, "Assigned", new DateTime(2026, 12, 14, 2, 42, 0, 0, DateTimeKind.Utc), "ENG-13117", "Build Student Materials Exchange workflow", "https://jira.example.com", 1039 },
                    { 60115, "Completed", new DateTime(2026, 12, 12, 2, 0, 0, 0, DateTimeKind.Utc), "ENG-13118", "Document Student Materials Exchange acceptance criteria", "https://jira.example.com", 1039 },
                    { 60116, "Assigned", new DateTime(2026, 12, 10, 2, 17, 0, 0, DateTimeKind.Utc), "ENG-13119", "Test Resource Reuse deliverable", "https://jira.example.com", 1039 },
                    { 60117, "Assigned", new DateTime(2026, 12, 13, 2, 53, 0, 0, DateTimeKind.Utc), "ENG-13120", "Build Campus Cyber Awareness workflow", "https://jira.example.com", 1040 },
                    { 60118, "Completed", new DateTime(2026, 12, 11, 2, 11, 0, 0, DateTimeKind.Utc), "ENG-13121", "Document Campus Cyber Awareness acceptance criteria", "https://jira.example.com", 1040 },
                    { 60119, "Assigned", new DateTime(2026, 12, 9, 2, 28, 0, 0, DateTimeKind.Utc), "ENG-13122", "Test Security Sentinel deliverable", "https://jira.example.com", 1040 },
                    { 60120, "Assigned", new DateTime(2026, 12, 7, 2, 5, 0, 0, DateTimeKind.Utc), "ENG-13123", "Build Campus Cyber Awareness workflow", "https://jira.example.com", 1041 },
                    { 60121, "Completed", new DateTime(2026, 12, 5, 2, 22, 0, 0, DateTimeKind.Utc), "ENG-13124", "Document Campus Cyber Awareness acceptance criteria", "https://jira.example.com", 1041 },
                    { 60122, "Assigned", new DateTime(2026, 12, 3, 2, 39, 0, 0, DateTimeKind.Utc), "ENG-13125", "Test Security Sentinel deliverable", "https://jira.example.com", 1041 },
                    { 60123, "Assigned", new DateTime(2026, 12, 11, 2, 16, 0, 0, DateTimeKind.Utc), "ENG-13126", "Build Campus Cyber Awareness workflow", "https://jira.example.com", 1042 },
                    { 60124, "Completed", new DateTime(2026, 12, 9, 2, 33, 0, 0, DateTimeKind.Utc), "ENG-13127", "Document Campus Cyber Awareness acceptance criteria", "https://jira.example.com", 1042 },
                    { 60125, "Assigned", new DateTime(2026, 12, 7, 2, 50, 0, 0, DateTimeKind.Utc), "ENG-13128", "Test Security Sentinel deliverable", "https://jira.example.com", 1042 },
                    { 60126, "Assigned", new DateTime(2026, 12, 15, 2, 27, 0, 0, DateTimeKind.Utc), "ENG-13129", "Build Campus Cyber Awareness workflow", "https://jira.example.com", 1043 },
                    { 60127, "Completed", new DateTime(2026, 12, 13, 2, 44, 0, 0, DateTimeKind.Utc), "ENG-13130", "Document Campus Cyber Awareness acceptance criteria", "https://jira.example.com", 1043 },
                    { 60128, "Assigned", new DateTime(2026, 12, 11, 2, 2, 0, 0, DateTimeKind.Utc), "ENG-13131", "Test Security Sentinel deliverable", "https://jira.example.com", 1043 },
                    { 60129, "Assigned", new DateTime(2026, 12, 14, 2, 38, 0, 0, DateTimeKind.Utc), "ENG-13132", "Build Campus Food Redistribution workflow", "https://jira.example.com", 1044 },
                    { 60130, "Completed", new DateTime(2026, 12, 12, 2, 55, 0, 0, DateTimeKind.Utc), "ENG-13133", "Document Campus Food Redistribution acceptance criteria", "https://jira.example.com", 1044 },
                    { 60131, "Assigned", new DateTime(2026, 12, 10, 2, 13, 0, 0, DateTimeKind.Utc), "ENG-13134", "Test Food Forward deliverable", "https://jira.example.com", 1044 },
                    { 60132, "Assigned", new DateTime(2026, 12, 6, 2, 49, 0, 0, DateTimeKind.Utc), "ENG-13135", "Build Campus Food Redistribution workflow", "https://jira.example.com", 1045 },
                    { 60133, "Completed", new DateTime(2026, 12, 4, 2, 7, 0, 0, DateTimeKind.Utc), "ENG-13136", "Document Campus Food Redistribution acceptance criteria", "https://jira.example.com", 1045 },
                    { 60134, "Assigned", new DateTime(2026, 12, 2, 2, 24, 0, 0, DateTimeKind.Utc), "ENG-13137", "Test Food Forward deliverable", "https://jira.example.com", 1045 },
                    { 60135, "Assigned", new DateTime(2026, 12, 12, 2, 1, 0, 0, DateTimeKind.Utc), "ENG-13138", "Build Campus Food Redistribution workflow", "https://jira.example.com", 1046 },
                    { 60136, "Completed", new DateTime(2026, 12, 10, 2, 18, 0, 0, DateTimeKind.Utc), "ENG-13139", "Document Campus Food Redistribution acceptance criteria", "https://jira.example.com", 1046 },
                    { 60137, "Assigned", new DateTime(2026, 12, 8, 2, 35, 0, 0, DateTimeKind.Utc), "ENG-13140", "Test Food Forward deliverable", "https://jira.example.com", 1046 },
                    { 60138, "Assigned", new DateTime(2026, 12, 11, 2, 12, 0, 0, DateTimeKind.Utc), "ENG-13141", "Build Campus Food Redistribution workflow", "https://jira.example.com", 1047 },
                    { 60139, "Completed", new DateTime(2026, 12, 9, 2, 29, 0, 0, DateTimeKind.Utc), "ENG-13142", "Document Campus Food Redistribution acceptance criteria", "https://jira.example.com", 1047 },
                    { 60140, "Assigned", new DateTime(2026, 12, 7, 2, 46, 0, 0, DateTimeKind.Utc), "ENG-13143", "Test Food Forward deliverable", "https://jira.example.com", 1047 },
                    { 60141, "Assigned", new DateTime(2026, 12, 15, 2, 23, 0, 0, DateTimeKind.Utc), "ENG-13144", "Build Open Research Discovery workflow", "https://jira.example.com", 1048 },
                    { 60142, "Completed", new DateTime(2026, 12, 13, 2, 40, 0, 0, DateTimeKind.Utc), "ENG-13145", "Document Open Research Discovery acceptance criteria", "https://jira.example.com", 1048 },
                    { 60143, "Assigned", new DateTime(2026, 12, 11, 2, 57, 0, 0, DateTimeKind.Utc), "ENG-13146", "Test Data Bridge deliverable", "https://jira.example.com", 1048 },
                    { 60144, "Assigned", new DateTime(2026, 12, 5, 2, 34, 0, 0, DateTimeKind.Utc), "ENG-13147", "Build Open Research Discovery workflow", "https://jira.example.com", 1049 },
                    { 60145, "Completed", new DateTime(2026, 12, 3, 2, 51, 0, 0, DateTimeKind.Utc), "ENG-13148", "Document Open Research Discovery acceptance criteria", "https://jira.example.com", 1049 },
                    { 60146, "Assigned", new DateTime(2026, 12, 1, 2, 9, 0, 0, DateTimeKind.Utc), "ENG-13149", "Test Data Bridge deliverable", "https://jira.example.com", 1049 },
                    { 60147, "Assigned", new DateTime(2026, 12, 13, 2, 45, 0, 0, DateTimeKind.Utc), "ENG-13150", "Build Open Research Discovery workflow", "https://jira.example.com", 1050 },
                    { 60148, "Completed", new DateTime(2026, 12, 11, 2, 3, 0, 0, DateTimeKind.Utc), "ENG-13151", "Document Open Research Discovery acceptance criteria", "https://jira.example.com", 1050 },
                    { 60149, "Assigned", new DateTime(2026, 12, 9, 2, 20, 0, 0, DateTimeKind.Utc), "ENG-13152", "Test Data Bridge deliverable", "https://jira.example.com", 1050 },
                    { 60150, "Assigned", new DateTime(2026, 12, 12, 2, 56, 0, 0, DateTimeKind.Utc), "ENG-13153", "Build Open Research Discovery workflow", "https://jira.example.com", 1051 },
                    { 60151, "Completed", new DateTime(2026, 12, 10, 2, 14, 0, 0, DateTimeKind.Utc), "ENG-13154", "Document Open Research Discovery acceptance criteria", "https://jira.example.com", 1051 },
                    { 60152, "Assigned", new DateTime(2026, 12, 8, 2, 31, 0, 0, DateTimeKind.Utc), "ENG-13155", "Test Data Bridge deliverable", "https://jira.example.com", 1051 }
                });

            migrationBuilder.InsertData(
                table: "JiraSyncStatuses",
                columns: new[] { "JiraSyncStatusId", "ErrorMessage", "IsConnected", "LastSuccessfulSync", "LastSyncSuccessful", "UserId" },
                values: new object[,]
                {
                    { 80000, "", true, new DateTime(2026, 12, 16, 0, 21, 0, 0, DateTimeKind.Utc), true, 1001 },
                    { 80001, "", true, new DateTime(2026, 12, 16, 0, 22, 0, 0, DateTimeKind.Utc), true, 1002 },
                    { 80002, "", true, new DateTime(2026, 12, 16, 0, 23, 0, 0, DateTimeKind.Utc), true, 1003 },
                    { 80003, "", true, new DateTime(2026, 12, 16, 0, 24, 0, 0, DateTimeKind.Utc), true, 1004 },
                    { 80004, "", true, new DateTime(2026, 12, 16, 0, 25, 0, 0, DateTimeKind.Utc), true, 1005 },
                    { 80005, "", true, new DateTime(2026, 12, 16, 0, 26, 0, 0, DateTimeKind.Utc), true, 1006 },
                    { 80006, "", true, new DateTime(2026, 12, 16, 0, 27, 0, 0, DateTimeKind.Utc), true, 1007 },
                    { 80007, "", true, new DateTime(2026, 12, 16, 0, 28, 0, 0, DateTimeKind.Utc), true, 1008 },
                    { 80008, "", true, new DateTime(2026, 12, 16, 0, 29, 0, 0, DateTimeKind.Utc), true, 1009 },
                    { 80009, "", true, new DateTime(2026, 12, 16, 0, 30, 0, 0, DateTimeKind.Utc), true, 1010 },
                    { 80010, "", true, new DateTime(2026, 12, 16, 0, 31, 0, 0, DateTimeKind.Utc), true, 1011 },
                    { 80011, "", true, new DateTime(2026, 12, 16, 0, 32, 0, 0, DateTimeKind.Utc), true, 1012 },
                    { 80012, "", true, new DateTime(2026, 12, 16, 0, 33, 0, 0, DateTimeKind.Utc), true, 1013 },
                    { 80013, "", true, new DateTime(2026, 12, 16, 0, 34, 0, 0, DateTimeKind.Utc), true, 1014 },
                    { 80014, "", true, new DateTime(2026, 12, 16, 0, 35, 0, 0, DateTimeKind.Utc), true, 1015 },
                    { 80015, "", true, new DateTime(2026, 12, 16, 0, 36, 0, 0, DateTimeKind.Utc), true, 1016 },
                    { 80016, "", true, new DateTime(2026, 12, 16, 0, 37, 0, 0, DateTimeKind.Utc), true, 1017 },
                    { 80017, "", true, new DateTime(2026, 12, 16, 0, 38, 0, 0, DateTimeKind.Utc), true, 1018 },
                    { 80018, "", true, new DateTime(2026, 12, 16, 0, 39, 0, 0, DateTimeKind.Utc), true, 1019 },
                    { 80019, "", true, new DateTime(2026, 12, 16, 0, 40, 0, 0, DateTimeKind.Utc), true, 1020 },
                    { 80020, "", true, new DateTime(2026, 12, 16, 0, 41, 0, 0, DateTimeKind.Utc), true, 1021 },
                    { 80021, "", true, new DateTime(2026, 12, 16, 0, 42, 0, 0, DateTimeKind.Utc), true, 1022 },
                    { 80022, "", true, new DateTime(2026, 12, 16, 0, 43, 0, 0, DateTimeKind.Utc), true, 1023 },
                    { 80023, "", true, new DateTime(2026, 12, 16, 0, 44, 0, 0, DateTimeKind.Utc), true, 1024 },
                    { 80024, "", true, new DateTime(2026, 12, 16, 0, 45, 0, 0, DateTimeKind.Utc), true, 1025 },
                    { 80025, "", true, new DateTime(2026, 12, 16, 0, 46, 0, 0, DateTimeKind.Utc), true, 1026 },
                    { 80026, "", true, new DateTime(2026, 12, 16, 0, 47, 0, 0, DateTimeKind.Utc), true, 1027 },
                    { 80027, "", true, new DateTime(2026, 12, 16, 0, 48, 0, 0, DateTimeKind.Utc), true, 1028 },
                    { 80028, "", true, new DateTime(2026, 12, 16, 0, 49, 0, 0, DateTimeKind.Utc), true, 1029 },
                    { 80029, "", true, new DateTime(2026, 12, 16, 0, 50, 0, 0, DateTimeKind.Utc), true, 1030 },
                    { 80030, "", true, new DateTime(2026, 12, 16, 0, 51, 0, 0, DateTimeKind.Utc), true, 1031 },
                    { 80031, "", true, new DateTime(2026, 12, 16, 0, 52, 0, 0, DateTimeKind.Utc), true, 1032 },
                    { 80032, "", true, new DateTime(2026, 12, 16, 0, 53, 0, 0, DateTimeKind.Utc), true, 1033 },
                    { 80033, "", true, new DateTime(2026, 12, 16, 0, 54, 0, 0, DateTimeKind.Utc), true, 1034 },
                    { 80034, "", true, new DateTime(2026, 12, 16, 0, 55, 0, 0, DateTimeKind.Utc), true, 1035 },
                    { 80035, "", true, new DateTime(2026, 12, 16, 0, 56, 0, 0, DateTimeKind.Utc), true, 1036 },
                    { 80036, "", true, new DateTime(2026, 12, 16, 0, 57, 0, 0, DateTimeKind.Utc), true, 1037 },
                    { 80037, "", true, new DateTime(2026, 12, 16, 0, 58, 0, 0, DateTimeKind.Utc), true, 1038 },
                    { 80038, "", true, new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Utc), true, 1039 },
                    { 80039, "", true, new DateTime(2026, 12, 16, 0, 1, 0, 0, DateTimeKind.Utc), true, 1040 },
                    { 80040, "", true, new DateTime(2026, 12, 16, 0, 2, 0, 0, DateTimeKind.Utc), true, 1041 },
                    { 80041, "", true, new DateTime(2026, 12, 16, 0, 3, 0, 0, DateTimeKind.Utc), true, 1042 },
                    { 80042, "", true, new DateTime(2026, 12, 16, 0, 4, 0, 0, DateTimeKind.Utc), true, 1043 },
                    { 80043, "", true, new DateTime(2026, 12, 16, 0, 5, 0, 0, DateTimeKind.Utc), true, 1044 },
                    { 80044, "", true, new DateTime(2026, 12, 16, 0, 6, 0, 0, DateTimeKind.Utc), true, 1045 },
                    { 80045, "", true, new DateTime(2026, 12, 16, 0, 7, 0, 0, DateTimeKind.Utc), true, 1046 },
                    { 80046, "", true, new DateTime(2026, 12, 16, 0, 8, 0, 0, DateTimeKind.Utc), true, 1047 },
                    { 80047, "", true, new DateTime(2026, 12, 16, 0, 9, 0, 0, DateTimeKind.Utc), true, 1048 },
                    { 80048, "", true, new DateTime(2026, 12, 16, 0, 10, 0, 0, DateTimeKind.Utc), true, 1049 },
                    { 80049, "", true, new DateTime(2026, 12, 16, 0, 11, 0, 0, DateTimeKind.Utc), true, 1050 },
                    { 80050, "", true, new DateTime(2026, 12, 16, 0, 12, 0, 0, DateTimeKind.Utc), true, 1051 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50000);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50001);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50002);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50003);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50004);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50005);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50006);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50007);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50008);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50009);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50010);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50011);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50012);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50013);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50014);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50015);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50016);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50017);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50018);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50019);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50020);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50021);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50022);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50023);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50024);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50025);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50026);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50027);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50028);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50029);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50030);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50031);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50032);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50033);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50034);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50035);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50036);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50037);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50038);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50039);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50040);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50041);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50042);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50043);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50044);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50045);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50046);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50047);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50048);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50049);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50050);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50051);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50052);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50053);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50054);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50055);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50056);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50057);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50058);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50059);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50060);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50061);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50062);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50063);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50064);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50065);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50066);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50067);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50068);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50069);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50070);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50071);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50072);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50073);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50074);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50075);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50076);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50077);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50078);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50079);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50080);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50081);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50082);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50083);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50084);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50085);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50086);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50087);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50088);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50089);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50090);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50091);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50092);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50093);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50094);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50095);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50096);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50097);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50098);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50099);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50100);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50101);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50102);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50103);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50104);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50105);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50106);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50107);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50108);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50109);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50110);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50111);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50112);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50113);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50114);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50115);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50116);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50117);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50118);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50119);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50120);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50121);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50122);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50123);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50124);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50125);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50126);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50127);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50128);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50129);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50130);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50131);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50132);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50133);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50134);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50135);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50136);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50137);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50138);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50139);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50140);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50141);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50142);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50143);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50144);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50145);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50146);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50147);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50148);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50149);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50150);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50151);

            migrationBuilder.DeleteData(
                table: "GitHubActivities",
                keyColumn: "GitHubActivityId",
                keyValue: 50152);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70000);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70001);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70002);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70003);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70004);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70005);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70006);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70007);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70008);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70009);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70010);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70011);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70012);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70013);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70014);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70015);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70016);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70017);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70018);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70019);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70020);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70021);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70022);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70023);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70024);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70025);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70026);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70027);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70028);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70029);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70030);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70031);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70032);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70033);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70034);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70035);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70036);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70037);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70038);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70039);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70040);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70041);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70042);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70043);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70044);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70045);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70046);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70047);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70048);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70049);

            migrationBuilder.DeleteData(
                table: "GitHubSyncStatuses",
                keyColumn: "GitHubSyncStatusId",
                keyValue: 70050);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90000);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90003);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90004);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90011);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90012);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90015);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90016);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90019);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90020);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90023);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90024);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90027);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90028);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90031);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90032);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90035);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90036);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90039);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90040);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90043);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90044);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90047);

            migrationBuilder.DeleteData(
                table: "InactivityFollowUps",
                keyColumn: "InactivityFollowUpId",
                keyValue: 90048);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60000);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60001);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60002);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60003);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60004);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60005);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60006);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60007);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60008);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60009);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60010);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60011);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60012);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60013);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60014);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60015);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60016);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60017);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60018);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60019);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60020);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60021);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60022);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60023);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60024);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60025);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60026);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60027);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60028);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60029);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60030);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60031);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60032);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60033);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60034);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60035);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60036);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60037);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60038);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60039);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60040);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60041);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60042);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60043);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60044);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60045);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60046);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60047);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60048);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60049);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60050);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60051);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60052);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60053);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60054);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60055);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60056);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60057);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60058);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60059);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60060);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60061);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60062);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60063);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60064);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60065);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60066);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60067);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60068);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60069);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60070);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60071);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60072);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60073);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60074);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60075);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60076);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60077);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60078);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60079);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60080);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60081);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60082);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60083);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60084);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60085);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60086);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60087);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60088);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60089);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60090);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60091);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60092);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60093);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60094);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60095);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60096);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60097);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60098);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60099);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60100);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60101);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60102);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60103);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60104);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60105);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60106);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60107);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60108);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60109);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60110);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60111);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60112);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60113);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60114);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60115);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60116);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60117);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60118);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60119);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60120);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60121);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60122);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60123);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60124);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60125);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60126);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60127);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60128);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60129);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60130);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60131);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60132);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60133);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60134);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60135);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60136);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60137);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60138);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60139);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60140);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60141);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60142);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60143);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60144);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60145);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60146);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60147);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60148);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60149);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60150);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60151);

            migrationBuilder.DeleteData(
                table: "JiraActivities",
                keyColumn: "JiraActivityId",
                keyValue: 60152);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80000);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80001);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80002);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80003);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80004);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80005);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80006);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80007);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80008);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80009);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80010);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80011);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80012);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80013);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80014);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80015);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80016);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80017);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80018);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80019);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80020);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80021);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80022);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80023);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80024);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80025);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80026);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80027);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80028);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80029);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80030);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80031);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80032);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80033);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80034);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80035);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80036);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80037);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80038);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80039);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80040);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80041);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80042);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80043);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80044);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80045);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80046);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80047);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80048);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80049);

            migrationBuilder.DeleteData(
                table: "JiraSyncStatuses",
                keyColumn: "JiraSyncStatusId",
                keyValue: 80050);
        }
    }
}
