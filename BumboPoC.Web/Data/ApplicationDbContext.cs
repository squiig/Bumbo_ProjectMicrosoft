using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.Web.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Forecast> Forecasts { get; set; }
        public DbSet<Norm> Norms { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Forecast>()
	            .HasKey(forecast => new { BranchesId = forecast.BranchId, forecast.Date });
            modelBuilder.Entity<Branch>()
	            .HasMany(branch => branch.Forecasts)
	            .WithOne(forecast => forecast.Branch);
            modelBuilder.Entity<Branch>()
	            .HasMany(branch => branch.Norms)
	            .WithOne(norm => norm.Branch);
            modelBuilder.Entity<Branch>()
	            .HasMany(branch => branch.OpeningHours)
	            .WithOne(openingHours => openingHours.Branch);
			modelBuilder.Entity<Department>()
	            .HasMany(department => department.Forecasts);
            modelBuilder.Entity<Employee>()
                .HasMany(employee => employee.Vacations);

            var kassaDepartment = new Department() { Name = "kassa" };
            var versDepartment = new Department() { Name = "vers" };
            var vakkenvullenDepartment = new Department() { Name = "vakkenvullen" };

			var alwaysOpenHours = new OpeningHours() { BranchId = 1, TimeOpen = DateTime.Now, TimeClosed = null };

            var testBranch = new Branch() { Id = 1, City = "Den Bosch", PostalCode = "1234 AB", Address = "Sesamstraat", HouseNumber = "123", ShelfMeters = 200 };

            var uitlaadNorm = new Norm() { Id = 1, BranchId = 1, Task = "Coli uitladen", Description = "5 minuten", Minutes = 5, Amount = 1 };
            var vulNorm = new Norm() { Id = 2, BranchId = 1, Task = "Vakken vullen", Description = "30 minuten per coli", Minutes = 30, Amount = 1 };
            var kassaNorm = new Norm() { Id = 3, BranchId = 1, Task = "Kassa", Description = "1 Kassiere 30 klanten per uur", Amount = 30 };
            var versNorm = new Norm() { Id = 4, BranchId = 1, Task = "Vers", Description = "1 medewerker per 100 klanten per uur",  Amount = 100 };
            var spiegelNorm = new Norm() { Id = 5, BranchId = 1, Task = "Spiegelen", Description = "30 seconde per meter", Minutes = 1, Amount = 2 };

            modelBuilder.Entity<Department>().HasData(kassaDepartment, versDepartment, vakkenvullenDepartment);
            modelBuilder.Entity<Branch>().HasData(testBranch);
            modelBuilder.Entity<OpeningHours>().HasData(alwaysOpenHours);
            modelBuilder.Entity<Norm>().HasData(uitlaadNorm, vulNorm, kassaNorm, versNorm, spiegelNorm);
            //modelBuilder.Entity<Forecasts>().HasData(new Forecasts() { Date = DateTime.Today, ColiExpected = 10, Id = 1, CustomersExpected = 500, EstimatedHours_Kassa = 70 });

            base.OnModelCreating(modelBuilder);
        }
    }
}
