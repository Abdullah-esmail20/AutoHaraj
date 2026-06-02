// Endpoints — İlan (Listing) HTTP uçları
using System.Security.Claims;
using AutoHaraj.Api.DTOs;
using AutoHaraj.Api.Services;

namespace AutoHaraj.Api.Endpoints;

// Requirement #2: Minimal API
// Requirement #7,8,9,10: CRUD + filtreleme
public static class ListingEndpoints
{
    public static void MapListingEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/listings").WithTags("Listings");

        // ============== GET /api/listings ==============
        // Requirement #7: Filtreli listeleme (herkes erişebilir, auth gerekmez)
        // Örnek: /api/listings?categoryId=1&city=Isparta&minPrice=100000
        group.MapGet("/", async ([AsParameters] ListingFilterDto filter, IListingService svc) =>
            Results.Ok(await svc.GetAllAsync(filter)));

        // ============== GET /api/listings/{id} ==============
        // Tek ilan detayı (herkes erişebilir)
        group.MapGet("/{id:int}", async (int id, IListingService svc) =>
            await svc.GetByIdAsync(id) is { } dto
                ? Results.Ok(dto)
                : Results.NotFound());

        // ============== POST /api/listings ==============
        // Requirement #8: Yeni ilan oluştur (giriş gerekli)
        group.MapPost("/", async (
            ListingCreateDto dto,
            HttpContext ctx,
            IListingService svc) =>
        {
            // Giriş yapmış kullanıcının ID'sini al
            var userId = GetCurrentUserId(ctx);
            if (userId is null) return Results.Unauthorized();

            // Requirement #23: Sunucu tarafı validation
            var error = ValidateListing(dto);
            if (error is not null) return Results.BadRequest(new { message = error });

            var created = await svc.CreateAsync(dto, userId.Value);
            return Results.Created($"/api/listings/{created.Id}", created);

        }).RequireAuthorization();

        // ============== PUT /api/listings/{id} ==============
        // Requirement #9: Güncelle (giriş gerekli, sadece sahibi)
        group.MapPut("/{id:int}", async (
            int id,
            ListingCreateDto dto,
            HttpContext ctx,
            IListingService svc) =>
        {
            var userId = GetCurrentUserId(ctx);
            if (userId is null) return Results.Unauthorized();

            var error = ValidateListing(dto);
            if (error is not null) return Results.BadRequest(new { message = error });

            return await svc.UpdateAsync(id, dto, userId.Value)
                ? Results.NoContent()         // 204 — başarılı, içerik yok
                : Results.NotFound();

        }).RequireAuthorization();

        // ============== PATCH /api/listings/{id}/sold ==============
        // Satıldı olarak işaretle (sadece sahibi)
        group.MapPatch("/{id:int}/sold", async (
            int id,
            HttpContext ctx,
            IListingService svc) =>
        {
            var userId = GetCurrentUserId(ctx);
            if (userId is null) return Results.Unauthorized();

            return await svc.MarkAsSoldAsync(id, userId.Value)
                ? Results.NoContent()
                : Results.NotFound();

        }).RequireAuthorization();

        // ============== DELETE /api/listings/{id} ==============
        // Requirement #10: Sil (sahibi veya admin)
        group.MapDelete("/{id:int}", async (
            int id,
            HttpContext ctx,
            IListingService svc) =>
        {
            var userId = GetCurrentUserId(ctx);
            if (userId is null) return Results.Unauthorized();

            // Token'dan admin rolünü kontrol et
            var isAdmin = ctx.User.IsInRole("Admin");

            return await svc.DeleteAsync(id, userId.Value, isAdmin)
                ? Results.NoContent()
                : Results.NotFound();

        }).RequireAuthorization();
    }

    // ============== Yardımcı: Validation ==============
    // Requirement #23: Form validation (sunucu tarafı)
    private static string? ValidateListing(ListingCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Title.Length > 100)
            return "Başlık zorunludur (en fazla 100 karakter).";

        if (string.IsNullOrWhiteSpace(dto.Description) || dto.Description.Length > 1500)
            return "Açıklama zorunludur (en fazla 1500 karakter).";

        if (dto.Price <= 0)
            return "Fiyat sıfırdan büyük olmalıdır.";

        if (dto.Year < 1900 || dto.Year > DateTime.UtcNow.Year + 1)
            return "Geçersiz üretim yılı.";

        if (string.IsNullOrWhiteSpace(dto.City))
            return "Şehir zorunludur.";

        if (string.IsNullOrWhiteSpace(dto.ContactPhone))
            return "İletişim telefonu zorunludur.";

        if (dto.CategoryId <= 0 || dto.BrandId <= 0)
            return "Kategori ve marka seçilmelidir.";

        return null;   // her şey OK
    }

    // Yardımcı: token'dan kullanıcı ID'sini al
    private static int? GetCurrentUserId(HttpContext ctx)
    {
        var sub = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? ctx.User.FindFirstValue("sub");
        return int.TryParse(sub, out var id) ? id : null;
    }
}