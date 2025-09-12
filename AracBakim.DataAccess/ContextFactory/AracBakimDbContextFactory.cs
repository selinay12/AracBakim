using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;
using AracBakim.DataAccess.Context;

namespace AracBakim.DataAccess.ContextFactory
{
    public class AracBakimDbContextFactory : IDesignTimeDbContextFactory<AracBakimDbContext>
    {
        public AracBakimDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "WebApi"))
                .AddJsonFile("appsettings.json")
                .Build();

            var builder = new DbContextOptionsBuilder<AracBakimDbContext>();
            var connectionString = configuration.GetConnectionString("sqlConnection");
            builder.UseSqlServer(connectionString);

            return new AracBakimDbContext(builder.Options);
        }
    }
}
