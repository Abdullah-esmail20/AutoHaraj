// Endpoints — Kategori ve marka uçları (public — auth gerekmez)
using AutoHaraj.Api.Services;

namespace AutoHaraj.Api.Endpoints;

// Requirement #2: Minimal API
public static class LookupEndpoints
{
    // ============== Categories ==============
    public static void MapCategoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/categories").WithTags("Categories");

        // GET /api/categories — tüm kategoriler
        group.MapGet("/", async (ICategoryService svc) =>
            Results.Ok(await svc.GetAllAsync()));

        // GET /api/categories/{id} — tek kategori
        group.MapGet("/{id:int}", async (int id, ICategoryService svc) =>
            await svc.GetByIdAsync(id) is { } cat
                ? Results.Ok(cat)
                : Results.NotFound());
    }

    // ============== Brands ==============
    public static void MapBrandEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/brands").WithTags("Brands");

        // GET /api/brands — tüm markalar (?categoryId=1 ile filtrelenebilir)
        // Requirement #7: filtreleme
        group.MapGet("/", async (int? categoryId, IBrandService svc) =>
            Results.Ok(await svc.GetAllAsync(categoryId)));
    }
}