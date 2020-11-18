using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bumbo.DataAccess;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Bumbo.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
	        ContextFactory factory = new ContextFactory();
            factory.CreateDbContext(args);
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
