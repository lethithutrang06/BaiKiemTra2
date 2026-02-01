using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;
using QuanLyCLBPick.Model;

public class PickleballDbContextFactory
    : IDesignTimeDbContextFactory<PickleballDBContext>
{
    public PickleballDBContext CreateDbContext(string[] args)
    {
        // Xác định đúng thư mục chứa appsettings.json
        var basePath = Directory.GetCurrentDirectory();

        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json")
            .Build();

        var connectionString = config.GetConnectionString("DefaultConnection");

        var optionsBuilder = new DbContextOptionsBuilder<PickleballDBContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new PickleballDBContext(optionsBuilder.Options);
    }
}
