using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DocIntel.Infrastructure.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        
        var basePath = FindApiProjectPath();

        Console.WriteLine($"[AppDbContextFactory] Reading config from: {basePath}");

        var configuration = new ConfigurationBuilder()
    .SetBasePath(basePath)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: false)
    .Build();

        var connectionString = configuration
            .GetConnectionString("DefaultConnection");

        Console.WriteLine($"[AppDbContextFactory] Connection string: {connectionString}");

        if (string.IsNullOrEmpty(connectionString))
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' not found. " +
                $"Looked in: {basePath}");

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }

    private static string FindApiProjectPath()
    {
    
        var current = new DirectoryInfo(Directory.GetCurrentDirectory());

        while (current != null)
        {
          
            var sln = current.GetFiles("*.sln").FirstOrDefault();
            if (sln != null)
            {
                var apiPath = Path.Combine(current.FullName, "DocIntel.API");
                if (Directory.Exists(apiPath))
                    return apiPath;
            }

            current = current.Parent;
        }

       
        var fallback = Path.Combine(Directory.GetCurrentDirectory(), "..", "DocIntel.API");
        return Path.GetFullPath(fallback);
    }
}