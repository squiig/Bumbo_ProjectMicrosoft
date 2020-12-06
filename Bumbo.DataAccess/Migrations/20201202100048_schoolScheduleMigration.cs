using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
    public partial class schoolScheduleMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SchoolSchedules",
                table: "SchoolSchedules");

            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 30, 23, 36, 5, 740, DateTimeKind.Local).AddTicks(38) });

            migrationBuilder.DropColumn(
                name: "Date",
                table: "SchoolSchedules");

            migrationBuilder.DropColumn(
                name: "Hours",
                table: "SchoolSchedules");

            migrationBuilder.AddColumn<DateTime>(
                name: "Start",
                table: "SchoolSchedules",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "End",
                table: "SchoolSchedules",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_SchoolSchedules",
                table: "SchoolSchedules",
                columns: new[] { "EmployeeId", "Start" });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 12, 2, 11, 0, 47, 658, DateTimeKind.Local).AddTicks(8931), null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SchoolSchedules",
                table: "SchoolSchedules");

            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 12, 2, 11, 0, 47, 658, DateTimeKind.Local).AddTicks(8931) });

            migrationBuilder.DropColumn(
                name: "Start",
                table: "SchoolSchedules");

            migrationBuilder.DropColumn(
                name: "End",
                table: "SchoolSchedules");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "SchoolSchedules",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<float>(
                name: "Hours",
                table: "SchoolSchedules",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SchoolSchedules",
                table: "SchoolSchedules",
                columns: new[] { "EmployeeId", "Date" });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 30, 23, 36, 5, 740, DateTimeKind.Local).AddTicks(38), null });
        }
    }
}
