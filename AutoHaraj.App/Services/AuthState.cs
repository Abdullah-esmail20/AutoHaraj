// Services — Mevcut kullanıcı oturumunu yönetir (Preferences ile kalıcı saklar)
using AutoHaraj.App.Models;

namespace AutoHaraj.App.Services;

// Singleton — uygulama boyunca tek bir kopya
public class AuthState
{
    // Mevcut giriş yapmış kullanıcı (null = giriş yapılmamış)
    public AuthResponse? CurrentUser { get; private set; }

    // Kullanıcı giriş yapmış mı?
    // Token boş değilse VE süresi dolmamışsa true
    public bool IsLoggedIn =>
        CurrentUser is not null &&
        !string.IsNullOrEmpty(CurrentUser.Token) &&
        CurrentUser.ExpiresAt > DateTime.UtcNow;

    // Admin mi?
    public bool IsAdmin => CurrentUser?.Role == "Admin";

    // Mevcut kullanıcı ID'si
    public int? CurrentUserId => CurrentUser?.UserId;

    // ============== Kullanıcı bilgisini ayarla + Preferences'a kaydet ==============
    public void SetCurrentUser(AuthResponse user)
    {
        CurrentUser = user;

        // Uygulama kapansa bile bilgiler kaybolmasın
        Preferences.Set("auth_token", user.Token);
        Preferences.Set("auth_user_id", user.UserId);
        Preferences.Set("auth_username", user.Username);
        Preferences.Set("auth_role", user.Role);
        Preferences.Set("auth_expires_at", user.ExpiresAt.ToString("O"));
    }

    // ============== Uygulama başladığında çağrılır ==============
    // Daha önce kaydedilmiş oturum varsa geri yükler
    public void TryRestore()
    {
        var token = Preferences.Get("auth_token", string.Empty);
        if (string.IsNullOrEmpty(token)) return;

        var expiresStr = Preferences.Get("auth_expires_at", string.Empty);
        if (!DateTime.TryParse(expiresStr, out var expires) || expires <= DateTime.UtcNow)
        {
            // Token süresi dolmuşsa temizle
            Clear();
            return;
        }

        CurrentUser = new AuthResponse
        {
            Token = token,
            UserId = Preferences.Get("auth_user_id", 0),
            Username = Preferences.Get("auth_username", string.Empty),
            Role = Preferences.Get("auth_role", "Member"),
            ExpiresAt = expires
        };
    }

    // ============== Çıkış — her şeyi temizle ==============
    // Requirement #13: Logout
    public void Clear()
    {
        CurrentUser = null;
        Preferences.Remove("auth_token");
        Preferences.Remove("auth_user_id");
        Preferences.Remove("auth_username");
        Preferences.Remove("auth_role");
        Preferences.Remove("auth_expires_at");
    }
}