// DTOs — Authentication için kullanılan veri taşıma nesneleri
using System.ComponentModel.DataAnnotations;

namespace AutoHaraj.Api.DTOs;

// Requirement #23: Validation — DataAnnotations ile

// ============== Giriş için ==============
// İstemciden gelen login isteği
public class LoginDto
{
    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;
}

// ============== Kayıt için ==============
// Yeni kullanıcı oluşturma isteği
public class RegisterDto
{
    [Required, MinLength(3), MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6), MaxLength(100)]
    public string Password { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }
}

// ============== Şifre değiştirme için ==============
public class ChangePasswordDto
{
    [Required]
    public string OldPassword { get; set; } = string.Empty;

    [Required, MinLength(6), MaxLength(100)]
    public string NewPassword { get; set; } = string.Empty;
}

// ============== Sunucu yanıtı ==============
// Login veya register başarılı olduğunda istemciye dönen veri
public class AuthResponseDto
{
    // JWT token — istemci bunu sonraki isteklerde gönderir
    public string Token { get; set; } = string.Empty;

    public int UserId { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    // Token'ın geçerlilik bitiş zamanı (UTC)
    public DateTime ExpiresAt { get; set; }
}