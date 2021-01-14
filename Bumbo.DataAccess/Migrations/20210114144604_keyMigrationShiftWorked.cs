using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
    public partial class keyMigrationShiftWorked : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShiftsWorked_Departments_DepartmentName",
                table: "ShiftsWorked");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ShiftsWorked",
                table: "ShiftsWorked");

            migrationBuilder.AlterColumn<string>(
                name: "DepartmentName",
                table: "ShiftsWorked",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ShiftsWorked",
                table: "ShiftsWorked",
                columns: new[] { "Begin", "End", "EmployeeId" });

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftsWorked_Departments_DepartmentName",
                table: "ShiftsWorked",
                column: "DepartmentName",
                principalTable: "Departments",
                principalColumn: "Name",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShiftsWorked_Departments_DepartmentName",
                table: "ShiftsWorked");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ShiftsWorked",
                table: "ShiftsWorked");

            migrationBuilder.AlterColumn<string>(
                name: "DepartmentName",
                table: "ShiftsWorked",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ShiftsWorked",
                table: "ShiftsWorked",
                columns: new[] { "Begin", "End", "EmployeeId", "DepartmentName" });

            migrationBuilder.AddForeignKey(
                name: "FK_ShiftsWorked_Departments_DepartmentName",
                table: "ShiftsWorked",
                column: "DepartmentName",
                principalTable: "Departments",
                principalColumn: "Name",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
