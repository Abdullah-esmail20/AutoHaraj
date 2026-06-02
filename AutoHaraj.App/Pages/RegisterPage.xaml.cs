// Pages — Yeni kullanıcı kayıt sayfası
// Requirement #23: Form validation
using AutoHaraj.App.Models;
using AutoHaraj.App.Services;

namespace AutoHaraj.App.Pages;

public partial class RegisterPage : ContentPage
{
    private readonly IApiClient _api;
    private readonly AuthState _auth;

    public RegisterPage(IApiClient api, AuthState auth)
    {
        InitializeComponent();
        _api = api;
        _auth = auth;
    }

    // ============== Kayıt Ol düğmesi ==============
    private async void OnRegisterClicked(object? sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        // ===== Validation (Requirement #23) =====
        var username = UsernameEntry.Text?.Trim() ?? string.Empty;
        var email = EmailEntry.Text?.Trim() ?? string.Empty;
        var phone = PhoneEntry.Text?.Trim();
        var password = PasswordEntry.Text ?? string.Empty;
        var confirm = PasswordConfirmEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
        {
            ShowError("Kullanıcı adı en az 3 karakter olmalıdır.");
            return;
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            ShowError("Geçerli bir e-posta giriniz.");
            return;
        }

        if (password.Length < 6)
        {
            ShowError("Şifre en az 6 karakter olmalıdır.");
            return;
        }

        if (password != confirm)
        {
            ShowError("Şifreler eşleşmiyor.");
            return;
        }

        // ===== Loading =====
        SetLoading(true);

        try
        {
            // Backend'e register isteği gönder
            var response = await _api.PostAsync<AuthResponse>("/api/auth/register", new
            {
                username,
                email,
                password,
                phoneNumber = phone
            });

            if (response is null || string.IsNullOrEmpty(response.Token))
            {
                ShowError("Kayıt başarısız. Kullanıcı adı veya e-posta zaten kullanılıyor olabilir.");
                return;
            }

            // ===== Başarılı! Otomatik giriş =====
            _auth.SetCurrentUser(response);

            await DisplayAlert("Başarılı! 🎉",
                "Hesabın oluşturuldu ve giriş yaptın.",
                "Tamam");

            // Ana uygulamayı aç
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

    // ============== Geri dön düğmesi ==============
    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    // ============== Yardımcılar ==============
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
        EmailEntry.IsEnabled = !isLoading;
        PhoneEntry.IsEnabled = !isLoading;
        PasswordEntry.IsEnabled = !isLoading;
        PasswordConfirmEntry.IsEnabled = !isLoading;
    }
}