using System;
using System.Collections.Generic;
using System.Text;
using BumboPoC.Web.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BumboPoC.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public DbSet<Branche> Branches { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Forecast> Forecasts { get; set; }
        public DbSet<Norms> Norms { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Forecast>()
	            .HasKey(f => new { f.BranchesId, f.Date });
            modelBuilder.Entity<Branche>()
	            .HasMany(o => o.Forecasts)
	            .WithOne(m => m.Branch);
            modelBuilder.Entity<Branche>()
	            .HasMany(o => o.Norms)
	            .WithOne(m => m.Branch);
            modelBuilder.Entity<Department>()
	            .HasMany(o => o.Forecasts);
            modelBuilder.Entity<Employee>()
                .HasMany(o => o.Vacations);

            var kassaDepartment = new Department() { Name = "kassa" };
            var versDepartment = new Department() { Name = "vers" };
            var vakkenvullenDepartment = new Department() { Name = "vakkenvullen" };

            var testBranch = new Branche() { BranchesId = 1, City = "den Bosch", PostalCode = "1234 AB", Address = "Sesamstraat", HouseNumber = "123", ShelfMeters = 200 };

            var uitlaadNorm = new Norms() { NormsId = 1, BranchesId = 1, Task = "Coli uitladen", Description = "5 minuten", Minutes = 5, Amount = 1 };
            var vulNorm = new Norms() { NormsId = 2, BranchesId = 1, Task = "Vakken vullen", Description = "30 minuten per coli", Minutes = 30, Amount = 1 };
            var kassaNorm = new Norms() { NormsId = 3, BranchesId = 1, Task = "Kassa", Description = "1 Kassiere 30 klanten per uur", Amount = 30 };
            var versNorm = new Norms() { NormsId = 4, BranchesId = 1, Task = "Vers", Description = "1 medewerker per 100 klanten per uur",  Amount = 100 };
            var spiegelNorm = new Norms() { NormsId = 5, BranchesId = 1, Task = "Spiegelen", Description = "30 seconde per meter", Minutes = 1, Amount = 2 };

            modelBuilder.Entity<Department>().HasData(kassaDepartment, versDepartment, vakkenvullenDepartment);
            modelBuilder.Entity<Branche>().HasData(testBranch);
            modelBuilder.Entity<Norms>().HasData(uitlaadNorm, vulNorm, kassaNorm, versNorm, spiegelNorm);
            //modelBuilder.Entity<Forecasts>().HasData(new Forecasts() { Date = DateTime.Today, ColiExpected = 10, BranchesId = 1, CustomersExpected = 500, EstimatedHours_Kassa = 70 });

            base.OnModelCreating(modelBuilder);
        }
    }
}
