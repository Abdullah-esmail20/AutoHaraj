// Data — Veritabanını ilk verilerle doldurur (categories, brands, admin)
using AutoHaraj.Api.Domain;
using AutoHaraj.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace AutoHaraj.Api.Data;

// Idempotent — birden fazla kez çağrılması güvenlidir
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Bekleyen migration'ları uygula (varsa)
        await context.Database.MigrateAsync();

        // ============== Kategoriler ==============
        // Sadece tablo boşsa ekle (tekrar tekrar eklemesin)
        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(
                new Category { Name = "Otomobil", Icon = "🚗" },
                new Category { Name = "Motosiklet", Icon = "🏍️" },
                new Category { Name = "Bisiklet", Icon = "🚴" }
            );
            await context.SaveChangesAsync();
        }

        // ============== Markalar ==============
        if (!await context.Brands.AnyAsync())
        {
            // Önce kategorileri DB'den çek (ID'leri kullanmak için)
            var car = await context.Categories.FirstAsync(c => c.Name == "Otomobil");
            var moto = await context.Categories.FirstAsync(c => c.Name == "Motosiklet");
            var cycle = await context.Categories.FirstAsync(c => c.Name == "Bisiklet");

            context.Brands.AddRange(
                // Otomobil markaları
                new Brand { Name = "Toyota", CategoryId = car.Id },
                new Brand { Name = "Honda", CategoryId = car.Id },
                new Brand { Name = "Volkswagen", CategoryId = car.Id },
                new Brand { Name = "BMW", CategoryId = car.Id },
                new Brand { Name = "Mercedes-Benz", CategoryId = car.Id },
                new Brand { Name = "Renault", CategoryId = car.Id },
                new Brand { Name = "Ford", CategoryId = car.Id },
                new Brand { Name = "Hyundai", CategoryId = car.Id },
                new Brand { Name = "Fiat", CategoryId = car.Id },
                new Brand { Name = "Opel", CategoryId = car.Id },

                // Motosiklet markaları
                new Brand { Name = "Yamaha", CategoryId = moto.Id },
                new Brand { Name = "Honda", CategoryId = moto.Id },
                new Brand { Name = "Kawasaki", CategoryId = moto.Id },
                new Brand { Name = "Suzuki", CategoryId = moto.Id },
                new Brand { Name = "Ducati", CategoryId = moto.Id },
                new Brand { Name = "BMW", CategoryId = moto.Id },
                new Brand { Name = "KTM", CategoryId = moto.Id },

                // Bisiklet markaları
                new Brand { Name = "Trek", CategoryId = cycle.Id },
                new Brand { Name = "Specialized", CategoryId = cycle.Id },
                new Brand { Name = "Giant", CategoryId = cycle.Id },
                new Brand { Name = "Scott", CategoryId = cycle.Id },
                new Brand { Name = "Bianchi", CategoryId = cycle.Id },
                new Brand { Name = "Cannondale", CategoryId = cycle.Id }
            );
            await context.SaveChangesAsync();
        }

        // ============== Admin kullanıcısı ==============
        // Sadece hiç kullanıcı yoksa admin oluştur
        if (!await context.Users.AnyAsync())
        {
            context.Users.Add(new User
            {
                Username = "admin",
                Email = "admin@autoharaj.local",
                PasswordHash = PasswordHasher.Hash("Admin123!"),
                Role = "Admin",
                PhoneNumber = "+90 555 000 0000"
            });
            await context.SaveChangesAsync();
        }
    }
}