using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.IO;

namespace KitchenCore.Infrastructure.Persistence;

public sealed class KitchenCoreDbContextFactory : IDesignTimeDbContextFactory<KitchenCoreDbContext>
{
    public KitchenCoreDbContext CreateDbContext(string[] args)
    {
        string solutionRoot = FindSolutionRoot(Directory.GetCurrentDirectory());
        string instanceDirectory = Path.Combine(solutionRoot, "instance");
        Directory.CreateDirectory(instanceDirectory);
        string databasePath = Path.Combine(instanceDirectory, "kitchencore.db");
        var optionsBuilder = new DbContextOptionsBuilder<KitchenCoreDbContext>();

        optionsBuilder.UseSqlite($"Data Source={databasePath}");

        return new KitchenCoreDbContext(optionsBuilder.Options);
    }

    private static string FindSolutionRoot(string startDirectory)
    {
        DirectoryInfo? directory = new(startDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "KitchenCore.sln")))
            {
                return directory.FullName;
            }
            directory = directory.Parent;
        }
        throw new DirectoryNotFoundException("Could not locate the KitchenCore solution directory.");
    }
}