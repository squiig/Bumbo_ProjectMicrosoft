using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
    public partial class ShiftSeeders : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 12, 23, 12, 22, 842, DateTimeKind.Local).AddTicks(745) });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: "bd18f87f-7340-44a1-a739-97e67b8a4226",
                column: "Birthdate",
                value: new DateTime(2020, 11, 12, 23, 14, 37, 65, DateTimeKind.Local).AddTicks(7256));

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 12, 23, 14, 37, 63, DateTimeKind.Local).AddTicks(4691), null });

            migrationBuilder.InsertData(
                table: "ShiftsPlanned",
                columns: new[] { "Begin", "End", "EmployeeId", "DepartmentName", "IsPublished" },
                values: new object[,]
                {
                    { new DateTime(2020, 11, 12, 23, 14, 37, 65, DateTimeKind.Local).AddTicks(9502), new DateTime(2020, 11, 12, 23, 14, 37, 65, DateTimeKind.Local).AddTicks(9730), "bd18f87f-7340-44a1-a739-97e67b8a4226", "vers", false },
                    { new DateTime(2020, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "bd18f87f-7340-44a1-a739-97e67b8a4226", "vers", false },
                    { new DateTime(2020, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "bd18f87f-7340-44a1-a739-97e67b8a4226", "vers", false }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 12, 23, 14, 37, 63, DateTimeKind.Local).AddTicks(4691) });

            migrationBuilder.DeleteData(
                table: "ShiftsPlanned",
                keyColumns: new[] { "Begin", "End", "EmployeeId", "DepartmentName" },
                keyValues: new object[] { new DateTime(2020, 11, 12, 23, 14, 37, 65, DateTimeKind.Local).AddTicks(9502), new DateTime(2020, 11, 12, 23, 14, 37, 65, DateTimeKind.Local).AddTicks(9730), "bd18f87f-7340-44a1-a739-97e67b8a4226", "vers" });

            migrationBuilder.DeleteData(
                table: "ShiftsPlanned",
                keyColumns: new[] { "Begin", "End", "EmployeeId", "DepartmentName" },
                keyValues: new object[] { new DateTime(2020, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "bd18f87f-7340-44a1-a739-97e67b8a4226", "vers" });

            migrationBuilder.DeleteData(
                table: "ShiftsPlanned",
                keyColumns: new[] { "Begin", "End", "EmployeeId", "DepartmentName" },
                keyValues: new object[] { new DateTime(2020, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "bd18f87f-7340-44a1-a739-97e67b8a4226", "vers" });

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: "bd18f87f-7340-44a1-a739-97e67b8a4226",
                column: "Birthdate",
                value: new DateTime(2020, 11, 12, 23, 12, 22, 844, DateTimeKind.Local).AddTicks(3298));

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 12, 23, 12, 22, 842, DateTimeKind.Local).AddTicks(745), null });
        }
    }
}
