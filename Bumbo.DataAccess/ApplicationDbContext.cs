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
        { }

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
				.HasOne(employee => employee.Branch)
				.WithMany(b => b.Employees)
				.HasForeignKey(employee => employee.BranchId);
			#endregion

			modelBuilder.Entity<Token>()
	            .HasMany(token => token.CheckIns)
	            .WithOne(checkIn => checkIn.Token)
	            .HasForeignKey(checkIn => checkIn.TokenUUID);

			/*
			 * Composite Keys
			 */
			modelBuilder.Entity<Forecast>().HasKey(forecast => new { forecast.BranchId, forecast.Date, forecast.DepartmentName });
			modelBuilder.Entity<Vacation>().HasKey(v => new { v.EmployeeId, v.Start, v.End });
			modelBuilder.Entity<Availability>().HasKey(a => new { a.EmployeeId, a.Start, a.End });
			modelBuilder.Entity<ShiftPlanned>().HasKey(s => new { s.Begin, s.End, s.EmployeeId, s.DepartmentName });
			modelBuilder.Entity<ShiftWorked>().HasKey(s => new { s.Begin, s.End, s.EmployeeId, s.DepartmentName });
			modelBuilder.Entity<DepartmentEmployees>().HasKey(de => new { de.EmployeeId, de.DepartmentName });
			modelBuilder.Entity<OpeningHours>().HasKey(openingHours => new { openingHours.BranchId, openingHours.TimeOpen });
			modelBuilder.Entity<CheckIn>().HasKey(c => new { c.TokenUUID, c.In });
			modelBuilder.Entity<SchoolSchedule>().HasKey(s => new { s.EmployeeId, s.Date });

			/*
			 * Seed Data
			 */
			Department kassaDepartment = new Department() { Name = "kassa" };
			Department versDepartment = new Department() { Name = "vers" };
			Department vakkenvullenDepartment = new Department() { Name = "vakkenvullen" };

			Branch testBranch = new Branch() { Id = 1, City = "Den Bosch", PostalCode = "1234 AB", Address = "Sesamstraat", HouseNumber = "123", ShelfMeters = 200 };

			OpeningHours alwaysOpenHours = new OpeningHours() { BranchId = 1, TimeOpen = DateTime.Now, TimeClosed = null };
			Function function = new Function{Name = "Medewerker"};

			Norm uitlaadNorm = new Norm() { Id = 1, Task = "Coli uitladen", Description = "5 minuten", Minutes = 5, Amount = 1 };
			Norm vulNorm = new Norm() { Id = 2, Task = "Vakken vullen", Description = "30 minuten per coli", Minutes = 30, Amount = 1 };
			Norm kassaNorm = new Norm() { Id = 3, Task = "Kassa", Description = "1 Kassiere 30 klanten per uur", Amount = 30 };
			Norm versNorm = new Norm() { Id = 4, Task = "Vers", Description = "1 medewerker per 100 klanten per uur", Amount = 100 };
			Norm spiegelNorm = new Norm() { Id = 5, Task = "Spiegelen", Description = "30 seconde per meter", Minutes = 1, Amount = 2 };
			Employee employee = new Employee { Id = "bd18f87f-7340-44a1-a739-97e67b8a4226", FirstName = "Thomas", Infix = "van", LastName = "Gaalen",
				Birthdate = DateTime.Now, Scale = 6, PhoneNumber = "0643980123", PostalCode = "4207MS", Email = "Thomas@example.com", HouseNumber = "1", IsSick = false,
				EmploymentDate = DateTime.Today , BranchId = testBranch.Id, FunctionName = "Medewerker"};
			
			ShiftPlanned shiftOne = new ShiftPlanned { Begin = DateTime.Now, End = DateTime.Now, EmployeeId = employee.Id, DepartmentName = versDepartment.Name};
			ShiftPlanned shiftTwo = new ShiftPlanned { Begin = DateTime.Parse("Nov 20 2020"), End =  DateTime.Parse("Nov 20 2020"), EmployeeId = employee.Id, DepartmentName = versDepartment.Name};
			ShiftPlanned third = new ShiftPlanned { Begin = DateTime.Parse("Nov 30 2020"), End =  DateTime.Parse("Nov 30 2020"), EmployeeId = employee.Id, DepartmentName = versDepartment.Name};
			
			modelBuilder.Entity<Department>().HasData(kassaDepartment, versDepartment, vakkenvullenDepartment);
            modelBuilder.Entity<Branch>().HasData(testBranch);
            modelBuilder.Entity<OpeningHours>().HasData(alwaysOpenHours);
            modelBuilder.Entity<Norm>().HasData(uitlaadNorm, vulNorm, kassaNorm, versNorm, spiegelNorm);
            
            modelBuilder.Entity<Function>().HasData(function);
            modelBuilder.Entity<Employee>().HasData(employee);
            modelBuilder.Entity<ShiftPlanned>().HasData(shiftOne, shiftTwo, third);


            base.OnModelCreating(modelBuilder);
        }
    }
}
