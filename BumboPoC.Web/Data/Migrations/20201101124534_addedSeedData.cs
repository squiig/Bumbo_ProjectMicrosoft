using Microsoft.EntityFrameworkCore.Migrations;

namespace BumboPoC.Web.Data.Migrations
{
    public partial class addedSeedData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "BranchesId", "Addition", "Address", "City", "Housenumber", "PostalCode" },
                values: new object[] { 1, null, "Sesamstraat", "den Bosch", "123", "1234 AB" });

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
                columns: new[] { "NormsId", "BranchesId", "Description", "Task", "amount", "minutes" },
                values: new object[,]
                {
                    { 1, 1, "5 minuten", "Coli uitladen", 1, 5.0 },
                    { 2, 1, "30 minuten per coli", "Vakken vullen", 1, 30.0 },
                    { 3, 1, "1 Kassiere 30 klanten per uur", "Kassa", 30, 0.0 },
                    { 4, 1, "1 medewerker per 100 klanten per uur", "Vers", 100, 0.0 },
                    { 5, 1, "30 seconde per meter", "Spiegelen", 2, 1.0 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Name",
                keyValue: "kassa");

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Name",
                keyValue: "vakkenvullen");

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Name",
                keyValue: "vers");

            migrationBuilder.DeleteData(
                table: "Norms",
                keyColumn: "NormsId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Norms",
                keyColumn: "NormsId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Norms",
                keyColumn: "NormsId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Norms",
                keyColumn: "NormsId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Norms",
                keyColumn: "NormsId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "BranchesId",
                keyValue: 1);
        }
    }
}
