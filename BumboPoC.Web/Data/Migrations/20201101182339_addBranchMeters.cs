using Microsoft.EntityFrameworkCore.Migrations;

namespace BumboPoC.Web.Data.Migrations
{
    public partial class addBranchMeters : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "ShelfMeters",
                table: "Branches",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "BranchesId",
                keyValue: 1,
                column: "ShelfMeters",
                value: 200f);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShelfMeters",
                table: "Branches");
        }
    }
}
