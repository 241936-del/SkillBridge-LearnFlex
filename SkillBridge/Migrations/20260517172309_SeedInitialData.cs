using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SkillBridge.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "HelpRequests",
                columns: new[] { "Id", "LearnerName", "Message", "SkillRequired", "Status" },
                values: new object[,]
                {
                    { 8, "Ali", "Need help with ASP.NET", "C#", "Pending" },
                    { 9, "Ahmed", "Data Science help needed", "Python", "Completed" },
                    { 10, "Zainab", "Frontend API Integration", "React", "Pending" },
                    { 11, "Fatima", "Database normalization", "SQL Server", "In Progress" }
                });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Category", "Description", "SkillName" },
                values: new object[,]
                {
                    { 1, "Programming", "Learn foundational and advanced C# concepts.", "C#" },
                    { 2, "Web Development", "Build dynamic user interfaces with modern React.", "React" },
                    { 3, "Database", "Master relational database management and querying.", "SQL Server" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
