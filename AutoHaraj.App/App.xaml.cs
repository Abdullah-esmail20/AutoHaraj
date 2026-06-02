using System.Globalization;          // 🆕 أضف هذا
using AutoHaraj.App.Pages;
using AutoHaraj.App.Services;

namespace AutoHaraj.App;

public partial class App : Application
{
    public App(IServiceProvider services)
    {
        InitializeComponent();

        // 🆕 إجبار التطبيق بالكامل على استخدام الثقافة التركية
        // يمنع ظهور الأرقام والتواريخ بالعربية (٢٠٢٦) بدلاً من التركية (2026)
        var culture = new CultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;

        // 🔴 هذا السطر يجبر التطبيق بالكامل على الوضع الفاتح 
        // ليمنع الويندوز من إخفاء النصوص داخل القوائم المنسدلة
        Application.Current.UserAppTheme = AppTheme.Light;

        var auth = services.GetRequiredService<AuthState>();
        if (auth.IsLoggedIn)
        {
            MainPage = new AppShell();
        }
        else
        {
            var loginPage = services.GetRequiredService<LoginPage>();
            MainPage = new NavigationPage(loginPage)
            {
                BarBackgroundColor = Color.FromArgb("#1E3A5F"),
                BarTextColor = Colors.White
            };
        }
    }
}