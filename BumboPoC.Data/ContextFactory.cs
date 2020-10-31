using BumboPoC.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace BumboPoC
{

    public class ContextFactory : IDesignTimeDbContextFactory<BumboContext>
    {
        private IConfiguration Configuration => new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        public BumboContext CreateDbContext(String[] args)
        {
            var builder = new DbContextOptionsBuilder<BumboContext>();
            builder.UseSqlServer(Configuration.GetConnectionString("Bumbo"));
            return new BumboContext(builder.Options);
        }
    }
}