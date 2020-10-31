using System;
using Microsoft.EntityFrameworkCore;

namespace BumboPoC.Data
{
    public class BumboContext : DbContext
    {
        public BumboContext(DbContextOptions<BumboContext> options) : base(options)
        {
            Database.Migrate();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
