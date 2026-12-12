using BakeryOrderControl.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BakeryOrderControl.Persistence;

public class BakeryDbContext : DbContext
{
    public BakeryDbContext(DbContextOptions<BakeryDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
            e.Property(c => c.Phone).HasMaxLength(30).IsRequired();
            e.Property(c => c.Email).HasMaxLength(120);
            e.Property(c => c.Address).HasMaxLength(200);
            e.HasIndex(c => c.Name);                       // faster customer search
        });

        // One table for all products (Table-Per-Hierarchy) with a "ProductType" column.
        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(100).IsRequired();
            e.Property(p => p.BasePrice).HasPrecision(18, 2);
            e.HasDiscriminator<string>("ProductType")
                .HasValue<Cake>("Cake")
                .HasValue<Cupcake>("Cupcake")
                .HasValue<Cookie>("Cookie")
                .HasValue<Bread>("Bread")
                .HasValue<Pastry>("Pastry")
                .HasValue<Drink>("Drink");
        });
        modelBuilder.Entity<FlavoredProduct>().Property(p => p.Flavor).HasMaxLength(50);

        modelBuilder.Entity<Order>(e =>
        {
            e.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(o => o.OrderDate);                  // faster search by date
            e.HasIndex(o => o.Status);
            e.HasOne(o => o.Customer).WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(o => o.Items).WithOne()
                .HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(e =>
        {
            e.Property(i => i.UnitPrice).HasPrecision(18, 2);
            e.HasOne(i => i.Product).WithMany()
                .HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
