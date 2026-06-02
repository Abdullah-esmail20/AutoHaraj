// Domain katmanı — Marka entity'si (Toyota, Yamaha, Trek, ...)
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace AutoHaraj.Api.Domain;


public class Brand : BaseEntity
{
    // Marka adı — zorunlu, en fazla 60 karakter
    [Required, MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public List<Listing> Listings { get; set; } = new();
}