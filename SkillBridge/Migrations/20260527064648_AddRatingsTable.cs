using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SkillBridge.Migrations
{
    /// <inheritdoc />
    public partial class AddRatingsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SkillName",
                table: "Skills",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Skills",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "Ratings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RatedStudentId = table.Column<int>(type: "int", nullable: false),
                    RatedStudentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RatedByName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stars = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HelpRequestId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratings", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Urgency" },
                values: new object[] { new DateTime(2026, 5, 27, 11, 46, 48, 492, DateTimeKind.Local).AddTicks(4813), "High" });

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 27, 11, 46, 48, 492, DateTimeKind.Local).AddTicks(4825));

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Urgency" },
                values: new object[] { new DateTime(2026, 5, 27, 11, 46, 48, 492, DateTimeKind.Local).AddTicks(4827), "Low" });

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Message", "Status", "Urgency" },
                values: new object[] { new DateTime(2026, 5, 27, 11, 46, 48, 492, DateTimeKind.Local).AddTicks(4828), "Database normalization help", "Accepted", "High" });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Category", "Description", "SkillName" },
                values: new object[,]
                {
                    { 4, "Data Science", "Python for data analysis, ML and general programming.", "Python" },
                    { 5, "Design", "UI/UX design with Figma prototyping.", "Figma" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ratings");

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.AlterColumn<string>(
                name: "SkillName",
                table: "Skills",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Skills",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Urgency" },
                values: new object[] { new DateTime(2026, 5, 27, 9, 45, 9, 275, DateTimeKind.Local).AddTicks(5182), "Medium" });

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 27, 9, 45, 9, 275, DateTimeKind.Local).AddTicks(5198));

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Urgency" },
                values: new object[] { new DateTime(2026, 5, 27, 9, 45, 9, 275, DateTimeKind.Local).AddTicks(5200), "Medium" });

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "Message", "Status", "Urgency" },
                values: new object[] { new DateTime(2026, 5, 27, 9, 45, 9, 275, DateTimeKind.Local).AddTicks(5201), "Database normalization", "In Progress", "Medium" });
        }
    }
}
