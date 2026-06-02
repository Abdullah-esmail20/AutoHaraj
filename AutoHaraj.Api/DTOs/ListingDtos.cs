// DTOs — İlan (Listing) için veri taşıma nesneleri
using System.ComponentModel.DataAnnotations;

namespace AutoHaraj.Api.DTOs;


public class ListingCreateDto
{
    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(1500)]
    public string Description { get; set; } = string.Empty;

    // Fiyat sıfırdan büyük olmalı
    [Range(1, double.MaxValue, ErrorMessage = "Fiyat sıfırdan büyük olmalıdır.")]
    public decimal Price { get; set; }

    [Range(1900, 2100)]
    public int Year { get; set; }

    // Kilometre — bisiklet için boş bırakılabilir
    public int? Mileage { get; set; }

    [MaxLength(30)]
    public string? FuelType { get; set; }

    [MaxLength(30)]
    public string? Transmission { get; set; }

    [MaxLength(30)]
    public string? Color { get; set; }

    [Required, MaxLength(60)]
    public string City { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string ContactPhone { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsNegotiable { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int BrandId { get; set; }
}

// ============== İlan detay yanıtı ==============
// İstemciye dönen tam ilan bilgisi (Category ve Brand isimleri dahil)
public class ListingDetailDto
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

    // İlişkili tablolardan gelen okuma alanları
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? CategoryIcon { get; set; }

    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;

    public int OwnerUserId { get; set; }
    public string OwnerUsername { get; set; } = string.Empty;

    // Requirement #11: Audit bilgileri
    public DateTime CreatedAt { get; set; }
    public int? CreatedByUserId { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedByUserId { get; set; }
}

// ============== Listeleme filtresi ==============
// Requirement #7: Çeşitli kriterlere göre filtreleme
// GET /api/listings?categoryId=1&city=Isparta&minPrice=100000
public class ListingFilterDto
{
    public int? CategoryId { get; set; }
    public int? BrandId { get; set; }
    public string? City { get; set; }
    public string? Search { get; set; }       // başlık veya açıklamada ara
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinYear { get; set; }
    public bool? NegotiableOnly { get; set; }
    public bool? IncludeSold { get; set; }     // varsayılan false (satılanları gizle)
    public int? OwnerUserId { get; set; }     // "ilanlarım" için
}