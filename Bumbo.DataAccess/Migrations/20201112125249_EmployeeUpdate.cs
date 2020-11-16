using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
    public partial class EmployeeUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 12, 12, 24, 53, 182, DateTimeKind.Local).AddTicks(3423) });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 12, 13, 52, 48, 926, DateTimeKind.Local).AddTicks(2358), null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 12, 13, 52, 48, 926, DateTimeKind.Local).AddTicks(2358) });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 12, 12, 24, 53, 182, DateTimeKind.Local).AddTicks(3423), null });
        }
    }
}
