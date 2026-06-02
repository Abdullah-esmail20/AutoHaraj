// Services — JWT (JSON Web Token) üretici
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoHaraj.Api.Domain;
using Microsoft.IdentityModel.Tokens;

namespace AutoHaraj.Api.Services;

// Requirement #20: Service Interface (DI sözleşmesi)
public interface IJwtTokenGenerator
{
    // Kullanıcı için JWT üretir, expiresAt out parametresi olarak döner
    string GenerateToken(User user, out DateTime expiresAt);
}

// Requirement #21: Service Class (implementation)
public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _config;

    public JwtTokenGenerator(IConfiguration config) => _config = config;

    public string GenerateToken(User user, out DateTime expiresAt)
    {
        var issuer = _config["Jwt:Issuer"] ?? "AutoHaraj";
        var audience = _config["Jwt:Audience"] ?? "AutoHaraj-Client";
        var key = _config["Jwt:Key"] ?? "DefaultDevKey_ChangeInProd_32Chars!";
        var hours = int.Parse(_config["Jwt:ExpiryHours"] ?? "12");

        // Token'ın bitiş zamanı = şimdi + ayarlanan saat sayısı
        expiresAt = DateTime.UtcNow.AddHours(hours);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,  user.Id.ToString()),

            // Kullanıcı adı
            new Claim(JwtRegisteredClaimNames.Name, user.Username),

            new Claim(ClaimTypes.NameIdentifier,    user.Id.ToString()),
            new Claim(ClaimTypes.Name,              user.Username),

            new Claim(ClaimTypes.Role,              user.Role),

            new Claim(JwtRegisteredClaimNames.Jti,  Guid.NewGuid().ToString()),
        };

        // İmzalama anahtarını üret
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        // JWT token'ı oluştur
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds);

        // Token'ı string'e çevir ve döndür
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}