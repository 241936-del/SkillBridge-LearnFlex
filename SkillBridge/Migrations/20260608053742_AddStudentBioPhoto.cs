using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillBridge.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentBioPhoto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Bio",
                table: "Students",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhotoUrl",
                table: "Students",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 8, 10, 37, 42, 437, DateTimeKind.Local).AddTicks(7984));

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 8, 10, 37, 42, 437, DateTimeKind.Local).AddTicks(7986));

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 8, 10, 37, 42, 437, DateTimeKind.Local).AddTicks(7987));

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 8, 10, 37, 42, 437, DateTimeKind.Local).AddTicks(7988));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bio",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "PhotoUrl",
                table: "Students");

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 8, 10, 36, 31, 916, DateTimeKind.Local).AddTicks(555));

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 8, 10, 36, 31, 916, DateTimeKind.Local).AddTicks(558));

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 8, 10, 36, 31, 916, DateTimeKind.Local).AddTicks(559));

            migrationBuilder.UpdateData(
                table: "HelpRequests",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 8, 10, 36, 31, 916, DateTimeKind.Local).AddTicks(560));
        }
    }
}
