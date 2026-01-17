using Microsoft.EntityFrameworkCore;
using Ecommerce.Api.Domain.Entities;

namespace Ecommerce.Api.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Define your DbSets here
    // public DbSet<Product> Products { get; set; } = null!;
    // public DbSet<Category> Categories { get; set; } = null!;
    // public DbSet<Order> Orders { get; set; } = null!;
    // public DbSet<OrderItem> OrderItems { get; set; } = null!;
    // public DbSet<User> Users { get; set; } = null!;
    // public DbSet<Cart> Carts { get; set; } = null!;
    // public DbSet<CartItem> CartItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure entity relationships and constraints here
        // Example:
        // modelBuilder.Entity<Product>()
        //     .HasOne(p => p.Category)
        //     .WithMany(c => c.Products)
        //     .HasForeignKey(p => p.CategoryId);

        // modelBuilder.Entity<OrderItem>()
        //     .HasOne(oi => oi.Order)
        //     .WithMany(o => o.OrderItems)
        //     .HasForeignKey(oi => oi.OrderId);
    }
}
