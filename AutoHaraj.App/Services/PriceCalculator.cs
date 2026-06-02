// Services — Fiyat ve vergi hesaplama servisi
// AutoHaraj projesi için fiyat ayrıştırma mantığı
namespace AutoHaraj.App.Services;

// Hesaplama sonucu modeli
public class PriceBreakdown
{
    public decimal EnteredPrice { get; set; }   // Kullanıcının girdiği fiyat (KDV dahil)
    public decimal NetPrice { get; set; }   // KDV hariç net fiyat
    public decimal Kdv { get; set; }   // KDV tutarı (%20)
    public decimal Otv { get; set; }   // ÖTV tutarı (sadece otomobil için %10)
    public decimal ListingFee { get; set; }   // Sabit ilan ücreti (250 TL)
    public decimal SellerReceives { get; set; }   // Satıcının eline geçen tutar
    public decimal BuyerPays { get; set; }   // Alıcının ödediği toplam tutar
    public string CategoryName { get; set; } = string.Empty;
}

public interface IPriceCalculator
{
    PriceBreakdown Calculate(decimal enteredPrice, string? categoryName);
}

public class PriceCalculator : IPriceCalculator
{
    // ===== Sabitler =====
    private const decimal KDV_RATE = 0.20m;   // %20 KDV
    private const decimal OTV_RATE = 0.10m;   // %10 ÖTV (sadece otomobil)
    private const decimal LISTING_FEE = 250m;    // Sabit ilan ücreti (TL)

    public PriceBreakdown Calculate(decimal enteredPrice, string? categoryName)
    {
        var result = new PriceBreakdown
        {
            EnteredPrice = enteredPrice,
            CategoryName = categoryName ?? string.Empty,
            ListingFee = LISTING_FEE
        };

        if (enteredPrice <= 0) return result;

        // ===== KDV hesaplama =====
        // Girilen fiyat KDV dahil olduğu için, net fiyatı bulup KDV'yi ayrıştır
        // Formül: Net = Toplam / (1 + KDV Oranı)
        result.NetPrice = Math.Round(enteredPrice / (1 + KDV_RATE), 2);
        result.Kdv = Math.Round(enteredPrice - result.NetPrice, 2);

        // ===== ÖTV hesaplama (sadece otomobil için) =====
        var isAutomobile = (categoryName ?? "").Contains("Otomobil", StringComparison.OrdinalIgnoreCase);
        if (isAutomobile)
        {
            // ÖTV, net fiyat üzerinden hesaplanır
            result.Otv = Math.Round(result.NetPrice * OTV_RATE, 2);
        }

        // ===== Satıcı eline geçen tutar =====
        // Girilen fiyattan ilan ücreti ve ÖTV düşülür
        result.SellerReceives = Math.Round(enteredPrice - result.ListingFee - result.Otv, 2);

        // ===== Alıcının toplam ödediği =====
        // Girilen fiyat + ilan ücreti (alıcı KDV dahil fiyat görür zaten)
        result.BuyerPays = Math.Round(enteredPrice + result.ListingFee, 2);

        return result;
    }
}