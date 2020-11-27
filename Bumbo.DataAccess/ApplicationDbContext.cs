using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess
{
	public class ApplicationDbContext : IdentityDbContext
	{
		public DbSet<Branch> Branches { get; set; }
		public DbSet<Department> Departments { get; set; }
		public DbSet<Forecast> Forecasts { get; set; }
		public DbSet<Norm> Norms { get; set; }
		public DbSet<BranchNorms> BranchNorms { get; set; }
		public DbSet<Token> Tokens { get; set; }
		public DbSet<SchoolSchedule> SchoolSchedules { get; set; }
		public DbSet<CheckIn> CheckIns { get; set; }
		public DbSet<Function> Functions { get; set; }
		public DbSet<Availability> Availability { get; set; }
		public DbSet<Vacation> Vacations { get; set; }
		public DbSet<OpeningHours> OpeningHours { get; set; }
		public DbSet<ShiftPlanned> ShiftsPlanned { get; set; }
		public DbSet<ShiftWorked> ShiftsWorked { get; set; }
		public DbSet<Employee> Employees { get; set; }

		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options)
		{
		}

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

			#endregion

			modelBuilder.Entity<Token>()
				.HasMany(token => token.CheckIns)
				.WithOne(checkIn => checkIn.Token)
				.HasForeignKey(checkIn => checkIn.TokenUUID);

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
				.HasKey(forecast => new {forecast.BranchId, forecast.Date, forecast.DepartmentName});
			modelBuilder.Entity<Vacation>().HasKey(v => new {v.EmployeeId, v.Start, v.End});
			modelBuilder.Entity<Availability>().HasKey(a => new {a.EmployeeId, a.Start, a.End});
			modelBuilder.Entity<ShiftPlanned>().HasKey(s => new {s.Begin, s.End, s.EmployeeId, s.DepartmentName});
			modelBuilder.Entity<ShiftWorked>().HasKey(s => new {s.Begin, s.End, s.EmployeeId, s.DepartmentName});
			modelBuilder.Entity<DepartmentEmployees>().HasKey(de => new {de.EmployeeId, de.DepartmentName});
			modelBuilder.Entity<OpeningHours>()
				.HasKey(openingHours => new {openingHours.BranchId, openingHours.TimeOpen});
			modelBuilder.Entity<CheckIn>().HasKey(c => new {c.TokenUUID, c.In});
			modelBuilder.Entity<SchoolSchedule>().HasKey(s => new {s.EmployeeId, s.Date});
			modelBuilder.Entity<BranchNorms>().HasKey(branch => new {branch.BranchId, branch.NormId});

			/*
			 * Seed Data
			 */
			Department kassaDepartment = new Department() {Name = "kassa"};
			Department versDepartment = new Department() {Name = "vers"};
			Department vakkenvullenDepartment = new Department() {Name = "vakkenvullen"};

			Branch testBranch = new Branch()
			{
				Id = 1, Name = "Jumbo City", City = "Den Bosch", PostalCode = "1234 AB", Address = "Sesamstraat",
				HouseNumber = "123", ShelfMeters = 200
			};
			//Branch testBranch2 = new Branch() { Id = 2, Name = "Jan van Doornmalen", City = "Eindhoven", PostalCode = "5652 AC", Address = "Esamstraat", HouseNumber = "1234", ShelfMeters = 250 };

			Function function = new Function() {Name = "Manager"};

			OpeningHours alwaysOpenHours = new OpeningHours()
				{BranchId = 1, TimeOpen = DateTime.Now, TimeClosed = null};

			Norm uitlaadNorm = new Norm()
				{Id = 1, Task = "Coli uitladen", Description = "5 minuten", Minutes = 5, Amount = 1};
			Norm vulNorm = new Norm()
				{Id = 2, Task = "Vakken vullen", Description = "30 minuten per coli", Minutes = 30, Amount = 1};
			Norm kassaNorm = new Norm()
				{Id = 3, Task = "Kassa", Description = "1 Kassiere 30 klanten per uur", Amount = 30};
			Norm versNorm = new Norm()
				{Id = 4, Task = "Vers", Description = "1 medewerker per 100 klanten per uur", Amount = 100};
			Norm spiegelNorm = new Norm()
				{Id = 5, Task = "Spiegelen", Description = "30 seconde per meter", Minutes = 1, Amount = 2};

			BranchNorms branchNorm = new BranchNorms
			{
				BranchId = testBranch.Id,
				NormId = vulNorm.Id,
				Minutes = vulNorm.Minutes * 2,
				Amount = vulNorm.Amount * 2
			};

			BranchNorms branchNorm2 = new BranchNorms
			{
				BranchId = testBranch.Id,
				NormId = uitlaadNorm.Id,
				Minutes = uitlaadNorm.Minutes * 2,
				Amount = uitlaadNorm.Amount * 2
			};
			BranchNorms branchNorm3 = new BranchNorms
			{
				BranchId = testBranch.Id,
				NormId = kassaNorm.Id,
				Minutes = kassaNorm.Minutes * 2,
				Amount = kassaNorm.Amount * 2
			};
			BranchNorms branchNorm4 = new BranchNorms
			{
				BranchId = testBranch.Id,
				NormId = versNorm.Id,
				Minutes = versNorm.Minutes * 2,
				Amount = versNorm.Amount * 2
			};

			BranchNorms branchNorm5 = new BranchNorms
			{
				BranchId = testBranch.Id,
				NormId = spiegelNorm.Id,
				Minutes = spiegelNorm.Minutes * 2,
				Amount = spiegelNorm.Amount * 2
			};
			modelBuilder.Entity<Department>().HasData(kassaDepartment, versDepartment, vakkenvullenDepartment);
			modelBuilder.Entity<Branch>().HasData(testBranch);
			modelBuilder.Entity<OpeningHours>().HasData(alwaysOpenHours);
			modelBuilder.Entity<Norm>().HasData(uitlaadNorm, vulNorm, kassaNorm, versNorm, spiegelNorm);
			modelBuilder.Entity<BranchNorms>().HasData(branchNorm);
			base.OnModelCreating(modelBuilder);
		}
	}
}
