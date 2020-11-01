using Microsoft.EntityFrameworkCore.Migrations;

namespace BumboPoC.Web.Data.Migrations
{
    public partial class updateRelations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Norms_Departments_DepartmentName",
                table: "Norms");

            migrationBuilder.DropIndex(
                name: "IX_Norms_DepartmentName",
                table: "Norms");

            migrationBuilder.DropColumn(
                name: "DepartmentName",
                table: "Norms");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DepartmentName",
                table: "Norms",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Norms_DepartmentName",
                table: "Norms",
                column: "DepartmentName");

            migrationBuilder.AddForeignKey(
                name: "FK_Norms_Departments_DepartmentName",
                table: "Norms",
                column: "DepartmentName",
                principalTable: "Departments",
                principalColumn: "Name",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
