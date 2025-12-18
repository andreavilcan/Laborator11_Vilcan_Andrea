using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Vilcan_Andrea_Lab11.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        // IMPORTANT: host.docker.internal pe Mac
        var connectionString = "Server=localhost,1433;Database=Vilcan_Andrea_Lab11;User Id=sa;Password=25Noiembrie@2004;TrustServerCertificate=True;";

        optionsBuilder.UseSqlServer(connectionString);
        return new AppDbContext(optionsBuilder.Options);
    }
}