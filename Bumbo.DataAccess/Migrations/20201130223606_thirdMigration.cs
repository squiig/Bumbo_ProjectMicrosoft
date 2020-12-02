using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
    public partial class thirdMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 30, 23, 21, 21, 131, DateTimeKind.Local).AddTicks(4691) });

            migrationBuilder.InsertData(
                table: "Functions",
                column: "Name",
                value: "Manager");

            migrationBuilder.InsertData(
                table: "Functions",
                column: "Name",
                value: "Employee");

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 30, 23, 36, 5, 740, DateTimeKind.Local).AddTicks(38), null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Functions",
                keyColumn: "Name",
                keyValue: "Employee");

            migrationBuilder.DeleteData(
                table: "Functions",
                keyColumn: "Name",
                keyValue: "Manager");

            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 30, 23, 36, 5, 740, DateTimeKind.Local).AddTicks(38) });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 30, 23, 21, 21, 131, DateTimeKind.Local).AddTicks(4691), null });
        }
    }
}
