// Domain katmanı — Tüm entity'lerin türeyeceği temel sınıf
namespace AutoHaraj.Api.Domain;


public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? CreatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }


    public int? UpdatedByUserId { get; set; }
}