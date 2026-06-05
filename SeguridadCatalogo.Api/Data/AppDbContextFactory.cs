using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SeguridadCatalogo.Api.Data;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var currentDirectory = Directory.GetCurrentDirectory();

        var projectDirectory = currentDirectory;

        if (!File.Exists(Path.Combine(projectDirectory, "appsettings.json")))
        {
            projectDirectory = Path.Combine(currentDirectory, "SeguridadCatalogo.Api");
        }

        if (!File.Exists(Path.Combine(projectDirectory, "appsettings.json")))
        {
            projectDirectory = AppContext.BaseDirectory;
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(projectDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("No se encontró la cadena de conexión DefaultConnection.");
        }

        Console.WriteLine($"Usando conexión EF: {connectionString}");

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        optionsBuilder.UseSqlServer(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}
