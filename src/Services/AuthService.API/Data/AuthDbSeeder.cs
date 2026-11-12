using AuthService.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TopupDist.Contracts.Enums;

namespace AuthService.API.Data;

public static class AuthDbSeeder
{
    public static async Task SeedAsync(AuthDbContext db, IPasswordHasher<AppUser> hasher)
    {
        await db.Database.EnsureCreatedAsync();

        if (!await db.Users.AnyAsync())
        {
            var admin = new AppUser
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                FullName = "Administrator TopupDist",
                Email = "admin@topupdist.local",
                Role = UserRole.Admin,
                CreatedAtUtc = DateTime.UtcNow
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

            var customer = new AppUser
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                FullName = "Demo Gamer",
                Email = "user@topupdist.local",
                Role = UserRole.Customer,
                CreatedAtUtc = DateTime.UtcNow
            };
            customer.PasswordHash = hasher.HashPassword(customer, "User123!");

            db.Users.AddRange(admin, customer);
            await db.SaveChangesAsync();
        }
    }
}

