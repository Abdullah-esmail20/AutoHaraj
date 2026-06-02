using AutoHaraj.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace AutoHaraj.Api.Data;


public class AppDbContext : DbContext
{
 
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    // Categories tablosu (Otomobil / Motosiklet / Bisiklet)
    public DbSet<Category> Categories => Set<Category>();

    // Brands tablosu (Toyota, Yamaha, ...)
    public DbSet<Brand> Brands => Set<Brand>();

    public DbSet<Listing> Listings => Set<Listing>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
       
        modelBuilder.Entity<Listing>()
            .Property(l => l.Price)
            .HasColumnType("decimal(18,2)");

        // Username ve Email benzersiz (unique) olmalı
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        
        modelBuilder.Entity<Listing>()
            .HasOne(l => l.Owner)
            .WithMany(u => u.Listings)
            .HasForeignKey(l => l.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Listing>()
            .HasOne(l => l.Category)
            .WithMany(c => c.Listings)
            .HasForeignKey(l => l.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Listing>()
            .HasOne(l => l.Brand)
            .WithMany(b => b.Listings)
            .HasForeignKey(l => l.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Brand>()
            .HasOne(b => b.Category)
            .WithMany(c => c.Brands)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        base.OnModelCreating(modelBuilder);
    }
}