using AracBakim.DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WebApi.ContextFactory
{
    public class AracBakimDbContextFactory : IDesignTimeDbContextFactory<AracBakimDbContext>
    {
        public AracBakimDbContext CreateDbContext(string[] args)
        {
            // configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile
                ("appsettings.json").Build();

            //dbcontextoptionsbuilder
            var builder = new DbContextOptionsBuilder<AracBakimDbContext>()
     .UseSqlServer(configuration.GetConnectionString("sqlConnection"),
         prj => prj.MigrationsAssembly("AracBakim.DataAccess"));
            return new AracBakimDbContext(builder.Options);



        }
    }
}
