// Services — İlan iş mantığı (CRUD + filtering)
using AutoHaraj.Api.Data;
using AutoHaraj.Api.Domain;
using AutoHaraj.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AutoHaraj.Api.Services;

// Requirement #20: Service Interface
public interface IListingService
{
    // Requirement #7: Filtreleme ile listeleme
    Task<List<ListingDetailDto>> GetAllAsync(ListingFilterDto filter);

   
    Task<ListingDetailDto?> GetByIdAsync(int id);

    // Requirement #8: Yeni ilan ekleme
    Task<ListingDetailDto> CreateAsync(ListingCreateDto dto, int currentUserId);

    // Requirement #9: İlan güncelleme
    Task<bool> UpdateAsync(int id, ListingCreateDto dto, int currentUserId);

    // Requirement #10: İlan silme
    Task<bool> DeleteAsync(int id, int currentUserId, bool isAdmin);

    // İlanı satıldı olarak işaretle
    Task<bool> MarkAsSoldAsync(int id, int currentUserId);
}

// Requirement #21: Service Class
public class ListingService : IListingService
{
    private readonly AppDbContext _context;

    public ListingService(AppDbContext context) => _context = context;

    // ============== GET ALL (filtreli liste) ==============
    // Requirement #7: Listeleme + filtreleme
    // Requirement #24: LINQ aktif kullanımı
    public async Task<List<ListingDetailDto>> GetAllAsync(ListingFilterDto f)
    {
        // Sorguyu başlat (henüz çalıştırma — IQueryable)
        var query = _context.Listings
            .Include(l => l.Category)   // JOIN Categories
            .Include(l => l.Brand)      // JOIN Brands
            .Include(l => l.Owner)      // JOIN Users
            .AsQueryable();

        // Satılan ilanları gizle (varsayılan)
        if (!f.IncludeSold != true)
            query = query.Where(l => !l.IsSold);

        // Sadece belirli bir kullanıcının ilanları (ilanlarım için)
        if (f.OwnerUserId.HasValue)
            query = query.Where(l => l.OwnerUserId == f.OwnerUserId.Value);

        // Kategori filtresi
        if (f.CategoryId.HasValue)
            query = query.Where(l => l.CategoryId == f.CategoryId.Value);

        // Marka filtresi
        if (f.BrandId.HasValue)
            query = query.Where(l => l.BrandId == f.BrandId.Value);

        // Şehir filtresi
        if (!string.IsNullOrWhiteSpace(f.City))
            query = query.Where(l => l.City == f.City);

        // Anahtar kelime araması — başlık VEYA açıklamada
        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            var s = f.Search.Trim();
            query = query.Where(l => l.Title.Contains(s) || l.Description.Contains(s));
        }

        // Fiyat aralığı
        if (f.MinPrice.HasValue) query = query.Where(l => l.Price >= f.MinPrice.Value);
        if (f.MaxPrice.HasValue) query = query.Where(l => l.Price <= f.MaxPrice.Value);

        // Minimum üretim yılı
        if (f.MinYear.HasValue) query = query.Where(l => l.Year >= f.MinYear.Value);

        // Pazarlık edilebilenler
        if (f.NegotiableOnly == true)
            query = query.Where(l => l.IsNegotiable);

        // En yeni ilanlar üstte
        // Tek seferde SQL'e çevrilir ve çalıştırılır
        return await query
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => MapToDto(l))
            .ToListAsync();
    }

    // ============== GET BY ID ==============
    public async Task<ListingDetailDto?> GetByIdAsync(int id)
    {
        var listing = await _context.Listings
            .Include(l => l.Category)
            .Include(l => l.Brand)
            .Include(l => l.Owner)
            .FirstOrDefaultAsync(l => l.Id == id);

        return listing is null ? null : MapToDto(listing);
    }

    // ============== CREATE ==============
    // Requirement #8: Yeni ilan ekleme
    // Requirement #11: kim ne zaman ekledi
    public async Task<ListingDetailDto> CreateAsync(ListingCreateDto dto, int currentUserId)
    {
        var listing = new Listing
        {
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            Year = dto.Year,
            Mileage = dto.Mileage,
            FuelType = dto.FuelType,
            Transmission = dto.Transmission,
            Color = dto.Color,
            City = dto.City,
            ContactPhone = dto.ContactPhone,
            ImageUrl = dto.ImageUrl,
            IsNegotiable = dto.IsNegotiable,
            CategoryId = dto.CategoryId,
            BrandId = dto.BrandId,
            OwnerUserId = currentUserId,             // İlan sahibi
            CreatedByUserId = currentUserId,             // Audit (Requirement #11)
            CreatedAt = DateTime.UtcNow
        };

        _context.Listings.Add(listing);
        await _context.SaveChangesAsync();

        // Include'lı olarak yeniden çek (Category/Brand isimleri için)
        return (await GetByIdAsync(listing.Id))!;
    }

    // ============== UPDATE ==============
    // Requirement #9: Güncelleme
    // Requirement #11: kim ne zaman güncelledi
    public async Task<bool> UpdateAsync(int id, ListingCreateDto dto, int currentUserId)
    {
        var entity = await _context.Listings.FindAsync(id);
        if (entity is null) return false;

        // Yetki kontrolü — sadece kendi ilanını güncelleyebilir
        if (entity.OwnerUserId != currentUserId) return false;

        // Alanları güncelle
        entity.Title = dto.Title;
        entity.Description = dto.Description;
        entity.Price = dto.Price;
        entity.Year = dto.Year;
        entity.Mileage = dto.Mileage;
        entity.FuelType = dto.FuelType;
        entity.Transmission = dto.Transmission;
        entity.Color = dto.Color;
        entity.City = dto.City;
        entity.ContactPhone = dto.ContactPhone;
        entity.ImageUrl = dto.ImageUrl;
        entity.IsNegotiable = dto.IsNegotiable;
        entity.CategoryId = dto.CategoryId;
        entity.BrandId = dto.BrandId;
        entity.UpdatedByUserId = currentUserId;          // Audit
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    // ============== DELETE ==============
    // Requirement #10: Silme
    public async Task<bool> DeleteAsync(int id, int currentUserId, bool isAdmin)
    {
        var entity = await _context.Listings.FindAsync(id);
        if (entity is null) return false;

        // Yetki: sahibi veya admin silebilir
        if (entity.OwnerUserId != currentUserId && !isAdmin) return false;

        _context.Listings.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    // ============== MARK AS SOLD ==============
    // İlanı "satıldı" olarak işaretle (özel güncelleme)
    public async Task<bool> MarkAsSoldAsync(int id, int currentUserId)
    {
        var entity = await _context.Listings.FindAsync(id);
        if (entity is null) return false;
        if (entity.OwnerUserId != currentUserId) return false;

        entity.IsSold = true;
        entity.UpdatedByUserId = currentUserId;
        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    // ============== Yardımcı: Entity → DTO dönüşümü ==============
    private static ListingDetailDto MapToDto(Listing l) => new()
    {
        Id = l.Id,
        Title = l.Title,
        Description = l.Description,
        Price = l.Price,
        Year = l.Year,
        Mileage = l.Mileage,
        FuelType = l.FuelType,
        Transmission = l.Transmission,
        Color = l.Color,
        City = l.City,
        ContactPhone = l.ContactPhone,
        ImageUrl = l.ImageUrl,
        IsNegotiable = l.IsNegotiable,
        IsSold = l.IsSold,
        CategoryId = l.CategoryId,
        CategoryName = l.Category?.Name ?? string.Empty,
        CategoryIcon = l.Category?.Icon,
        BrandId = l.BrandId,
        BrandName = l.Brand?.Name ?? string.Empty,
        OwnerUserId = l.OwnerUserId,
        OwnerUsername = l.Owner?.Username ?? string.Empty,
        CreatedAt = l.CreatedAt,
        CreatedByUserId = l.CreatedByUserId,
        UpdatedAt = l.UpdatedAt,
        UpdatedByUserId = l.UpdatedByUserId
    };
}