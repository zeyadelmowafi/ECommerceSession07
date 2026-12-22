using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ECommerce.InfraStructure.Identity.Data;

public sealed class StoreIdentityDbContextFactory : IDesignTimeDbContextFactory<StoreIdentityDbContext>
{
    public StoreIdentityDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ECOMMERCE_IDENTITY_CONNECTION")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=ECommerceIdentitySession05Identity;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";

        var options = new DbContextOptionsBuilder<StoreIdentityDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new StoreIdentityDbContext(options);
    }
}
