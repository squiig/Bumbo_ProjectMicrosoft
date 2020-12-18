using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
    public partial class tokenMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CheckIns_Tokens_TokenUUID",
                table: "CheckIns");

            migrationBuilder.DropTable(
                name: "Tokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CheckIns",
                table: "CheckIns");

            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 12, 8, 19, 27, 26, 585, DateTimeKind.Local).AddTicks(2657) });

            migrationBuilder.DropColumn(
                name: "TokenUUID",
                table: "CheckIns");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeId",
                table: "CheckIns",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CheckIns",
                table: "CheckIns",
                columns: new[] { "EmployeeId", "In" });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 12, 15, 12, 18, 50, 947, DateTimeKind.Local).AddTicks(5710), null });

            migrationBuilder.AddForeignKey(
                name: "FK_CheckIns_Employees_EmployeeId",
                table: "CheckIns",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CheckIns_Employees_EmployeeId",
                table: "CheckIns");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CheckIns",
                table: "CheckIns");

            migrationBuilder.DeleteData(
                table: "OpeningHours",
                keyColumns: new[] { "BranchId", "TimeOpen" },
                keyValues: new object[] { 1, new DateTime(2020, 12, 15, 12, 18, 50, 947, DateTimeKind.Local).AddTicks(5710) });

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "CheckIns");

            migrationBuilder.AddColumn<string>(
                name: "TokenUUID",
                table: "CheckIns",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CheckIns",
                table: "CheckIns",
                columns: new[] { "TokenUUID", "In" });

            migrationBuilder.CreateTable(
                name: "Tokens",
                columns: table => new
                {
                    UUID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmployeeId = table.Column<string>(type: "nvarchar(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tokens", x => x.UUID);
                    table.ForeignKey(
                        name: "FK_Tokens_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 12, 8, 19, 27, 26, 585, DateTimeKind.Local).AddTicks(2657), null });

            migrationBuilder.CreateIndex(
                name: "IX_Tokens_EmployeeId",
                table: "Tokens",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CheckIns_Tokens_TokenUUID",
                table: "CheckIns",
                column: "TokenUUID",
                principalTable: "Tokens",
                principalColumn: "UUID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
