using AutoHaraj.App.Models;
using AutoHaraj.App.Services;

namespace AutoHaraj.App.Pages;

public partial class LoginPage : ContentPage
{
    private readonly IApiClient _api;
    private readonly AuthState _auth;

    // Constructor — DI ile bağımlılıklar enjekte edilir
    public LoginPage(IApiClient api, AuthState auth)
    {
        InitializeComponent();
        _api = api;
        _auth = auth;
    }

    // ============== Giriş Yap düğmesi ==============
    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        // Hata mesajını temizle
        ErrorLabel.IsVisible = false;

        // ===== Requirement #23: Client-side validation =====
        var username = UsernameEntry.Text?.Trim() ?? string.Empty;
        var password = PasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(username))
        {
            ShowError("Lütfen kullanıcı adınızı girin.");
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            ShowError("Lütfen şifrenizi girin.");
            return;
        }

        if (password.Length < 6)
        {
            ShowError("Şifre en az 6 karakter olmalıdır.");
            return;
        }

        // ===== Loading başlat =====
        SetLoading(true);

        try
        {
            System.Diagnostics.Debug.WriteLine($"[LOGIN] Trying with username='{username}', password='{password}'");
            // Backend'e login isteği gönder
            var response = await _api.PostAsync<AuthResponse>("/api/auth/login", new
            {
                username,
                password
            });

            if (response is null || string.IsNullOrEmpty(response.Token))
            {
                ShowError("Kullanıcı adı veya şifre hatalı.");
                return;
            }

            // ===== Başarılı! Oturumu kaydet ve ana sayfaya geç =====
            _auth.SetCurrentUser(response);

            // Ana uygulamayı (Shell) başlat
            Application.Current!.MainPage = new AppShell();
        }
        catch (Exception ex)
        {
            ShowError($"Bağlantı hatası: {ex.Message}");
        }
        finally
        {
            SetLoading(false);
        }
    }

    // ============== Kayıt Ol düğmesi ==============
    private async void OnRegisterClicked(object? sender, EventArgs e)
    {
        // DI'dan RegisterPage'i al
        var services = Application.Current!.Handler.MauiContext!.Services;
        var registerPage = services.GetRequiredService<RegisterPage>();

        // RegisterPage'e geç
        await Navigation.PushAsync(registerPage);
    }

    // ============== Yardımcı: hata göster ==============
    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }


    private void SetLoading(bool isLoading)
    {
        LoadingIndicator.IsRunning = isLoading;
        LoadingIndicator.IsVisible = isLoading;

   
        UsernameEntry.IsEnabled = !isLoading;
        PasswordEntry.IsEnabled = !isLoading;
    }
}