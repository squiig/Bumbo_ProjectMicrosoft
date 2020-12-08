﻿using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
    public partial class EmployeeFunction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // migrationBuilder.DeleteData(
            //     table: "OpeningHours",
            //     keyColumns: new[] { "BranchId", "TimeOpen" },
            //     keyValues: new object[] { 1, new DateTime(2020, 11, 16, 12, 38, 32, 990, DateTimeKind.Local).AddTicks(5796) });

            migrationBuilder.InsertData(
                table: "Functions",
                column: "Name",
                value: "Employee");

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 30, 10, 17, 57, 888, DateTimeKind.Local).AddTicks(8620), null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Functions",
                keyColumn: "Name",
                keyValue: "Employee");

            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 30, 10, 17, 57, 888, DateTimeKind.Local).AddTicks(8620) });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 16, 12, 38, 32, 990, DateTimeKind.Local).AddTicks(5796), null });
        }
    }
}
