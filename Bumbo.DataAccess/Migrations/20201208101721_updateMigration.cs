using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
    public partial class updateMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SchoolSchedules",
                table: "SchoolSchedules");

            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 12, 2, 11, 0, 47, 658, DateTimeKind.Local).AddTicks(8931) });

            migrationBuilder.AddPrimaryKey(
                name: "PK_SchoolSchedules",
                table: "SchoolSchedules",
                columns: new[] { "EmployeeId", "Start", "End" });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 12, 8, 11, 17, 20, 666, DateTimeKind.Local).AddTicks(4262), null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SchoolSchedules",
                table: "SchoolSchedules");

            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 12, 8, 11, 17, 20, 666, DateTimeKind.Local).AddTicks(4262) });

            migrationBuilder.AddPrimaryKey(
                name: "PK_SchoolSchedules",
                table: "SchoolSchedules",
                columns: new[] { "EmployeeId", "Start" });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 12, 2, 11, 0, 47, 658, DateTimeKind.Local).AddTicks(8931), null });
        }
    }
}
