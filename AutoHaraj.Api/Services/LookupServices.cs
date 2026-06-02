// Services — Kategori ve marka için basit lookup servisleri
using AutoHaraj.Api.Data;
using AutoHaraj.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace AutoHaraj.Api.Services;
// Requirement #20: Service Interface
public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
}

// Requirement #21: Service Class
public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context) => _context = context;

    // Tüm kategorileri alfabetik sırayla getir
    // Requirement #24: LINQ
    public Task<List<Category>> GetAllAsync() =>
        _context.Categories.OrderBy(c => c.Name).ToListAsync();

    // Tek kategori ID ile
    public Task<Category?> GetByIdAsync(int id) =>
        _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
}

// ============================================================
// BRAND
// ============================================================

public interface IBrandService
{
    // Kategoriye göre filtrelenebilir marka listesi
    Task<List<Brand>> GetAllAsync(int? categoryId);
}

public class BrandService : IBrandService
{
    private readonly AppDbContext _context;

    public BrandService(AppDbContext context) => _context = context;

    // Requirement #7 (filter) + #24 (LINQ)
    public Task<List<Brand>> GetAllAsync(int? categoryId)
    {
        var query = _context.Brands.AsQueryable();

        // Kategori belirtildiyse filtrele
        if (categoryId.HasValue)
            query = query.Where(b => b.CategoryId == categoryId.Value);

        return query.OrderBy(b => b.Name).ToListAsync();
    }
}