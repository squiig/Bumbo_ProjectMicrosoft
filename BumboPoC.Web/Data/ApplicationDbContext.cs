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
        public DbSet<Branches> Branches { get; set; }
        public DbSet<Departments> Departments { get; set; }
        public DbSet<Forecasts> Forecasts { get; set; }
        public DbSet<Norms> Norms { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Forecasts>()
	            .HasKey(f => new { f.BranchesId, f.Date, f.DepartmentName });
            modelBuilder.Entity<Branches>()
	            .HasMany(o => o.Forecasts)
	            .WithOne(m => m.Branch);
            modelBuilder.Entity<Branches>()
	            .HasMany(o => o.Norms)
	            .WithOne(m => m.Branch);
            modelBuilder.Entity<Departments>()
	            .HasMany(o => o.Forecasts)
	            .WithOne(m => m.Department);

            var kassaDepartment = new Departments() { Name = "kassa" };
            var versDepartment = new Departments() { Name = "vers" };
            var vakkenvullenDepartment = new Departments() { Name = "vakkenvullen" };

            var testBranch = new Branches() { BranchesId = 1, City = "den Bosch", PostalCode = "1234 AB", Address = "Sesamstraat", HouseNumber = "123", ShelfMeters = 200 };

            var uitlaadNorm = new Norms() { NormsId = 1, BranchesId = 1, Task = "Coli uitladen", Description = "5 minuten", Minutes = 5, Amount = 1 };
            var vulNorm = new Norms() { NormsId = 2, BranchesId = 1, Task = "Vakken vullen", Description = "30 minuten per coli", Minutes = 30, Amount = 1 };
            var kassaNorm = new Norms() { NormsId = 3, BranchesId = 1, Task = "Kassa", Description = "1 Kassiere 30 klanten per uur", Amount = 30 };
            var versNorm = new Norms() { NormsId = 4, BranchesId = 1, Task = "Vers", Description = "1 medewerker per 100 klanten per uur",  Amount = 100 };
            var spiegelNorm = new Norms() { NormsId = 5, BranchesId = 1, Task = "Spiegelen", Description = "30 seconde per meter", Minutes = 1, Amount = 2 };

            modelBuilder.Entity<Departments>().HasData(kassaDepartment, versDepartment, vakkenvullenDepartment);
            modelBuilder.Entity<Branches>().HasData(testBranch);
            modelBuilder.Entity<Norms>().HasData(uitlaadNorm, vulNorm, kassaNorm, versNorm, spiegelNorm);
            modelBuilder.Entity<Forecasts>().HasData(new Forecasts() { Date = DateTime.Today, DepartmentName = "vers", Coli_Expected = 10, BranchesId = 1, Customers_Expected = 500, Hours_Needed = 70 });

            base.OnModelCreating(modelBuilder);
        }
    }
}
