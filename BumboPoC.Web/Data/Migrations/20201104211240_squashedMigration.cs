using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace BumboPoC.Web.Data.Migrations
{
    public partial class squashedMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Branches",
                columns: table => new
                {
                    BranchesId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    City = table.Column<string>(nullable: false),
                    PostalCode = table.Column<string>(nullable: false),
                    Address = table.Column<string>(nullable: false),
                    HouseNumber = table.Column<string>(nullable: false),
                    Addition = table.Column<string>(nullable: true),
                    ShelfMeters = table.Column<float>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branches", x => x.BranchesId);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Name = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "Norms",
                columns: table => new
                {
                    NormsId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BranchesId = table.Column<int>(nullable: false),
                    Task = table.Column<string>(nullable: false),
                    Description = table.Column<string>(nullable: false),
                    Minutes = table.Column<double>(nullable: false),
                    Amount = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Norms", x => x.NormsId);
                    table.ForeignKey(
                        name: "FK_Norms_Branches_BranchesId",
                        column: x => x.BranchesId,
                        principalTable: "Branches",
                        principalColumn: "BranchesId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Forecasts",
                columns: table => new
                {
                    BranchesId = table.Column<int>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    CustomersExpected = table.Column<int>(nullable: false),
                    ColiExpected = table.Column<int>(nullable: false),
                    EstimatedHours_Vers = table.Column<float>(nullable: false),
                    EstimatedHours_Vakkenvullen = table.Column<float>(nullable: false),
                    EstimatedHours_Kassa = table.Column<float>(nullable: false),
                    DepartmentsName = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Forecasts", x => new { x.BranchesId, x.Date });
                    table.ForeignKey(
                        name: "FK_Forecasts_Branches_BranchesId",
                        column: x => x.BranchesId,
                        principalTable: "Branches",
                        principalColumn: "BranchesId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Forecasts_Departments_DepartmentsName",
                        column: x => x.DepartmentsName,
                        principalTable: "Departments",
                        principalColumn: "Name",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "BranchesId", "Addition", "Address", "City", "HouseNumber", "PostalCode", "ShelfMeters" },
                values: new object[] { 1, null, "Sesamstraat", "den Bosch", "123", "1234 AB", 200f });

            migrationBuilder.InsertData(
                table: "Departments",
                column: "Name",
                values: new object[]
                {
                    "kassa",
                    "vers",
                    "vakkenvullen"
                });

            migrationBuilder.InsertData(
                table: "Norms",
                columns: new[] { "NormsId", "Amount", "BranchesId", "Description", "Minutes", "Task" },
                values: new object[,]
                {
                    { 1, 1, 1, "5 minuten", 5.0, "Coli uitladen" },
                    { 2, 1, 1, "30 minuten per coli", 30.0, "Vakken vullen" },
                    { 3, 30, 1, "1 Kassiere 30 klanten per uur", 0.0, "Kassa" },
                    { 4, 100, 1, "1 medewerker per 100 klanten per uur", 0.0, "Vers" },
                    { 5, 2, 1, "30 seconde per meter", 1.0, "Spiegelen" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Forecasts_DepartmentsName",
                table: "Forecasts",
                column: "DepartmentsName");

            migrationBuilder.CreateIndex(
                name: "IX_Norms_BranchesId",
                table: "Norms",
                column: "BranchesId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Forecasts");

            migrationBuilder.DropTable(
                name: "Norms");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Branches");
        }
    }
}
