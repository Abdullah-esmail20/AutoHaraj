// Endpoints — Authentication HTTP uçları
using System.Security.Claims;
using AutoHaraj.Api.DTOs;
using AutoHaraj.Api.Services;

namespace AutoHaraj.Api.Endpoints;

// Requirement #2: Minimal API
// Requirement #12: Login, #13: Logout, #14: Change password
public static class AuthEndpoints
{
    // Extension method — WebApplication'a yeni bir endpoint grubu ekler
    public static void MapAuthEndpoints(this WebApplication app)
    {
        // Tüm auth uçları /api/auth altında toplanır
        var group = app.MapGroup("/api/auth").WithTags("Authentication");

        // ============== POST /api/auth/login ==============
        // Requirement #12: Kullanıcı girişi
        group.MapPost("/login", async (LoginDto dto, IAuthService svc) =>
        {
            // Requirement #23: Validation
            if (string.IsNullOrWhiteSpace(dto.Username) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return Results.BadRequest(new
                {
                    message = "Kullanıcı adı ve şifre zorunludur."
                });
            }

            // Login işlemi
            var result = await svc.LoginAsync(dto);

            // Başarılı → 200 OK + token
            // Başarısız → 401 Unauthorized
            return result is null
                ? Results.Unauthorized()
                : Results.Ok(result);
        });

        // ============== POST /api/auth/register ==============
        group.MapPost("/register", async (RegisterDto dto, IAuthService svc) =>
        {
            // Validation
            if (string.IsNullOrWhiteSpace(dto.Username) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return Results.BadRequest(new
                {
                    message = "Tüm alanlar zorunludur."
                });
            }

            try
            {
                var result = await svc.RegisterAsync(dto);
                return Results.Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                // Kullanıcı adı veya email zaten alınmış
                return Results.BadRequest(new { message = ex.Message });
            }
        });

        // ============== POST /api/auth/logout ==============
        // Requirement #13: Logout
        // Stateless JWT'de logout = istemci token'ı silmeli
        // Sunucu sadece "OK" döner (token blacklist yapmıyoruz, basit tutuyoruz)
        group.MapPost("/logout", () =>
            Results.Ok(new { message = "Çıkış yapıldı." }))
            .RequireAuthorization();   // Sadece giriş yapmış kullanıcılar

        // ============== POST /api/auth/change-password ==============
        // Requirement #14: Şifre değiştirme
        group.MapPost("/change-password", async (
            ChangePasswordDto dto,
            HttpContext ctx,
            IAuthService svc) =>
        {
            // Giriş yapmış kullanıcının ID'sini token'dan al
            var userId = GetCurrentUserId(ctx);
            if (userId is null) return Results.Unauthorized();

            // Validation
            if (string.IsNullOrWhiteSpace(dto.OldPassword) ||
                string.IsNullOrWhiteSpace(dto.NewPassword) ||
                dto.NewPassword.Length < 6)
            {
                return Results.BadRequest(new
                {
                    message = "Yeni şifre en az 6 karakter olmalıdır."
                });
            }

            // Şifre değiştir
            var ok = await svc.ChangePasswordAsync(userId.Value, dto);
            return ok
                ? Results.Ok(new { message = "Şifre güncellendi." })
                : Results.BadRequest(new { message = "Eski şifre hatalı." });
        }).RequireAuthorization();
    }

    // Yardımcı method — JWT token'dan kullanıcı ID'sini çeker
    private static int? GetCurrentUserId(HttpContext ctx)
    {
        var sub = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? ctx.User.FindFirstValue("sub");
        return int.TryParse(sub, out var id) ? id : null;
    }
}