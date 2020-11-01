using System;
using System.Collections.Generic;
using System.Text;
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
        {
            Database.Migrate();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Forecasts>().HasKey(f => new { f.BranchesId, f.DepartmentName });
            modelBuilder.Entity<Branches>().HasMany(o => o.Forecasts).WithOne(m => m.Branche);
            modelBuilder.Entity<Branches>().HasMany(o => o.Norms).WithOne(m => m.Branche);
            modelBuilder.Entity<Departments>().HasMany(o => o.Forecasts).WithOne(m => m.Department);

            var kassaDepartment = new Departments() { Name = "kassa" };
            var versDepartment = new Departments() { Name = "vers" };
            var vakkenvullenDepartment = new Departments() { Name = "vakkenvullen" };

            var testBranch = new Branches() { BranchesId = 1, City = "den Bosch", PostalCode = "1234 AB", Address = "Sesamstraat", Housenumber = "123" };

            var uitlaadNorm = new Norms() { NormsId = 1, BranchesId = 1, Task = "Coli uitladen", Description = "5 minuten", minutes = 5, amount = 1 };
            var vulNorm = new Norms() { NormsId = 2, BranchesId = 1, Task = "Vakken vullen", Description = "30 minuten per coli", minutes = 30, amount = 1 };
            var kassaNorm = new Norms() { NormsId = 3, BranchesId = 1, Task = "Kassa", Description = "1 Kassiere 30 klanten per uur", amount = 30 };
            var versNorm = new Norms() { NormsId = 4, BranchesId = 1, Task = "Vers", Description = "1 medewerker per 100 klanten per uur",  amount = 100 };
            var spiegelNorm = new Norms() { NormsId = 5, BranchesId = 1, Task = "Spiegelen", Description = "30 seconde per meter", minutes = 1, amount = 2 };

            modelBuilder.Entity<Departments>().HasData(kassaDepartment, versDepartment, vakkenvullenDepartment);
            modelBuilder.Entity<Branches>().HasData(testBranch);
            modelBuilder.Entity<Norms>().HasData(uitlaadNorm, vulNorm, kassaNorm, versNorm, spiegelNorm);


            base.OnModelCreating(modelBuilder);
        }
    }
}
