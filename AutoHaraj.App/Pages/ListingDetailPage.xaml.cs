// Pages — İlan detay sayfası
// Requirement #11: Audit bilgilerini gösterir (kim/ne zaman)
// Requirement #10: Sil
using AutoHaraj.App.Models;
using AutoHaraj.App.Services;

namespace AutoHaraj.App.Pages;

public partial class ListingDetailPage : ContentPage
{
    private readonly IApiClient _api;
    private readonly AuthState _auth;
    private readonly IPriceCalculator _priceCalculator;

    private int _listingId;
    private Listing? _currentListing;

    public ListingDetailPage(IApiClient api, AuthState auth, IPriceCalculator priceCalculator)
    {
        InitializeComponent();
        _api = api;
        _auth = auth;
        _priceCalculator = priceCalculator;
    }

    // ============== İlan ID'sini ayarla ==============
    // ListingsPage'den çağrılır
    public void SetListingId(int id)
    {
        _listingId = id;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadListingAsync();
    }

    // ============== İlan detayını yükle ==============
    private async Task LoadListingAsync()
    {
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;
        ContentLayout.IsVisible = false;

        var listing = await _api.GetAsync<Listing>($"/api/listings/{_listingId}");

        LoadingIndicator.IsVisible = false;
        LoadingIndicator.IsRunning = false;

        if (listing is null)
        {
            await DisplayAlert("Hata", "İlan bulunamadı.", "Tamam");
            await Navigation.PopAsync();
            return;
        }

        _currentListing = listing;
        FillUI(listing);
        ContentLayout.IsVisible = true;
    }

    // ============== Form alanlarını doldur ==============
    private void FillUI(Listing l)
    {
        // Görsel/emoji
        CategoryIconLabel.Text = l.CategoryIcon ?? "🚗";

        // Eğer görsel URL varsa, onu göster
        if (!string.IsNullOrWhiteSpace(l.ImageUrl))
        {
            MainImage.Source = l.ImageUrl;
            MainImage.IsVisible = true;
        }

        // Temel bilgiler
        TitleLabel.Text = l.Title;
        PriceLabel.Text = l.PriceDisplay;
        DescriptionLabel.Text = l.Description;

        // Rozetler
        CategoryBadgeLabel.Text = l.CategoryBadge;
        BrandBadgeLabel.Text = $"🏭 {l.BrandName}";

        NegotiablePill.IsVisible = l.IsNegotiable;
        SoldPill.IsVisible = l.IsSold;

        // Teknik bilgiler
        YearLabel.Text = l.Year.ToString();
        MileageLabel.Text = l.MileageDisplay;
        FuelTypeLabel.Text = l.FuelType ?? "—";
        TransmissionLabel.Text = l.Transmission ?? "—";
        ColorLabel.Text = l.Color ?? "—";
        CityLabel.Text = l.City;

        // İletişim
        OwnerLabel.Text = l.OwnerUsername;

        // Requirement #11: Audit bilgileri
        CreatedInfoLabel.Text =
            $"📅 Eklendi: {l.CreatedAt.ToLocalTime():dd MMM yyyy HH:mm} (Kullanıcı #{l.CreatedByUserId})";

        if (l.UpdatedAt.HasValue)
        {
            UpdatedInfoLabel.Text =
                $"🔄 Güncellendi: {l.UpdatedAt.Value.ToLocalTime():dd MMM yyyy HH:mm} (Kullanıcı #{l.UpdatedByUserId})";
            UpdatedInfoLabel.IsVisible = true;
        }

        // Sahip ise — düzenleme düğmelerini göster
        var isOwner = _auth.CurrentUserId == l.OwnerUserId;
        OwnerActions.IsVisible = isOwner;

        // Zaten satılmış ise "Satıldı" düğmesini gizle
        MarkSoldButton.IsVisible = isOwner && !l.IsSold;

        // ===== 💰 Fiyat Detayları (KDV, ÖTV, vb.) =====
        var breakdown = _priceCalculator.Calculate(l.Price, l.CategoryName);

        DetailNetPriceLabel.Text = $"{breakdown.NetPrice:N0} ₺";
        DetailKdvLabel.Text = $"{breakdown.Kdv:N0} ₺";
        DetailListingFeeLabel.Text = $"{breakdown.ListingFee:N0} ₺";
        DetailBuyerPaysLabel.Text = $"{breakdown.BuyerPays:N0} ₺";

        // ÖTV sadece otomobil için göster
        if (breakdown.Otv > 0)
        {
            DetailOtvLabel.Text = $"{breakdown.Otv:N0} ₺";
            DetailOtvRow.IsVisible = true;
        }
        else
        {
            DetailOtvRow.IsVisible = false;
        }




    }

    // ============== Geri düğmesi ==============
    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    // ============== Ara düğmesi ==============
    private async void OnCallClicked(object? sender, EventArgs e)
    {
        if (_currentListing is null) return;

        try
        {
            PhoneDialer.Default.Open(_currentListing.ContactPhone);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Bilgi",
                $"Telefon: {_currentListing.ContactPhone}\n\n({ex.Message})",
                "Tamam");
        }
    }

    // ============== Düzenle düğmesi ==============
    // Requirement #9: Update
    private async void OnEditClicked(object? sender, EventArgs e)
    {
        if (_currentListing is null) return;

        // AddEditListingPage'i DI'dan al ve düzenleme modunda aç
        var services = Application.Current!.Handler.MauiContext!.Services;
        var editPage = services.GetRequiredService<AddEditListingPage>();
        editPage.SetEditingId(_currentListing.Id);

        await Navigation.PushAsync(editPage);
    }

    // ============== Satıldı olarak işaretle ==============
    private async void OnMarkSoldClicked(object? sender, EventArgs e)
    {
        if (_currentListing is null) return;

        var confirm = await DisplayAlert(
            "Satıldı Olarak İşaretle",
            "Bu ilanı satıldı olarak işaretlemek istediğinizden emin misiniz?",
            "Evet",
            "Vazgeç");

        if (!confirm) return;

        var success = await _api.PatchAsync($"/api/listings/{_currentListing.Id}/sold");

        if (success)
        {
            await DisplayAlert("Başarılı", "İlan satıldı olarak işaretlendi.", "Tamam");
            await LoadListingAsync();
        }
        else
        {
            await DisplayAlert("Hata", "İşlem başarısız.", "Tamam");
        }
    }

    // ============== Görsel kutusunun boyutu değiştiğinde Clip'i güncelle ==============
    private void OnImageContainerSizeChanged(object? sender, EventArgs e)
    {
        if (sender is Grid g && ImageClip is not null)
        {
            ImageClip.Rect = new Rect(0, 0, g.Width, g.Height);
        }
    }



    // ============== Sil düğmesi ==============
    // Requirement #10: Delete
    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (_currentListing is null) return;

        var confirm = await DisplayAlert(
            "İlanı Sil",
            "Bu ilanı silmek istediğinden emin misin? Bu işlem geri alınamaz.",
            "Evet, Sil",
            "Vazgeç");

        if (!confirm) return;

        var success = await _api.DeleteAsync($"/api/listings/{_currentListing.Id}");

        if (success)
        {
            await DisplayAlert("Başarılı", "İlan silindi.", "Tamam");
            await Shell.Current.GoToAsync("//listings");
        }
        else
        {
            await DisplayAlert("Hata", "Silme işlemi başarısız.", "Tamam");
        }
    }
}