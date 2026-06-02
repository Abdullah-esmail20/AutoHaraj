// Domain katmanı — Kullanıcı entity'si (üye + admin)
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace AutoHaraj.Api.Domain;


public class User : BaseEntity
{
    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    // E-posta adresi — benzersiz olmalı
    [Required, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    // Hash'lenmiş şifre — DİKKAT: gerçek şifre asla saklanmaz!
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    // İletişim için telefon numarası (opsiyonel)
    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    [MaxLength(20)]
    public string Role { get; set; } = "Member";

    public List<Listing> Listings { get; set; } = new();
}