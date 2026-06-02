// AutoHaraj MAUI — Uygulama başlangıç noktası
using AutoHaraj.App.Services;
using Microsoft.Extensions.Logging;

namespace AutoHaraj.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                // MAUI'nin varsayılan fontlarını kullan (OpenSans projeyle gelir)
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });


        // ============== HTTP Client + API Base URL ==============
        // ⚠️ DİKKAT: Backend'in çalıştığı port'u buraya yaz
        // AutoHaraj.Api → Properties → launchSettings.json → applicationUrl
        builder.Services.AddSingleton<HttpClient>(new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7182/")
        });

        // ============== Servis kayıtları (DI) ==============
        // Auth durumu — singleton (uygulama boyunca tek kopya)
        builder.Services.AddSingleton<AuthState>();

        // API client — singleton
        builder.Services.AddSingleton<IApiClient, ApiClient>();

        builder.Services.AddTransient<Pages.LoginPage>();
        builder.Services.AddSingleton<IPriceCalculator, PriceCalculator>();
        builder.Services.AddTransient<Pages.RegisterPage>();
        builder.Services.AddTransient<Pages.MyListingsPage>();
        builder.Services.AddTransient<Pages.ListingsPage>();
        builder.Services.AddTransient<Pages.AddEditListingPage>();
        builder.Services.AddTransient<Pages.ListingDetailPage>();
        builder.Services.AddTransient<Pages.ChangePasswordPage>();
#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Uygulamayı oluştur
        var app = builder.Build();

        // ============== Uygulama başlarken kayıtlı oturumu geri yükle ==============
        var authState = app.Services.GetRequiredService<AuthState>();
        authState.Clear();

        authState.TryRestore();
        return app;
    }
}