// Pages — Şifre değiştirme sayfası
// Requirement #14: Change password
// Requirement #23: Validation
using AutoHaraj.App.Services;

namespace AutoHaraj.App.Pages;

public partial class ChangePasswordPage : ContentPage
{
    private readonly IApiClient _api;

    public ChangePasswordPage(IApiClient api)
    {
        InitializeComponent();
        _api = api;
    }

    // ============== Şifreyi Değiştir ==============
    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;
        SuccessLabel.IsVisible = false;

        // ===== Requirement #23: Validation =====
        var oldPwd = OldPasswordEntry.Text ?? string.Empty;
        var newPwd = NewPasswordEntry.Text ?? string.Empty;
        var confirm = ConfirmPasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(oldPwd))
        {
            ShowError("Mevcut şifreyi girin.");
            return;
        }

        if (newPwd.Length < 6)
        {
            ShowError("Yeni şifre en az 6 karakter olmalıdır.");
            return;
        }

        if (newPwd != confirm)
        {
            ShowError("Yeni şifreler eşleşmiyor.");
            return;
        }

        if (newPwd == oldPwd)
        {
            ShowError("Yeni şifre eskisinden farklı olmalıdır.");
            return;
        }

        // ===== Loading =====
        SetLoading(true);

        try
        {
            // Backend'e change-password isteği gönder
            var response = await _api.PostAsync<object>("/api/auth/change-password", new
            {
                oldPassword = oldPwd,
                newPassword = newPwd
            });

            if (response is not null)
            {
                // ===== Başarılı! =====
                ShowSuccess("✅ Şifreniz başarıyla değiştirildi.");

                // Form alanlarını temizle
                OldPasswordEntry.Text = string.Empty;
                NewPasswordEntry.Text = string.Empty;
                ConfirmPasswordEntry.Text = string.Empty;
            }
            else
            {
                ShowError("Mevcut şifre hatalı. Lütfen tekrar deneyin.");
            }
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

    // ============== İptal ==============
    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//listings");
    }

    // ============== ☰ Hamburger ==============
    private void OnHamburgerClicked(object? sender, EventArgs e)
    {
        if (Shell.Current is not null)
            Shell.Current.FlyoutIsPresented = true;
    }

    // ============== Yardımcılar ==============
    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }

    private void ShowSuccess(string message)
    {
        SuccessLabel.Text = message;
        SuccessLabel.IsVisible = true;
    }

    private void SetLoading(bool isLoading)
    {
        LoadingIndicator.IsRunning = isLoading;
        LoadingIndicator.IsVisible = isLoading;
        SaveButton.IsEnabled = !isLoading;
    }
}