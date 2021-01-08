using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
    public partial class ManyToManyDepartmentEmployee : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2021, 1, 6, 16, 31, 59, 603, DateTimeKind.Local).AddTicks(6493) });

            migrationBuilder.DropColumn(
                name: "Avatar",
                table: "Employees");

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2021, 1, 8, 12, 36, 28, 720, DateTimeKind.Local).AddTicks(7353), null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2021, 1, 8, 12, 36, 28, 720, DateTimeKind.Local).AddTicks(7353) });

            migrationBuilder.AddColumn<string>(
                name: "Avatar",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2021, 1, 6, 16, 31, 59, 603, DateTimeKind.Local).AddTicks(6493), null });
        }
    }
}
