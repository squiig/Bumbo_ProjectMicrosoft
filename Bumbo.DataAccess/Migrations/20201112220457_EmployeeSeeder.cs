using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
    public partial class EmployeeSeeder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 10, 22, 22, 8, 886, DateTimeKind.Local).AddTicks(1525) });

            migrationBuilder.InsertData(
                table: "Functions",
                column: "Name",
                value: "Medewerker");

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 12, 23, 4, 56, 724, DateTimeKind.Local).AddTicks(6978), null });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Birthdate", "BranchId", "Email", "EmploymentDate", "FirstName", "FunctionName", "HouseNumber", "Infix", "IsSick", "LastName", "PhoneNumber", "PostalCode", "Scale", "UserId" },
                values: new object[] { "bd18f87f-7340-44a1-a739-97e67b8a4226", new DateTime(2020, 11, 12, 23, 4, 56, 727, DateTimeKind.Local).AddTicks(31), 1, "Thomas@example.com", new DateTime(2020, 11, 12, 0, 0, 0, 0, DateTimeKind.Local), "Thomas", "Medewerker", "1", "van", false, "Gaalen", "0643980123", "4207MS", (short)6, 0 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: "bd18f87f-7340-44a1-a739-97e67b8a4226");

            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 12, 23, 4, 56, 724, DateTimeKind.Local).AddTicks(6978) });

            migrationBuilder.DeleteData(
                table: "Functions",
                keyColumn: "Name",
                keyValue: "Medewerker");

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 10, 22, 22, 8, 886, DateTimeKind.Local).AddTicks(1525), null });
        }
    }
}
