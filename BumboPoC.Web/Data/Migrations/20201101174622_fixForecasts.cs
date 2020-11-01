using Microsoft.EntityFrameworkCore.Migrations;

namespace BumboPoC.Web.Data.Migrations
{
    public partial class fixForecasts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Forecasts",
                table: "Forecasts");

            migrationBuilder.RenameColumn(
                name: "minutes",
                table: "Norms",
                newName: "Minutes");

            migrationBuilder.RenameColumn(
                name: "amount",
                table: "Norms",
                newName: "Amount");

            migrationBuilder.RenameColumn(
                name: "Housenumber",
                table: "Branches",
                newName: "HouseNumber");

            migrationBuilder.AddColumn<int>(
                name: "Coli_Expected",
                table: "Forecasts",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Customers_Expected",
                table: "Forecasts",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Forecasts",
                table: "Forecasts",
                columns: new[] { "BranchesId", "Date", "DepartmentName" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Forecasts",
                table: "Forecasts");

            migrationBuilder.DropColumn(
                name: "Coli_Expected",
                table: "Forecasts");

            migrationBuilder.DropColumn(
                name: "Customers_Expected",
                table: "Forecasts");

            migrationBuilder.RenameColumn(
                name: "Minutes",
                table: "Norms",
                newName: "minutes");

            migrationBuilder.RenameColumn(
                name: "Amount",
                table: "Norms",
                newName: "amount");

            migrationBuilder.RenameColumn(
                name: "HouseNumber",
                table: "Branches",
                newName: "Housenumber");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Forecasts",
                table: "Forecasts",
                columns: new[] { "BranchesId", "DepartmentName" });
        }
    }
}
