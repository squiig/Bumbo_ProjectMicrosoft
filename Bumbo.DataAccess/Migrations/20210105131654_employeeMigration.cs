using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
    public partial class employeeMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 12, 15, 12, 18, 50, 947, DateTimeKind.Local).AddTicks(5710) });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2021, 1, 5, 14, 16, 54, 56, DateTimeKind.Local).AddTicks(1334), null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2021, 1, 5, 14, 16, 54, 56, DateTimeKind.Local).AddTicks(1334) });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 12, 15, 12, 18, 50, 947, DateTimeKind.Local).AddTicks(5710), null });
        }
    }
}
