using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace MvcCreditApp.Data
{
    public class CreditContextFactory : IDesignTimeDbContextFactory<CreditContext>
    {
        public CreditContext CreateDbContext(string[] args)
        {
            var basePath = Directory.GetCurrentDirectory();

            Console.WriteLine("CURRENT DIR: " + basePath); // 👈 ВОТ СЮДА

            var builder = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            var config = builder.Build();

            var optionsBuilder = new DbContextOptionsBuilder<CreditContext>();

            optionsBuilder.UseSqlServer(
                config.GetConnectionString("CreditContext")
            );

            return new CreditContext(optionsBuilder.Options);
        }
    }
}