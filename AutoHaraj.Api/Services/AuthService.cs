// Services — Authentication iş mantığı (Login, Register, Change Password)
using AutoHaraj.Api.Data;
using AutoHaraj.Api.Domain;
using AutoHaraj.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AutoHaraj.Api.Services;

// Requirement #20: Service Interface
public interface IAuthService
{
    // Requirement #12: Login
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);

    // Yeni kullanıcı kaydı
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

    // Requirement #14: Şifre değiştirme
    Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto);
}

// Requirement #21: Service Class
public class AuthService : IAuthService
{
    private readonly AppDbContext _context;

    // JWT üretici
    private readonly IJwtTokenGenerator _jwt;

    public AuthService(AppDbContext context, IJwtTokenGenerator jwt)
    {
        _context = context;
        _jwt = jwt;
    }

    // ============== Login ==============
    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        // Kullanıcı adına göre kullanıcıyı bul
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == dto.Username);

        // Kullanıcı yoksa veya şifre yanlışsa null dön
        if (user is null) return null;
        if (!PasswordHasher.Verify(dto.Password, user.PasswordHash)) return null;

        // JWT token üret
        var token = _jwt.GenerateToken(user, out var expiresAt);

        // İstemciye dönecek yanıtı oluştur
        return new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            Username = user.Username,
            Role = user.Role,
            ExpiresAt = expiresAt
        };
    }

    // ============== Register ==============
    // Yeni Member hesabı oluşturur
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        // Requirement #23: Validation — kullanıcı adı veya email zaten var mı?
        if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
            throw new InvalidOperationException("Bu kullanıcı adı zaten alınmış.");

        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            throw new InvalidOperationException("Bu e-posta zaten kayıtlı.");

        // Yeni kullanıcı oluştur
        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = PasswordHasher.Hash(dto.Password),  // Şifreyi hash'le!
            PhoneNumber = dto.PhoneNumber,
            Role = "Member",                            // Varsayılan rol
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Kayıt sonrası otomatik giriş — token üret
        var token = _jwt.GenerateToken(user, out var expiresAt);

        return new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            Username = user.Username,
            Role = user.Role,
            ExpiresAt = expiresAt
        };
    }

    // ============== Change Password ==============
    // Requirement #14: Şifre değiştirme
    public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        // Kullanıcıyı bul
        var user = await _context.Users.FindAsync(userId);
        if (user is null) return false;

        // Eski şifreyi doğrula
        if (!PasswordHasher.Verify(dto.OldPassword, user.PasswordHash)) return false;

        // Yeni şifreyi hash'le ve kaydet
        user.PasswordHash = PasswordHasher.Hash(dto.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;       // Requirement #11: audit
        user.UpdatedByUserId = userId;

        await _context.SaveChangesAsync();
        return true;
    }
}