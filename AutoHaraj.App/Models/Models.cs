// Models — API'den gelen JSON yanıtlarına eşleşen sınıflar
namespace AutoHaraj.App.Models;

// ============== Auth ==============
// API'nin login/register sonrası dönen veri
public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

// ============== Category ==============
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Icon { get; set; }

    // Picker'da görünmesi için: "🚗 Otomobil"
    public string DisplayName =>
        string.IsNullOrEmpty(Icon) ? Name : $"{Icon} {Name}";

    // Picker varsayılan olarak ToString() çağırır
    public override string ToString() => DisplayName;
}

// ============== Brand ==============
public class Brand
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public override string ToString() => Name;
}

// ============== Listing (görüntüleme için tam detay) ==============
public class Listing
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Year { get; set; }
    public int? Mileage { get; set; }
    public string? FuelType { get; set; }
    public string? Transmission { get; set; }
    public string? Color { get; set; }
    public string City { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsNegotiable { get; set; }
    public bool IsSold { get; set; }

    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? CategoryIcon { get; set; }

    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;

    public int OwnerUserId { get; set; }
    public string OwnerUsername { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public int? CreatedByUserId { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedByUserId { get; set; }

    // ===== XAML binding için yardımcı görüntüleme alanları =====

    // Fiyatın güzel görünmesi için: "450,000 ₺"
    public string PriceDisplay => $"{Price:N0} ₺";

    // Kart altına: "Toyota • 2018 • Isparta"
    public string SubtitleLine => $"{BrandName} • {Year} • {City}";

    // Kategori rozeti: "🚗 Otomobil"
    public string CategoryBadge =>
        string.IsNullOrEmpty(CategoryIcon) ? CategoryName : $"{CategoryIcon} {CategoryName}";

    // Kilometre gösterimi
    public string MileageDisplay =>
        Mileage.HasValue ? $"{Mileage:N0} km" : "—";
}

// ============== ListingCreate (yeni ilan / güncelleme için) ==============
public class ListingCreate
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Year { get; set; }
    public int? Mileage { get; set; }
    public string? FuelType { get; set; }
    public string? Transmission { get; set; }
    public string? Color { get; set; }
    public string City { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsNegotiable { get; set; }
    public int CategoryId { get; set; }
    public int BrandId { get; set; }
}