using FulfillmentService.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FulfillmentService.API.Data;

public static class FulfillmentDbSeeder
{
    public static async Task SeedAsync(FulfillmentDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.VoucherStocks.AnyAsync())
        {
            return;
        }

        // Seed stok voucher digital untuk produk Steam Wallet & Google Play (matching CatalogDbSeeder)
        var steam60Id = Guid.Parse("b1000000-0000-0000-0000-000000000011");
        var steam120Id = Guid.Parse("b1000000-0000-0000-0000-000000000012");
        var gplay50Id = Guid.Parse("b1000000-0000-0000-0000-000000000013");
        var gplay100Id = Guid.Parse("b1000000-0000-0000-0000-000000000014");

        var vouchers = new List<VoucherStock>
        {
            new() { ProductId = steam60Id, VoucherCode = "STM60-ABCD-1111-EFGH" },
            new() { ProductId = steam60Id, VoucherCode = "STM60-IJKL-2222-MNOP" },
            new() { ProductId = steam120Id, VoucherCode = "STM120-QRST-3333-UVWX" },
            new() { ProductId = gplay50Id, VoucherCode = "GPLY50-1010-2020-3030" },
            new() { ProductId = gplay50Id, VoucherCode = "GPLY50-4040-5050-6060" },
            new() { ProductId = gplay100Id, VoucherCode = "GPLY100-7070-8080-9090" }
        };

        db.VoucherStocks.AddRange(vouchers);
        await db.SaveChangesAsync();
    }
}

