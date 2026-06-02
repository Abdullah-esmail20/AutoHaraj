// Pages — İlan ekleme/düzenleme sayfası
// Requirement #8: Insert
// Requirement #9: Update
// Requirement #16: Picker
// Requirement #17: DatePicker
// Requirement #18: CheckBox
// Requirement #23: Validation

using AutoHaraj.App.Models;
using AutoHaraj.App.Services;

namespace AutoHaraj.App.Pages;

public partial class AddEditListingPage : ContentPage
{
    private readonly IApiClient _api;
    private readonly IPriceCalculator _priceCalculator;
    // Düzenleme modu için
    private int? _editingId;

    // Picker verileri
    private List<Category> _categories = new();
    private List<Brand> _allBrands = new();

    public AddEditListingPage(IApiClient api, IPriceCalculator priceCalculator)
    {
        InitializeComponent();
        _api = api;
        _priceCalculator = priceCalculator;
        YearPicker.Date = new DateTime(DateTime.UtcNow.Year, 1, 1);
    }
    // ============== Düzenleme modu ==============
    public void SetEditingId(int listingId)
    {
        _editingId = listingId;

        HeaderIcon.Text = "✏️";
        HeaderTitle.Text = "İlanı Düzenle";
        SaveButton.Text = "Değişiklikleri Kaydet";
    }

    // ============== Sayfa açılınca ==============
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_categories.Count == 0)
        {
            await LoadPickerDataAsync();
        }

        if (_editingId.HasValue)
        {
            await LoadExistingListingAsync(_editingId.Value);
        }
    }

    // ============== Picker verileri ==============
    private async Task LoadPickerDataAsync()
    {
        // Kategoriler
        var cats = await _api.GetAsync<List<Category>>("/api/categories");

        if (cats is not null)
        {
            _categories = cats;
            CategoryPicker.ItemsSource = _categories;
        }

        // Markalar
        var brands = await _api.GetAsync<List<Brand>>("/api/brands");

        if (brands is not null)
        {
            _allBrands = brands;
        }
    }

    // ============== Kategori değişince marka filtrele ==============
    private void OnCategoryChanged(object? sender, EventArgs e)
    {
        if (CategoryPicker.SelectedItem is not Category cat)
            return;

        var filtered = _allBrands
            .Where(b => b.CategoryId == cat.Id)
            .ToList();

        BrandPicker.ItemsSource = filtered;
        BrandPicker.SelectedIndex = -1;

        BrandPicker.Title =
            filtered.Count > 0
            ? "Marka seçin"
            : "Bu kategori için marka yok";
        // Kategori değişince ÖTV hesabını güncelle
        UpdatePriceBreakdown();
    }

    // ============== Mevcut ilanı yükle ==============
    private async Task LoadExistingListingAsync(int id)
    {
        SetLoading(true);

        var listing = await _api.GetAsync<Listing>($"/api/listings/{id}");

        if (listing is null)
        {
            await DisplayAlert("Hata", "İlan bulunamadı.", "Tamam");
            await Navigation.PopAsync();
            return;
        }

        // Alanları doldur
        TitleEntry.Text = listing.Title;
        DescriptionEditor.Text = listing.Description;
        PriceEntry.Text = listing.Price.ToString("0");

        YearPicker.Date = new DateTime(listing.Year, 1, 1);

        MileageEntry.Text = listing.Mileage?.ToString();
        ColorEntry.Text = listing.Color;
        CityEntry.Text = listing.City;
        ContactPhoneEntry.Text = listing.ContactPhone;

        ImageUrlEntry.Text = listing.ImageUrl;

        NegotiableCheckBox.IsChecked = listing.IsNegotiable;

        // Görsel varsa önizleme göster
        if (!string.IsNullOrWhiteSpace(listing.ImageUrl))
        {
            ImagePreview.Source = listing.ImageUrl;
            ImagePreview.IsVisible = true;

            NoImageHint.IsVisible = false;
            RemoveImageButton.IsVisible = true;
        }

        // Kategori seç
        var cat = _categories.FirstOrDefault(c => c.Id == listing.CategoryId);

        if (cat is not null)
        {
            CategoryPicker.SelectedItem = cat;
        }

        // Marka seç
        if (BrandPicker.ItemsSource is List<Brand> brands)
        {
            var brand = brands.FirstOrDefault(b => b.Id == listing.BrandId);

            if (brand is not null)
            {
                BrandPicker.SelectedItem = brand;
            }
        }

        // Yakıt
        if (!string.IsNullOrWhiteSpace(listing.FuelType))
        {
            FuelTypePicker.SelectedItem = listing.FuelType;
        }

        // Vites
        if (!string.IsNullOrWhiteSpace(listing.Transmission))
        {
            TransmissionPicker.SelectedItem = listing.Transmission;
        }

        SetLoading(false);
    }

    // ============== Kaydet ==============
    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        // ===== Validation =====

        if (CategoryPicker.SelectedItem is not Category cat)
        {
            ShowError("Lütfen kategori seçin.");
            return;
        }

        if (BrandPicker.SelectedItem is not Brand brand)
        {
            ShowError("Lütfen marka seçin.");
            return;
        }

        var title = TitleEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title) || title.Length < 5)
        {
            ShowError("Başlık en az 5 karakter olmalıdır.");
            return;
        }

        var description = DescriptionEditor.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(description) || description.Length < 10)
        {
            ShowError("Açıklama en az 10 karakter olmalıdır.");
            return;
        }

        if (!decimal.TryParse(PriceEntry.Text, out var price) || price <= 0)
        {
            ShowError("Geçerli bir fiyat girin.");
            return;
        }

        var city = CityEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(city))
        {
            ShowError("Şehir zorunludur.");
            return;
        }

        var phone = ContactPhoneEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(phone) || phone.Length < 7)
        {
            ShowError("Geçerli bir telefon numarası girin.");
            return;
        }

        // Kilometre
        int? mileage = null;

        if (!string.IsNullOrWhiteSpace(MileageEntry.Text))
        {
            if (!int.TryParse(MileageEntry.Text, out var km) || km < 0)
            {
                ShowError("Kilometre geçerli bir sayı olmalıdır.");
                return;
            }

            mileage = km;
        }

        // ===== DTO =====

        var dto = new
        {
            title,
            description,
            price,
            year = YearPicker.Date.Year,
            mileage,

            fuelType = FuelTypePicker.SelectedItem as string,
            transmission = TransmissionPicker.SelectedItem as string,

            color =
                string.IsNullOrWhiteSpace(ColorEntry.Text)
                ? null
                : ColorEntry.Text.Trim(),

            city,

            contactPhone = phone,

            imageUrl =
                string.IsNullOrWhiteSpace(ImageUrlEntry.Text)
                ? null
                : ImageUrlEntry.Text.Trim(),

            isNegotiable = NegotiableCheckBox.IsChecked,

            categoryId = cat.Id,
            brandId = brand.Id
        };

        SetLoading(true);

        try
        {
            var jsonForDebug =
                System.Text.Json.JsonSerializer.Serialize(dto);

            System.Diagnostics.Debug.WriteLine(
                $"[SAVE] JSON: {jsonForDebug}");

            bool success;

            if (_editingId.HasValue)
            {
                success = await _api.PutAsync(
                    $"/api/listings/{_editingId.Value}",
                    dto);
            }
            else
            {
                var created = await _api.PostAsync<Listing>(
                    "/api/listings",
                    dto);

                success = created is not null;

                System.Diagnostics.Debug.WriteLine(
                    $"[SAVE] Success={success}, Id={created?.Id}");
            }

            if (success)
            {
                await DisplayAlert(
                    "Başarılı 🎉",
                    _editingId.HasValue
                        ? "İlan güncellendi."
                        : "İlan yayımlandı.",
                    "Tamam");

                await Shell.Current.GoToAsync("//listings");
            }
            else
            {
                ShowError("İşlem başarısız.");
            }
        }
        catch (Exception ex)
        {
            ShowError($"Bağlantı hatası: {ex.Message}");
        }
        finally
        {
            SetLoading(false);
        }
    }

    // ============== İptal ==============
    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//listings");
    }

    // ============== Hamburger ==============
    private void OnHamburgerClicked(object? sender, EventArgs e)
    {
        if (Shell.Current is not null)
        {
            Shell.Current.FlyoutIsPresented = true;
        }
    }

    // ============== Yardımcılar ==============
    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }

    private void SetLoading(bool isLoading)
    {
        LoadingIndicator.IsRunning = isLoading;
        LoadingIndicator.IsVisible = isLoading;

        SaveButton.IsEnabled = !isLoading;
    }

    // ============== 📷 Cihazdan görsel seç ==============
    private async void OnPickImageClicked(object? sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(
                new PickOptions
                {
                    PickerTitle = "Görsel seçin",
                    FileTypes = FilePickerFileType.Images
                });

            if (result is null)
                return;

            // Dosya oku
            using var stream = await result.OpenReadAsync();

            using var ms = new MemoryStream();

            await stream.CopyToAsync(ms);

            var bytes = ms.ToArray();

            var base64 = Convert.ToBase64String(bytes);

            // MIME
            var ext = Path
                .GetExtension(result.FileName)
                .ToLowerInvariant();

            var mime = ext switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                _ => "image/jpeg"
            };

            // Data URL
            var dataUrl =
                $"data:{mime};base64,{base64}";

            // Boyut kontrolü
            if (bytes.Length > 500_000)
            {
                var continueAnyway =
                    await DisplayAlert(
                        "Büyük Görsel",
                        $"Görsel boyutu {bytes.Length / 1024} KB. Devam etmek istiyor musun?",
                        "Evet",
                        "İptal");

                if (!continueAnyway)
                    return;
            }

            // Kaydet
            ImageUrlEntry.Text = dataUrl;

            // Önizleme
            ImagePreview.Source =
                ImageSource.FromStream(() =>
                    new MemoryStream(bytes));

            ImagePreview.IsVisible = true;

            NoImageHint.IsVisible = false;

            RemoveImageButton.IsVisible = true;
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Hata",
                $"Görsel seçilemedi: {ex.Message}",
                "Tamam");
        }
    }

    // ============== 🔗 URL yapıştır ==============
    private async void OnPasteUrlClicked(object? sender, EventArgs e)
    {
        var url = await DisplayPromptAsync(
            "Görsel URL",
            "Görselin tam URL'sini yapıştırın:",
            accept: "Tamam",
            cancel: "İptal",
            placeholder: "https://...",
            keyboard: Keyboard.Url);

        if (string.IsNullOrWhiteSpace(url))
            return;

        if (!url.StartsWith("http://")
            && !url.StartsWith("https://"))
        {
            await DisplayAlert(
                "Geçersiz URL",
                "URL http:// veya https:// ile başlamalı.",
                "Tamam");

            return;
        }

        ImageUrlEntry.Text = url;

        ImagePreview.Source = url;

        ImagePreview.IsVisible = true;

        NoImageHint.IsVisible = false;

        RemoveImageButton.IsVisible = true;
    }

    // ============== 🗑 Görsel kaldır ==============
    private void OnRemoveImageClicked(object? sender, EventArgs e)
    {
        ImageUrlEntry.Text = string.Empty;

        ImagePreview.Source = null;

        ImagePreview.IsVisible = false;

        NoImageHint.IsVisible = true;

        RemoveImageButton.IsVisible = false;
    }


    // ============== 💰 Fiyat değiştiğinde otomatik hesaplama ==============
    private void OnPriceChanged(object? sender, TextChangedEventArgs e)
    {
        UpdatePriceBreakdown();
    }

    // Kategori de değişince hesaplamayı güncelle (ÖTV için)
    private void UpdatePriceBreakdown()
    {
        // Fiyat geçerli sayı değilse kartı gizle
        if (!decimal.TryParse(PriceEntry.Text, out var price) || price <= 0)
        {
            PriceBreakdownCard.IsVisible = false;
            return;
        }

        // Kategoriyi al (ÖTV hesabı için)
        var categoryName = (CategoryPicker.SelectedItem as Models.Category)?.Name;

        // Hesaplama yap
        var breakdown = _priceCalculator.Calculate(price, categoryName);

        // UI'a yansıt
        NetPriceLabel.Text = $"{breakdown.NetPrice:N0} ₺";
        KdvLabel.Text = $"{breakdown.Kdv:N0} ₺";
        ListingFeeLabel.Text = $"{breakdown.ListingFee:N0} ₺";
        SellerReceivesLabel.Text = $"{breakdown.SellerReceives:N0} ₺";
        BuyerPaysLabel.Text = $"{breakdown.BuyerPays:N0} ₺";

        // ÖTV satırı sadece otomobil için göster
        if (breakdown.Otv > 0)
        {
            OtvLabel.Text = $"{breakdown.Otv:N0} ₺";
            OtvRow.IsVisible = true;
        }
        else
        {
            OtvRow.IsVisible = false;
        }

        // Kartı göster
        PriceBreakdownCard.IsVisible = true;
    }
}