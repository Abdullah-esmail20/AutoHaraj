// Services — Backend API ile iletişim için HTTP client
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace AutoHaraj.App.Services;

// Requirement #20: Service Interface
public interface IApiClient
{
    Task<T?> GetAsync<T>(string url);
    Task<T?> PostAsync<T>(string url, object body);
    Task PostAsync(string url, object body);
    Task<bool> PutAsync(string url, object body);
    Task<bool> PatchAsync(string url);
    Task<bool> DeleteAsync(string url);
}

// Requirement #21: Service Class
public class ApiClient : IApiClient
{
    private readonly HttpClient _http;
    private readonly AuthState _auth;

    // JSON deserialize ayarları (camelCase için)
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    // Constructor — DI ile bağımlılıklar enjekte edilir
    public ApiClient(HttpClient http, AuthState auth)
    {
        _http = http;
        _auth = auth;
    }

    // ============== Her istekten önce JWT token'ı ekle ==============
    private void AttachToken()
    {
        // Önce mevcut header'ı temizle (eski/eskimiş token kalmaması için)
        _http.DefaultRequestHeaders.Remove("Authorization");
        _http.DefaultRequestHeaders.Authorization = null;

        if (_auth.IsLoggedIn && _auth.CurrentUser is not null)
        {
            // Yeni token'ı ekle
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _auth.CurrentUser.Token);

            System.Diagnostics.Debug.WriteLine(
                $"[AUTH] Token ekleniyor (kullanıcı: {_auth.CurrentUser.Username}, " +
                $"token uzunluğu: {_auth.CurrentUser.Token.Length}, " +
                $"süresi dolma: {_auth.CurrentUser.ExpiresAt})");
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("[AUTH] Token YOK — kullanıcı giriş yapmamış!");
        }
    }

    // ============== GET ==============
    public async Task<T?> GetAsync<T>(string url)
    {
        AttachToken();
        try
        {
            var response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode) return default;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(json, JsonOpts);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"GET error: {ex.Message}");
            return default;
        }
    }

    // ============== POST (yanıt bekleyen) ==============
    public async Task<T?> PostAsync<T>(string url, object body)
    {
        AttachToken();
        try
        {
            var jsonContent = JsonSerializer.Serialize(body, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            System.Diagnostics.Debug.WriteLine($"[API POST] {url}  body={jsonContent}");

            var content = new StringContent(
                jsonContent,
                System.Text.Encoding.UTF8,
                "application/json");

            var response = await _http.PostAsync(url, content);

            // ===== Debug: tüm response bilgilerini yazdır =====
            var responseBody = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine($"[API POST] Status: {(int)response.StatusCode} {response.StatusCode}");
            System.Diagnostics.Debug.WriteLine($"[API POST] Response: {responseBody}");

            if (!response.IsSuccessStatusCode)
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(responseBody, JsonOpts);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"POST error: {ex.Message}");
            return default;
        }
    }

    // ============== POST (yanıt beklemeyen — örn. logout) ==============
    public async Task PostAsync(string url, object body)
    {
        AttachToken();
        try
        {
            await _http.PostAsJsonAsync(url, body);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"POST error: {ex.Message}");
        }
    }

    // ============== PUT ==============
    public async Task<bool> PutAsync(string url, object body)
    {
        AttachToken();
        try
        {
            var response = await _http.PutAsJsonAsync(url, body);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"PUT error: {ex.Message}");
            return false;
        }
    }

    // ============== PATCH ==============
    public async Task<bool> PatchAsync(string url)
    {
        AttachToken();
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Patch, url);
            var response = await _http.SendAsync(request);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"PATCH error: {ex.Message}");
            return false;
        }
    }

    // ============== DELETE ==============
    public async Task<bool> DeleteAsync(string url)
    {
        AttachToken();
        try
        {
            var response = await _http.DeleteAsync(url);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DELETE error: {ex.Message}");
            return false;
        }
    }
}