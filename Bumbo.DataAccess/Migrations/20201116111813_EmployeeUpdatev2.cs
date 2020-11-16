using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
    public partial class EmployeeUpdatev2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 16, 11, 25, 19, 928, DateTimeKind.Local).AddTicks(7853) });

            migrationBuilder.DropColumn(name: "UserId", table: "Employees");
            migrationBuilder.AddColumn<string>(name: "UserId", table: "Employees", maxLength: 50, nullable: false);

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 16, 12, 18, 12, 718, DateTimeKind.Local).AddTicks(3156), null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 16, 12, 18, 12, 718, DateTimeKind.Local).AddTicks(3156) });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 16, 11, 25, 19, 928, DateTimeKind.Local).AddTicks(7853), null });
        }
    }
}
