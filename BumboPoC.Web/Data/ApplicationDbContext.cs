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
            modelBuilder.Entity<Departments>().HasMany(o => o.Norms).WithOne(m => m.Department);
            base.OnModelCreating(modelBuilder);
        }
    }
}
