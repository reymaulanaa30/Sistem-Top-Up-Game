using CatalogService.API.Models;
using Microsoft.EntityFrameworkCore;
using TopupDist.Contracts.Enums;

namespace CatalogService.API.Data;

public static class CatalogDbSeeder
{
    public static async Task SeedAsync(CatalogDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Games.AnyAsync())
        {
            return;
        }

        var mlbbId = Guid.Parse("a1000000-0000-0000-0000-000000000001");
        var valoId = Guid.Parse("a1000000-0000-0000-0000-000000000002");
        var ffId = Guid.Parse("a1000000-0000-0000-0000-000000000003");
        var steamId = Guid.Parse("a1000000-0000-0000-0000-000000000004");
        var gplayId = Guid.Parse("a1000000-0000-0000-0000-000000000005");

        var games = new List<Game>
        {
            new()
            {
                Id = mlbbId,
                Slug = "mobile-legends",
                Name = "Mobile Legends: Bang Bang",
                Category = GameCategory.Topup,
                Publisher = "Moonton",
                Description = "Topup Diamond Mobile Legends resmi, proses cepat 1-3 detik dengan User ID & Zone ID.",
                IconUrl = "https://placehold.co/400x400/1e293b/38bdf8?text=MLBB",
                RequiresZoneId = true,
                Products =
                {
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000001"), Name = "86 Diamonds (78 + 8 Bonus)", ProviderCode = "MLBB-86", Price = 22500m },
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000002"), Name = "172 Diamonds (156 + 16 Bonus)", ProviderCode = "MLBB-172", Price = 44500m },
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000003"), Name = "257 Diamonds (234 + 23 Bonus)", ProviderCode = "MLBB-257", Price = 66500m },
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000004"), Name = "Weekly Diamond Pass", ProviderCode = "MLBB-WDP", Price = 28000m }
                }
            },
            new()
            {
                Id = valoId,
                Slug = "valorant",
                Name = "VALORANT",
                Category = GameCategory.Topup,
                Publisher = "Riot Games",
                Description = "Topup Valorant Points (VP) instan menggunakan Riot ID (contoh: Player#SEA).",
                IconUrl = "https://placehold.co/400x400/1e293b/f43f5e?text=VALORANT",
                RequiresZoneId = false,
                Products =
                {
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000005"), Name = "475 Valorant Points", ProviderCode = "VALO-475", Price = 55000m },
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000006"), Name = "1000 Valorant Points", ProviderCode = "VALO-1000", Price = 110000m },
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000007"), Name = "2050 Valorant Points", ProviderCode = "VALO-2050", Price = 218000m }
                }
            },
            new()
            {
                Id = ffId,
                Slug = "free-fire",
                Name = "Free Fire",
                Category = GameCategory.Topup,
                Publisher = "Garena",
                Description = "Topup Diamond Free Fire legal dan aman hanya dengan Player ID.",
                IconUrl = "https://placehold.co/400x400/1e293b/f59e0b?text=FREE+FIRE",
                RequiresZoneId = false,
                Products =
                {
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000008"), Name = "140 Diamonds", ProviderCode = "FF-140", Price = 20000m },
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000009"), Name = "355 Diamonds", ProviderCode = "FF-355", Price = 49000m },
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000010"), Name = "720 Diamonds", ProviderCode = "FF-720", Price = 97000m }
                }
            },
            new()
            {
                Id = steamId,
                Slug = "steam-wallet-idr",
                Name = "Steam Wallet Code (IDR)",
                Category = GameCategory.Voucher,
                Publisher = "Valve",
                Description = "Voucher kode Steam Wallet Region Indonesia dikirim langsung setelah pembayaran.",
                IconUrl = "https://placehold.co/400x400/1e293b/6366f1?text=STEAM",
                RequiresZoneId = false,
                Products =
                {
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000011"), Name = "Steam Wallet IDR 60.000", ProviderCode = "STEAM-60K", Price = 63000m },
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000012"), Name = "Steam Wallet IDR 120.000", ProviderCode = "STEAM-120K", Price = 125000m }
                }
            },
            new()
            {
                Id = gplayId,
                Slug = "google-play-idr",
                Name = "Google Play Gift Card (IDR)",
                Category = GameCategory.Voucher,
                Publisher = "Google",
                Description = "Kode Voucher Google Play Indonesia untuk pembelian aplikasi & item in-game.",
                IconUrl = "https://placehold.co/400x400/1e293b/10b981?text=GPLAY",
                RequiresZoneId = false,
                Products =
                {
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000013"), Name = "Google Play IDR 50.000", ProviderCode = "GPLAY-50K", Price = 52500m },
                    new Product { Id = Guid.Parse("b1000000-0000-0000-0000-000000000014"), Name = "Google Play IDR 100.000", ProviderCode = "GPLAY-100K", Price = 104000m }
                }
            }
        };

        db.Games.AddRange(games);
        await db.SaveChangesAsync();
    }
}

