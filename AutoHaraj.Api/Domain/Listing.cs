// Domain katmanı — İlan entity'si (sistemin kalbi)
using System.ComponentModel.DataAnnotations;

namespace AutoHaraj.Api.Domain;


public class Listing : BaseEntity
{
    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(1500)]
    public string Description { get; set; } = string.Empty;

    [Range(1, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(1900, 2100)]
    public int Year { get; set; }

    public int? Mileage { get; set; }

    [MaxLength(30)]
    public string? FuelType { get; set; }

    [MaxLength(30)]
    public string? Transmission { get; set; }

    // Renk
    [MaxLength(30)]
    public string? Color { get; set; }

    // Şehir — zorunlu
    [Required, MaxLength(60)]
    public string City { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string ContactPhone { get; set; } = string.Empty;

 
    public string? ImageUrl { get; set; }

    public bool IsNegotiable { get; set; }

    public bool IsSold { get; set; }


    // Hangi kategori? (Otomobil / Motosiklet / Bisiklet)
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int BrandId { get; set; }
    public Brand? Brand { get; set; }

    public int OwnerUserId { get; set; }
    public User? Owner { get; set; }
}