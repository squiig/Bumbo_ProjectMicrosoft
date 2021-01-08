using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;

namespace Bumbo.DataAccess
{
	public class ApplicationDbContext : IdentityDbContext
	{
		public DbSet<Branch> Branches { get; set; }
		public DbSet<Department> Departments { get; set; }
		public DbSet<Forecast> Forecasts { get; set; }
		public DbSet<Norm> Norms { get; set; }
		public DbSet<BranchNorms> BranchNorms { get; set; }
		public DbSet<SchoolSchedule> SchoolSchedules { get; set; }
		public DbSet<CheckIn> CheckIns { get; set; }
		public DbSet<Function> Functions { get; set; }
		public DbSet<Availability> Availability { get; set; }
		public DbSet<Vacation> Vacations { get; set; }
		public DbSet<OpeningHours> OpeningHours { get; set; }
		public DbSet<ShiftPlanned> ShiftsPlanned { get; set; }
		public DbSet<ShiftWorked> ShiftsWorked { get; set; }
		public DbSet<Employee> Employees { get; set; }
		public DbSet<DepartmentEmployees> DepartmentEmployees { get; set; }

		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			/*
			 * Identifying Relationships
			 *
			 * These need explicit FK definitions in the Fluent API because they are part of the PK.
			 */

			#region Branch

			modelBuilder.Entity<Branch>()
				.HasMany(branch => branch.Forecasts)
				.WithOne(forecast => forecast.Branch)
				.HasForeignKey(forecast => forecast.BranchId);

			modelBuilder.Entity<Branch>()
				.HasMany(branch => branch.OpeningHours)
				.WithOne(openingHours => openingHours.Branch)
				.HasForeignKey(openingHours => openingHours.BranchId);

			#endregion

			#region Department

			modelBuilder.Entity<Department>()
				.HasMany(department => department.Forecasts)
				.WithOne(forecast => forecast.Department)
				.HasForeignKey(forecast => forecast.DepartmentName);

			modelBuilder.Entity<Department>()
				.HasMany(department => department.Employees)
				.WithOne(departmentEmployees => departmentEmployees.Department)
				.HasForeignKey(departmentEmployees => departmentEmployees.DepartmentName);

			modelBuilder.Entity<Department>()
				.HasMany(department => department.ShiftsPlanned)
				.WithOne(shiftPlanned => shiftPlanned.Department)
				.HasForeignKey(shiftPlanned => shiftPlanned.DepartmentName);

			modelBuilder.Entity<Department>()
				.HasMany(department => department.ShiftsWorked)
				.WithOne(shiftWorked => shiftWorked.Department)
				.HasForeignKey(shiftWorked => shiftWorked.DepartmentName);

			#endregion

			#region Employee

			modelBuilder.Entity<Employee>()
				.HasMany(employee => employee.Departments)
				.WithOne(departmentEmployees => departmentEmployees.Employee)
				.HasForeignKey(departmentEmployees => departmentEmployees.EmployeeId);

			modelBuilder.Entity<Employee>()
				.HasMany(employee => employee.Vacations)
				.WithOne(vacation => vacation.Employee)
				.HasForeignKey(vacation => vacation.EmployeeId);

			modelBuilder.Entity<Employee>()
				.HasMany(employee => employee.Availability)
				.WithOne(availability => availability.Employee)
				.HasForeignKey(availability => availability.EmployeeId);

			modelBuilder.Entity<Employee>()
				.HasMany(employee => employee.ShiftPlanned)
				.WithOne(shiftPlanned => shiftPlanned.Employee)
				.HasForeignKey(shiftPlanned => shiftPlanned.EmployeeId);

			modelBuilder.Entity<Employee>()
				.HasMany(employee => employee.ShiftWorked)
				.WithOne(shiftWorked => shiftWorked.Employee)
				.HasForeignKey(shiftWorked => shiftWorked.EmployeeId);

			modelBuilder.Entity<Employee>()
				.HasMany(employee => employee.SchoolSchedules)
				.WithOne(schoolSchedule => schoolSchedule.Employee)
				.HasForeignKey(schoolSchedule => schoolSchedule.EmployeeId);

			modelBuilder.Entity<Employee>()
				.HasOne(e => e.Function)
				.WithMany(f => f.Employees)
				.HasForeignKey(e => e.FunctionName);

			modelBuilder.Entity<Employee>()
				.HasMany(emplyee => emplyee.CheckIns)
				.WithOne(checkIn => checkIn.Employee)
				.HasForeignKey(checkIn => checkIn.EmployeeId);

			#endregion

			modelBuilder.Entity<BranchNorms>()
				.HasOne(branchNorm => branchNorm.Branch)
				.WithMany(branch => branch.BranchNorms)
				.HasForeignKey(branchNorm => branchNorm.BranchId);

			modelBuilder.Entity<BranchNorms>()
				.HasOne(branchNorm => branchNorm.Norm)
				.WithMany(norm => norm.BranchNorms)
				.HasForeignKey(branchNorm => branchNorm.NormId);

			/*
			 * Composite Keys
			 */
			modelBuilder.Entity<Forecast>()
				.HasKey(forecast => new { forecast.BranchId, forecast.Date, forecast.DepartmentName });
			modelBuilder.Entity<Vacation>().HasKey(v => new { v.EmployeeId, v.Start, v.End });
			modelBuilder.Entity<Availability>().HasKey(a => new { a.EmployeeId, a.Start, a.End });
			modelBuilder.Entity<ShiftPlanned>().HasKey(s => new { s.Begin, s.End, s.EmployeeId, s.DepartmentName });
			modelBuilder.Entity<ShiftWorked>().HasKey(s => new { s.Begin, s.End, s.EmployeeId, s.DepartmentName });
			modelBuilder.Entity<DepartmentEmployees>().HasKey(de => new { de.EmployeeId, de.DepartmentName });
			modelBuilder.Entity<OpeningHours>()
				.HasKey(openingHours => new { openingHours.BranchId, openingHours.TimeOpen });
			modelBuilder.Entity<CheckIn>().HasKey(c => new { c.EmployeeId, c.In });
			modelBuilder.Entity<SchoolSchedule>().HasKey(s => new { s.EmployeeId, s.Start, s.End });
			modelBuilder.Entity<BranchNorms>().HasKey(branch => new { branch.BranchId, branch.NormId });

			/*
			 * Seed Data
			 */

			Function managerFunction = new Function() { Name = "Manager" };
			Function employeeFunction = new Function() { Name = "Employee" };

			Department kassaDepartment = new Department() { Name = "kassa" };
			Department versDepartment = new Department() { Name = "vers" };
			Department vakkenvullenDepartment = new Department() { Name = "vakkenvullen" };

			Branch[] testBranches = new Branch[]
			{
				new Branch() {
					Id = 1,
					Name = "Jumbo City",
					City = "Den Bosch",
					PostalCode = "1234 AB",
					Address = "Sesamstraat",
					HouseNumber = "123",
					ShelfMeters = 200
				}, new Branch() {
					Id = 2,
					Name = "Jan van Doornmalen",
					City = "Eindhoven",
					PostalCode = "5652 AC",
					Address = "Esamstraat",
					HouseNumber = "1234",
					ShelfMeters = 250
				}
			};

			DateTime closingTime = new DateTime(2021, 1, 1, 23, 0, 0);

			OpeningHours[] alwaysOpenHours = new OpeningHours[]
			{
				new OpeningHours() { BranchId = 1, TimeOpen = DateTime.Now, TimeClosed = null },
				new OpeningHours() { BranchId = 2, TimeOpen = DateTime.Now, TimeClosed = closingTime}
			};

			Norm uitlaadNorm = new Norm()
			{ Id = 1, Task = "Coli uitladen", Description = "5 minuten", Minutes = 5, Amount = 1 };
			Norm vulNorm = new Norm()
			{ Id = 2, Task = "Vakken vullen", Description = "30 minuten per coli", Minutes = 30, Amount = 1 };
			Norm kassaNorm = new Norm()
			{ Id = 3, Task = "Kassa", Description = "1 Kassiere 30 klanten per uur", Amount = 30 };
			Norm versNorm = new Norm()
			{ Id = 4, Task = "Vers", Description = "1 medewerker per 100 klanten per uur", Amount = 100 };
			Norm spiegelNorm = new Norm()
			{ Id = 5, Task = "Spiegelen", Description = "30 seconde per meter", Minutes = 1, Amount = 2 };

			BranchNorms[] branchNorm = new BranchNorms[]
			{
				new BranchNorms() {
					BranchId = testBranches[0].Id,
					NormId = vulNorm.Id,
					Minutes = vulNorm.Minutes * 2,
					Amount = vulNorm.Amount * 2
				}, new BranchNorms() {
					BranchId = testBranches[1].Id,
					NormId = vulNorm.Id,
					Minutes = vulNorm.Minutes / 2,
					Amount = vulNorm.Amount / 2
				}
			};

			modelBuilder.Entity<Department>().HasData(kassaDepartment, versDepartment, vakkenvullenDepartment);
			modelBuilder.Entity<Branch>().HasData(testBranches);
			modelBuilder.Entity<OpeningHours>().HasData(alwaysOpenHours);
			modelBuilder.Entity<Norm>().HasData(uitlaadNorm, vulNorm, kassaNorm, versNorm, spiegelNorm);
			modelBuilder.Entity<BranchNorms>().HasData(branchNorm);
			modelBuilder.Entity<Function>().HasData(managerFunction, employeeFunction);

			base.OnModelCreating(modelBuilder);
		}
	}
}
