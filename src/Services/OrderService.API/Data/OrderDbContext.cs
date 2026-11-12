using Microsoft.EntityFrameworkCore;
using OrderService.API.Models;

namespace OrderService.API.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(o => o.Id);
            entity.HasIndex(o => o.OrderNumber).IsUnique();
            entity.HasIndex(o => o.IdempotencyKey).IsUnique();
            entity.Property(o => o.Amount).HasPrecision(18, 2);
            entity.Property(o => o.PaymentMethod).HasConversion<string>().HasMaxLength(30);
            entity.Property(o => o.Status).HasConversion<string>().HasMaxLength(30);
        });

        modelBuilder.Entity<IdempotencyRecord>(entity =>
        {
            entity.ToTable("IdempotencyRecords");
            entity.HasKey(r => r.Key);
        });
    }
}

