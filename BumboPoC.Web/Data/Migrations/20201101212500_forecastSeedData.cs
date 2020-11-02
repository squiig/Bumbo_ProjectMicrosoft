using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace BumboPoC.Web.Data.Migrations
{
    public partial class forecastSeedData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Forecasts",
                columns: new[] { "BranchesId", "Date", "DepartmentName", "Coli_Expected", "Customers_Expected", "Hours_Needed" },
                values: new object[] { 1, new DateTime(2020, 11, 1, 0, 0, 0, 0, DateTimeKind.Local), "vers", 10, 500, 70f });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Forecasts",
                keyColumns: new[] { "BranchesId", "Date", "DepartmentName" },
                keyValues: new object[] { 1, new DateTime(2020, 11, 1, 0, 0, 0, 0, DateTimeKind.Local), "vers" });
        }
    }
}
