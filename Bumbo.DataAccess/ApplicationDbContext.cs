using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Bumbo.DataAccess.Models;
using RolesHelper = Bumbo.DataAccess.Helpers.Roles;
using DepartmentsHelper = Bumbo.DataAccess.Helpers.Departments;
using Bumbo.DataAccess.Helpers;

namespace Bumbo.DataAccess
{
	public class ApplicationDbContext : IdentityDbContext
	{
		public const string DEVELOPMENT = "development";
		public const string PRODUCTION = "production";

		public static string CurrentConnectionString { get; set; }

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

		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options)
		{
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			SetIdentifyingRelationships(modelBuilder);
			SetCompositeKeys(modelBuilder);
			SetSeedData(modelBuilder);
			base.OnModelCreating(modelBuilder);
		}

		/*
		 * These need explicit FK definitions in the Fluent API because they are part of the PK.
		 */
		protected virtual void SetIdentifyingRelationships(ModelBuilder modelBuilder)
		{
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

			#region Linking Tables

			modelBuilder.Entity<BranchNorms>()
				.HasOne(branchNorm => branchNorm.Branch)
				.WithMany(branch => branch.BranchNorms)
				.HasForeignKey(branchNorm => branchNorm.BranchId);

			modelBuilder.Entity<BranchNorms>()
				.HasOne(branchNorm => branchNorm.Norm)
				.WithMany(norm => norm.BranchNorms)
				.HasForeignKey(branchNorm => branchNorm.NormId);

			modelBuilder.Entity<DepartmentEmployees>()
				.HasOne(s => s.Employee)
				.WithMany(s => s.Departments)
				.HasForeignKey(s => s.EmployeeId);

			modelBuilder.Entity<DepartmentEmployees>()
				.HasOne(s => s.Department)
				.WithMany(s => s.Employees)
				.HasForeignKey(s => s.DepartmentName);

			#endregion
		}

		protected virtual void SetCompositeKeys(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Forecast>().HasKey(forecast => new { forecast.BranchId, forecast.Date, forecast.DepartmentName });
			modelBuilder.Entity<Vacation>().HasKey(v => new { v.EmployeeId, v.Start, v.End });
			modelBuilder.Entity<Availability>().HasKey(a => new { a.EmployeeId, a.Start, a.End });
			modelBuilder.Entity<ShiftPlanned>().HasKey(s => new { s.Begin, s.End, s.EmployeeId, s.DepartmentName });
			modelBuilder.Entity<ShiftWorked>().HasKey(s => new { s.Begin, s.End, s.EmployeeId, s.DepartmentName });
			modelBuilder.Entity<DepartmentEmployees>().HasKey(de => new { de.EmployeeId, de.DepartmentName });
			modelBuilder.Entity<OpeningHours>().HasKey(openingHours => new { openingHours.BranchId, openingHours.TimeOpen });
			modelBuilder.Entity<CheckIn>().HasKey(c => new { c.EmployeeId, c.In });
			modelBuilder.Entity<SchoolSchedule>().HasKey(s => new { s.EmployeeId, s.Start, s.End });
			modelBuilder.Entity<BranchNorms>().HasKey(branch => new { branch.BranchId, branch.NormId });
		}

		protected virtual void SetSeedData(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Department>().HasData(SeedLib.kassaDepartment, SeedLib.versDepartment, SeedLib.vakkenvullenDepartment);
			modelBuilder.Entity<Branch>().HasData(SeedLib.branches);
			modelBuilder.Entity<OpeningHours>().HasData(SeedLib.openingHours);
			modelBuilder.Entity<Norm>().HasData(SeedLib.norms);
			modelBuilder.Entity<BranchNorms>().HasData(SeedLib.branchNorm);
			modelBuilder.Entity<Function>().HasData(SeedLib.managerFunction, SeedLib.employeeFunction);
		}
	}
}
