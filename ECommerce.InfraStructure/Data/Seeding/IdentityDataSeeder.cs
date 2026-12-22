using ECommerce.Domain.Contracts;
using ECommerce.InfraStructure.Identity.Data;
using ECommerce.InfraStructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ECommerce.InfraStructure.Data.Seeding;

internal sealed class IdentityDataSeeder(
    StoreIdentityDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IConfiguration configuration,
    ILogger<IdentityDataSeeder> logger) : IDataSeeder
{
    private static readonly string[] Roles = ["Admin", "SuperAdmin"];

    public async Task SeedDataAsync(CancellationToken ct = default)
    {
        try
        {
            if ((await dbContext.Database.GetPendingMigrationsAsync(ct)).Any())
                await dbContext.Database.MigrateAsync(ct);

            foreach (var roleName in Roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!result.Succeeded)
                        logger.LogWarning("Could not seed role {Role}: {Errors}", roleName,
                            string.Join("; ", result.Errors.Select(error => error.Description)));
                }
            }

            const string email = "admin@local.test";
            var admin = await userManager.FindByEmailAsync(email);
            if (admin is null)
            {
                var password = configuration["IdentitySeed:AdminPassword"];
                if (string.IsNullOrWhiteSpace(password))
                {
                    logger.LogWarning("Identity seed user was skipped because IdentitySeed:AdminPassword is not configured.");
                    return;
                }

                admin = new ApplicationUser
                {
                    UserName = "demo.admin",
                    Email = email,
                    EmailConfirmed = true,
                    FirstName = "Demo",
                    LastName = "Admin"
                };

                var createResult = await userManager.CreateAsync(admin, password);
                if (!createResult.Succeeded)
                {
                    logger.LogWarning("Could not seed demo admin: {Errors}",
                        string.Join("; ", createResult.Errors.Select(error => error.Description)));
                    return;
                }
            }

            if (!await userManager.IsInRoleAsync(admin, "SuperAdmin"))
            {
                var roleResult = await userManager.AddToRoleAsync(admin, "SuperAdmin");
                if (!roleResult.Succeeded)
                    logger.LogWarning("Could not assign SuperAdmin to the demo user: {Errors}",
                        string.Join("; ", roleResult.Errors.Select(error => error.Description)));
            }

            logger.LogInformation("Identity database migration and seeding completed.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Identity database migration or seeding failed.");
            throw;
        }
    }
}
