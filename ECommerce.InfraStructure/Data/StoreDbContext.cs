using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.InfraStructure.Data;

public sealed class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductBrand> ProductBrands => Set<ProductBrand>();
    public DbSet<ProductType> ProductTypes => Set<ProductType>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<DeliveryMethod> DeliveryMethods => Set<DeliveryMethod>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(120).IsRequired();
            entity.Property(p => p.Description).HasMaxLength(1000).IsRequired();
            entity.Property(p => p.Price).HasPrecision(10, 2);
            entity.Property(p => p.PictureUrl).HasMaxLength(300);
            entity.HasOne(p => p.ProductBrand).WithMany(b => b.Products).HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(p => p.ProductType).WithMany(t => t.Products).HasForeignKey(p => p.TypeId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ProductBrand>().HasIndex(b => b.Name).IsUnique();
        modelBuilder.Entity<ProductType>().HasIndex(t => t.Name).IsUnique();

        modelBuilder.Entity<DeliveryMethod>(entity =>
        {
            entity.Property(x => x.ShortName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(500).IsRequired();
            entity.Property(x => x.DeliveryTime).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Cost).HasPrecision(10, 2);
        });
        modelBuilder.Entity<DeliveryMethod>().HasData(
            new DeliveryMethod { Id = 1, ShortName = "UPS1", Description = "Fastest delivery", DeliveryTime = "1-2 Days", Cost = 10m },
            new DeliveryMethod { Id = 2, ShortName = "UPS2", Description = "Get it within 5 days", DeliveryTime = "2-5 Days", Cost = 5m },
            new DeliveryMethod { Id = 3, ShortName = "UPS3", Description = "Slower but cheap", DeliveryTime = "5-10 Days", Cost = 2m },
            new DeliveryMethod { Id = 4, ShortName = "FREE", Description = "Free! You get what you pay for", DeliveryTime = "1-2 Weeks", Cost = 0m });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.BuyerEmail).HasMaxLength(256).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
            entity.OwnsOne(x => x.ShipToAddress);
            entity.HasOne(x => x.DeliveryMethod).WithMany().HasForeignKey(x => x.DeliveryMethodId).OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(x => x.Items).WithOne().OnDelete(DeleteBehavior.Cascade);
            entity.Ignore(x => x.Subtotal);
            entity.Ignore(x => x.Total);
            entity.Ignore(x => x.DeliveryMethodCost);
        });
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(x => x.Price).HasPrecision(10, 2);
            entity.OwnsOne(x => x.ItemOrdered);
        });
    }
}
