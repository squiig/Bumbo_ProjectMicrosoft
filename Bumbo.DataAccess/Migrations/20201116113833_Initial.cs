using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Bumbo.DataAccess.Migrations
{
<<<<<<< HEAD:Bumbo.DataAccess/Migrations/20201121155512_initial.cs
    public partial class initial : Migration
=======
    public partial class Initial : Migration
>>>>>>> develop:Bumbo.DataAccess/Migrations/20201116113833_Initial.cs
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.CreateTable(
                name: "Branches",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(nullable: true),
                    City = table.Column<string>(nullable: false),
                    PostalCode = table.Column<string>(nullable: false),
                    Address = table.Column<string>(nullable: false),
                    HouseNumber = table.Column<string>(nullable: false),
                    Addition = table.Column<string>(nullable: true),
                    ShelfMeters = table.Column<float>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Name = table.Column<string>(maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "Functions",
                columns: table => new
                {
                    Name = table.Column<string>(maxLength: 45, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Functions", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "Norms",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
<<<<<<< HEAD:Bumbo.DataAccess/Migrations/20201121155512_initial.cs
=======
                    BranchId = table.Column<int>(nullable: true),
>>>>>>> develop:Bumbo.DataAccess/Migrations/20201116113833_Initial.cs
                    Task = table.Column<string>(maxLength: 45, nullable: false),
                    Description = table.Column<string>(maxLength: 1024, nullable: false),
                    Minutes = table.Column<float>(nullable: true),
                    Amount = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Norms", x => x.Id);
<<<<<<< HEAD:Bumbo.DataAccess/Migrations/20201121155512_initial.cs
=======
                    table.ForeignKey(
                        name: "FK_Norms_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
>>>>>>> develop:Bumbo.DataAccess/Migrations/20201116113833_Initial.cs
                });

            migrationBuilder.CreateTable(
                name: "OpeningHours",
                columns: table => new
                {
                    BranchId = table.Column<int>(nullable: false),
                    TimeOpen = table.Column<DateTime>(nullable: false),
                    TimeClosed = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpeningHours", x => new { x.BranchId, x.TimeOpen });
                    table.ForeignKey(
                        name: "FK_OpeningHours_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Forecasts",
                columns: table => new
                {
                    BranchId = table.Column<int>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    DepartmentName = table.Column<string>(maxLength: 30, nullable: false),
                    CustomersExpected = table.Column<int>(nullable: true),
                    ColiExpected = table.Column<int>(nullable: true),
                    EstimatedHours = table.Column<float>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Forecasts", x => new { x.BranchId, x.Date, x.DepartmentName });
                    table.ForeignKey(
                        name: "FK_Forecasts_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Forecasts_Departments_DepartmentName",
                        column: x => x.DepartmentName,
                        principalTable: "Departments",
                        principalColumn: "Name",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 50, nullable: false),
<<<<<<< HEAD:Bumbo.DataAccess/Migrations/20201121155512_initial.cs
                    UserId = table.Column<int>(nullable: false),
=======
                    UserId = table.Column<string>(nullable: false),
>>>>>>> develop:Bumbo.DataAccess/Migrations/20201116113833_Initial.cs
                    FirstName = table.Column<string>(maxLength: 30, nullable: false),
                    LastName = table.Column<string>(maxLength: 30, nullable: false),
                    Infix = table.Column<string>(maxLength: 8, nullable: true),
                    Birthdate = table.Column<DateTime>(nullable: false),
                    PostalCode = table.Column<string>(maxLength: 7, nullable: false),
                    HouseNumber = table.Column<string>(maxLength: 4, nullable: false),
                    PhoneNumber = table.Column<string>(maxLength: 12, nullable: false),
                    Email = table.Column<string>(maxLength: 45, nullable: false),
                    EmploymentDate = table.Column<DateTime>(nullable: false),
                    Scale = table.Column<short>(nullable: false),
                    FunctionName = table.Column<string>(nullable: false),
                    BranchId = table.Column<int>(nullable: false),
                    IsSick = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Employees_Functions_FunctionName",
                        column: x => x.FunctionName,
                        principalTable: "Functions",
                        principalColumn: "Name",
                        onDelete: ReferentialAction.Cascade);
<<<<<<< HEAD:Bumbo.DataAccess/Migrations/20201121155512_initial.cs
                });

            migrationBuilder.CreateTable(
                name: "BranchNorms",
                columns: table => new
                {
                    BranchId = table.Column<int>(nullable: false),
                    NormId = table.Column<int>(nullable: false),
                    Minutes = table.Column<float>(nullable: true),
                    Amount = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchNorms", x => new { x.BranchId, x.NormId });
                    table.ForeignKey(
                        name: "FK_BranchNorms_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BranchNorms_Norms_NormId",
                        column: x => x.NormId,
                        principalTable: "Norms",
=======
                    table.ForeignKey(
                        name: "FK_Employees_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
>>>>>>> develop:Bumbo.DataAccess/Migrations/20201116113833_Initial.cs
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Availability",
                columns: table => new
                {
                    EmployeeId = table.Column<string>(maxLength: 50, nullable: false),
                    Start = table.Column<DateTime>(nullable: false),
                    End = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Availability", x => new { x.EmployeeId, x.Start, x.End });
                    table.ForeignKey(
                        name: "FK_Availability_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DepartmentEmployees",
                columns: table => new
                {
                    EmployeeId = table.Column<string>(maxLength: 50, nullable: false),
                    DepartmentName = table.Column<string>(maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartmentEmployees", x => new { x.EmployeeId, x.DepartmentName });
                    table.ForeignKey(
                        name: "FK_DepartmentEmployees_Departments_DepartmentName",
                        column: x => x.DepartmentName,
                        principalTable: "Departments",
                        principalColumn: "Name",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DepartmentEmployees_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SchoolSchedules",
                columns: table => new
                {
                    EmployeeId = table.Column<string>(maxLength: 50, nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    Hours = table.Column<float>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolSchedules", x => new { x.EmployeeId, x.Date });
                    table.ForeignKey(
                        name: "FK_SchoolSchedules_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShiftsPlanned",
                columns: table => new
                {
                    Begin = table.Column<DateTime>(nullable: false),
                    End = table.Column<DateTime>(nullable: false),
                    EmployeeId = table.Column<string>(maxLength: 50, nullable: false),
                    DepartmentName = table.Column<string>(maxLength: 30, nullable: false),
                    IsPublished = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShiftsPlanned", x => new { x.Begin, x.End, x.EmployeeId, x.DepartmentName });
                    table.ForeignKey(
                        name: "FK_ShiftsPlanned_Departments_DepartmentName",
                        column: x => x.DepartmentName,
                        principalTable: "Departments",
                        principalColumn: "Name",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShiftsPlanned_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShiftsWorked",
                columns: table => new
                {
                    Begin = table.Column<DateTime>(nullable: false),
                    End = table.Column<DateTime>(nullable: false),
                    EmployeeId = table.Column<string>(maxLength: 50, nullable: false),
                    DepartmentName = table.Column<string>(maxLength: 30, nullable: false),
                    IsApproved = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShiftsWorked", x => new { x.Begin, x.End, x.EmployeeId, x.DepartmentName });
                    table.ForeignKey(
                        name: "FK_ShiftsWorked_Departments_DepartmentName",
                        column: x => x.DepartmentName,
                        principalTable: "Departments",
                        principalColumn: "Name",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShiftsWorked_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tokens",
                columns: table => new
                {
                    UUID = table.Column<string>(maxLength: 50, nullable: false),
                    EmployeeId = table.Column<string>(nullable: true)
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

            migrationBuilder.CreateTable(
                name: "Vacations",
                columns: table => new
                {
                    EmployeeId = table.Column<string>(maxLength: 50, nullable: false),
                    Start = table.Column<DateTime>(nullable: false),
                    End = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vacations", x => new { x.EmployeeId, x.Start, x.End });
                    table.ForeignKey(
                        name: "FK_Vacations_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CheckIns",
                columns: table => new
                {
                    TokenUUID = table.Column<string>(maxLength: 50, nullable: false),
                    In = table.Column<DateTime>(nullable: false),
                    Out = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CheckIns", x => new { x.TokenUUID, x.In });
                    table.ForeignKey(
                        name: "FK_CheckIns_Tokens_TokenUUID",
                        column: x => x.TokenUUID,
                        principalTable: "Tokens",
                        principalColumn: "UUID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Id", "Addition", "Address", "City", "HouseNumber", "Name", "PostalCode", "ShelfMeters" },
<<<<<<< HEAD:Bumbo.DataAccess/Migrations/20201121155512_initial.cs
                values: new object[] { 1, null, "Sesamstraat", "Den Bosch", "123", "Jumbo City", "1234 AB", 200f });
=======
                values: new object[] { 1, null, "Sesamstraat", "Den Bosch", "123", null, "1234 AB", 200f });
>>>>>>> develop:Bumbo.DataAccess/Migrations/20201116113833_Initial.cs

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
<<<<<<< HEAD:Bumbo.DataAccess/Migrations/20201121155512_initial.cs
                table: "Norms",
                columns: new[] { "Id", "Amount", "Description", "Minutes", "Task" },
                values: new object[,]
                {
                    { 1, 1, "5 minuten", 5f, "Coli uitladen" },
                    { 2, 1, "30 minuten per coli", 30f, "Vakken vullen" },
                    { 3, 30, "1 Kassiere 30 klanten per uur", null, "Kassa" },
                    { 4, 100, "1 medewerker per 100 klanten per uur", null, "Vers" },
                    { 5, 2, "30 seconde per meter", 1f, "Spiegelen" }
                });

            migrationBuilder.InsertData(
                table: "BranchNorms",
                columns: new[] { "BranchId", "NormId", "Amount", "Minutes" },
                values: new object[] { 1, 1, 2, 10f });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 21, 16, 55, 11, 498, DateTimeKind.Local).AddTicks(6088), null });

            migrationBuilder.CreateIndex(
                name: "IX_BranchNorms_NormId",
                table: "BranchNorms",
                column: "NormId");
=======
                table: "Functions",
                column: "Name",
                value: "Manager");

            migrationBuilder.InsertData(
                table: "Norms",
                columns: new[] { "Id", "Amount", "BranchId", "Description", "Minutes", "Task" },
                values: new object[,]
                {
                    { 1, 1, null, "5 minuten", 5f, "Coli uitladen" },
                    { 2, 1, null, "30 minuten per coli", 30f, "Vakken vullen" },
                    { 3, 30, null, "1 Kassiere 30 klanten per uur", null, "Kassa" },
                    { 4, 100, null, "1 medewerker per 100 klanten per uur", null, "Vers" },
                    { 5, 2, null, "30 seconde per meter", 1f, "Spiegelen" }
                });

            migrationBuilder.InsertData(
                table: "OpeningHours",
                columns: new[] { "BranchId", "TimeOpen", "TimeClosed" },
                values: new object[] { 1, new DateTime(2020, 11, 16, 12, 38, 32, 990, DateTimeKind.Local).AddTicks(5796), null });
>>>>>>> develop:Bumbo.DataAccess/Migrations/20201116113833_Initial.cs

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentEmployees_DepartmentName",
                table: "DepartmentEmployees",
                column: "DepartmentName");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_BranchId",
                table: "Employees",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_FunctionName",
                table: "Employees",
                column: "FunctionName");

            migrationBuilder.CreateIndex(
<<<<<<< HEAD:Bumbo.DataAccess/Migrations/20201121155512_initial.cs
=======
                name: "IX_Employees_UserId",
                table: "Employees",
                column: "UserId");

            migrationBuilder.CreateIndex(
>>>>>>> develop:Bumbo.DataAccess/Migrations/20201116113833_Initial.cs
                name: "IX_Forecasts_DepartmentName",
                table: "Forecasts",
                column: "DepartmentName");

            migrationBuilder.CreateIndex(
<<<<<<< HEAD:Bumbo.DataAccess/Migrations/20201121155512_initial.cs
=======
                name: "IX_Norms_BranchId",
                table: "Norms",
                column: "BranchId");

            migrationBuilder.CreateIndex(
>>>>>>> develop:Bumbo.DataAccess/Migrations/20201116113833_Initial.cs
                name: "IX_ShiftsPlanned_DepartmentName",
                table: "ShiftsPlanned",
                column: "DepartmentName");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftsPlanned_EmployeeId",
                table: "ShiftsPlanned",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftsWorked_DepartmentName",
                table: "ShiftsWorked",
                column: "DepartmentName");

            migrationBuilder.CreateIndex(
                name: "IX_ShiftsWorked_EmployeeId",
                table: "ShiftsWorked",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Tokens_EmployeeId",
                table: "Tokens",
                column: "EmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Availability");

            migrationBuilder.DropTable(
<<<<<<< HEAD:Bumbo.DataAccess/Migrations/20201121155512_initial.cs
                name: "BranchNorms");

            migrationBuilder.DropTable(
=======
>>>>>>> develop:Bumbo.DataAccess/Migrations/20201116113833_Initial.cs
                name: "CheckIns");

            migrationBuilder.DropTable(
                name: "DepartmentEmployees");

            migrationBuilder.DropTable(
                name: "Forecasts");

            migrationBuilder.DropTable(
<<<<<<< HEAD:Bumbo.DataAccess/Migrations/20201121155512_initial.cs
=======
                name: "Norms");

            migrationBuilder.DropTable(
>>>>>>> develop:Bumbo.DataAccess/Migrations/20201116113833_Initial.cs
                name: "OpeningHours");

            migrationBuilder.DropTable(
                name: "SchoolSchedules");

            migrationBuilder.DropTable(
                name: "ShiftsPlanned");

            migrationBuilder.DropTable(
                name: "ShiftsWorked");

            migrationBuilder.DropTable(
                name: "Vacations");

            migrationBuilder.DropTable(
<<<<<<< HEAD:Bumbo.DataAccess/Migrations/20201121155512_initial.cs
                name: "Norms");

            migrationBuilder.DropTable(
=======
>>>>>>> develop:Bumbo.DataAccess/Migrations/20201116113833_Initial.cs
                name: "Tokens");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Branches");

            migrationBuilder.DropTable(
                name: "Functions");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string));
        }
    }
}
