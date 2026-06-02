// AppShell — Ana navigasyon + Flyout footer'daki çıkış
// Requirement #13: Logout
using AutoHaraj.App.Pages;
using AutoHaraj.App.Services;

namespace AutoHaraj.App;

public partial class AppShell : Shell
{
    private readonly AuthState _auth;
    private readonly IApiClient _api;

    public AppShell()
    {
        InitializeComponent();

        // Servisleri DI'dan al
        var services = Application.Current!.Handler.MauiContext!.Services;
        _auth = services.GetRequiredService<AuthState>();
        _api = services.GetRequiredService<IApiClient>();

        // Flyout header'daki "Hoş geldin, X" yazısını güncelle
        if (_auth.CurrentUser is { } user)
            UserLabel.Text = $"Hoş geldin, {user.Username}";
    }

    // ============== Flyout footer'daki Çıkış Yap düğmesi ==============
    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        // Önce flyout'u kapat
        Shell.Current.FlyoutIsPresented = false;

        var confirm = await DisplayAlert(
            "Çıkış Yap",
            "Hesaptan çıkış yapmak istediğinden emin misin?",
            "Evet, Çıkış Yap",
            "Vazgeç");

        if (!confirm) return;

        try { await _api.PostAsync("/api/auth/logout", new { }); } catch { /* offline */ }

        _auth.Clear();

        // LoginPage'e dön
        var services = Application.Current!.Handler.MauiContext!.Services;
        var loginPage = services.GetRequiredService<LoginPage>();

        Application.Current!.MainPage = new NavigationPage(loginPage)
        {
            BarBackgroundColor = Color.FromArgb("#1E3A5F"),
            BarTextColor = Colors.White
        };
    }
}