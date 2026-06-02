// Domain katmanı — Kategori entity'si (Otomobil / Motosiklet / Bisiklet)
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace AutoHaraj.Api.Domain;

public class Category : BaseEntity
{
    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Icon { get; set; }

    public List<Brand> Brands { get; set; } = new();

    public List<Listing> Listings { get; set; } = new();
}