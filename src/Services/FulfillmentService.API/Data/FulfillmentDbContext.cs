using FulfillmentService.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FulfillmentService.API.Data;

public class FulfillmentDbContext : DbContext
{
    public FulfillmentDbContext(DbContextOptions<FulfillmentDbContext> options) : base(options)
    {
    }

    public DbSet<VoucherStock> VoucherStocks => Set<VoucherStock>();
    public DbSet<FulfillmentLog> FulfillmentLogs => Set<FulfillmentLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<VoucherStock>(entity =>
        {
            entity.ToTable("VoucherStocks");
            entity.HasKey(v => v.Id);
            entity.HasIndex(v => v.VoucherCode).IsUnique();
            entity.HasIndex(v => new { v.ProductId, v.IsUsed });
        });

        modelBuilder.Entity<FulfillmentLog>(entity =>
        {
            entity.ToTable("FulfillmentLogs");
            entity.HasKey(l => l.Id);
            entity.Property(l => l.Status).HasConversion<string>().HasMaxLength(20);
        });
    }
}

