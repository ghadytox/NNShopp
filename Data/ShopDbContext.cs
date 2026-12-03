using Microsoft.EntityFrameworkCore;
using NNShop.Models;

namespace NNShop.Data;

public class ShopDbContext(DbContextOptions<ShopDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ShopOrder> Orders => Set<ShopOrder>();
    public DbSet<ShopOrderItem> OrderItems => Set<ShopOrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().Property(product => product.Price).HasPrecision(10, 2);
        modelBuilder.Entity<ShopOrder>().Property(order => order.Total).HasPrecision(10, 2);
        modelBuilder.Entity<ShopOrderItem>().Property(item => item.UnitPrice).HasPrecision(10, 2);
        modelBuilder.Entity<ShopOrder>()
            .HasMany(order => order.Items)
            .WithOne(item => item.ShopOrder)
            .HasForeignKey(item => item.ShopOrderId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ShopOrderItem>()
            .HasOne(item => item.Product)
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ShopOrder>().HasIndex(order => order.OrderNumber).IsUnique();
        modelBuilder.Entity<Product>().HasIndex(product => product.Category);
    }
}
