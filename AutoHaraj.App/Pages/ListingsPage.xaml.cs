// Pages — Ana ilanlar sayfası
// Requirement #15: CollectionView
// Requirement #16: Picker (Category + Brand)
// Requirement #17: DatePicker (Min year)
// Requirement #18: CheckBox (Negotiable)
// Requirement #19: SearchBar (ders dışı kontrol)
// Requirement #7: Filtreli listeleme
// Pages — Ana ilanlar sayfası (List ve Grid görünümleri)
using System.Collections.ObjectModel;
using AutoHaraj.App.Models;
using AutoHaraj.App.Services;

namespace AutoHaraj.App.Pages;

public partial class ListingsPage : ContentPage
{
    private readonly IApiClient _api;
    private readonly AuthState _auth;

    private readonly ObservableCollection<Listing> _listings = new();

    private List<Category> _categories = new();
    private List<Brand> _allBrands = new();

    // Filtre parametreleri
    private int? _selectedCategoryId;
    private int? _selectedBrandId;
    private int? _minYear;
    private bool? _negotiableOnly;
    private string? _searchText;

    // Görünüm modu
    private bool _isGridView = false;

    public ListingsPage(IApiClient api, AuthState auth)
    {
        InitializeComponent();
        _api = api;
        _auth = auth;
        ListingsView.ItemsSource = _listings;
    }

    // ============== Sayfa açıldığında ==============
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_categories.Count == 0)
            await LoadCategoriesAndBrandsAsync();

        await LoadListingsAsync();
    }

    // ============== Kategori + Marka verilerini yükle ==============
    private async Task LoadCategoriesAndBrandsAsync()
    {
        var cats = await _api.GetAsync<List<Category>>("/api/categories");
        if (cats is not null)
        {
            _categories = cats;

            var withAll = new List<Category>
            {
                new() { Id = 0, Name = "Tüm Kategoriler", Icon = "🌐" }
            };
            withAll.AddRange(_categories);

            CategoryPicker.ItemsSource = withAll;
            CategoryPicker.SelectedIndex = 0;
        }

        var brands = await _api.GetAsync<List<Brand>>("/api/brands");
        if (brands is not null)
        {
            _allBrands = brands;
            UpdateBrandPicker();
        }

        MinYearPicker.Date = new DateTime(DateTime.UtcNow.Year - 10, 1, 1);
    }

    // ============== Marka Picker'ını güncelle ==============
    private void UpdateBrandPicker()
    {
        var brands = _selectedCategoryId.HasValue
            ? _allBrands.Where(b => b.CategoryId == _selectedCategoryId.Value).ToList()
            : _allBrands;

        var withAll = new List<Brand>
        {
            new() { Id = 0, Name = "Tüm Markalar" }
        };
        withAll.AddRange(brands);

        BrandPicker.ItemsSource = withAll;
        BrandPicker.SelectedIndex = 0;
        _selectedBrandId = null;
    }

    // ============== İlanları API'den çek ==============
    private async Task LoadListingsAsync()
    {
        SetLoading(true);

        var query = new List<string>();
        if (_selectedCategoryId.HasValue) query.Add($"categoryId={_selectedCategoryId.Value}");
        if (_selectedBrandId.HasValue) query.Add($"brandId={_selectedBrandId.Value}");
        if (_minYear.HasValue) query.Add($"minYear={_minYear.Value}");
        if (_negotiableOnly == true) query.Add("negotiableOnly=true");
        if (!string.IsNullOrWhiteSpace(_searchText))
            query.Add($"search={Uri.EscapeDataString(_searchText)}");

        var url = "/api/listings" + (query.Count > 0 ? "?" + string.Join("&", query) : "");

        var result = await _api.GetAsync<List<Listing>>(url);

        _listings.Clear();
        if (result is not null)
        {
            foreach (var l in result) _listings.Add(l);
        }

        EmptyView.IsVisible = _listings.Count == 0;
        SetLoading(false);
    }

    // ============== Filtre olayları ==============

    private async void OnSearchChanged(object? sender, TextChangedEventArgs e)
    {
        _searchText = e.NewTextValue;
        await LoadListingsAsync();
    }

    private async void OnCategoryChanged(object? sender, EventArgs e)
    {
        if (CategoryPicker.SelectedItem is Category c)
        {
            _selectedCategoryId = c.Id == 0 ? null : c.Id;
            UpdateBrandPicker();
            await LoadListingsAsync();
        }
    }

    private async void OnBrandChanged(object? sender, EventArgs e)
    {
        if (BrandPicker.SelectedItem is Brand b)
        {
            _selectedBrandId = b.Id == 0 ? null : b.Id;
            await LoadListingsAsync();
        }
    }

    private async void OnMinYearChanged(object? sender, DateChangedEventArgs e)
    {
        _minYear = e.NewDate.Year;
        await LoadListingsAsync();
    }

    private async void OnNegotiableChanged(object? sender, CheckedChangedEventArgs e)
    {
        _negotiableOnly = e.Value ? true : null;
        await LoadListingsAsync();
    }

    private async void OnClearFiltersClicked(object? sender, EventArgs e)
    {
        SearchInput.Text = string.Empty;
        CategoryPicker.SelectedIndex = 0;
        BrandPicker.SelectedIndex = 0;
        MinYearPicker.Date = new DateTime(DateTime.UtcNow.Year - 10, 1, 1);
        NegotiableCheckBox.IsChecked = false;

        _selectedCategoryId = null;
        _selectedBrandId = null;
        _minYear = null;
        _negotiableOnly = null;
        _searchText = null;

        await LoadListingsAsync();
    }

    // ============== Pull-to-refresh ==============
    private async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadListingsAsync();
        RefreshView.IsRefreshing = false;
    }

    // ============== İlana tıklayınca (kart geneli VEYA İncele) ==============
    private async void OnListingTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not int id) return;
        await OpenDetailAsync(id);
    }

    private async void OnInceleClicked(object? sender, EventArgs e)
    {
        if (sender is Button b && b.CommandParameter is int id)
            await OpenDetailAsync(id);
    }

    private async Task OpenDetailAsync(int id)
    {
        var services = Application.Current!.Handler.MauiContext!.Services;
        var detailPage = services.GetRequiredService<ListingDetailPage>();
        detailPage.SetListingId(id);
        await Navigation.PushAsync(detailPage);
    }

    // ============== Görünüm değiştirici (List / Grid) ==============

    private void OnListViewClicked(object? sender, EventArgs e)
    {
        if (!_isGridView) return;
        _isGridView = false;
        ApplyViewMode();
    }

    private void OnGridViewClicked(object? sender, EventArgs e)
    {
        if (_isGridView) return;
        _isGridView = true;
        ApplyViewMode();
    }

    private void ApplyViewMode()
    {
        if (_isGridView)
        {
            // Izgara: 2 sütun (mobil) veya 3 sütun (tablet/desktop)
            ListingsView.ItemsLayout = new GridItemsLayout(3, ItemsLayoutOrientation.Vertical)
            {
                HorizontalItemSpacing = 12,
                VerticalItemSpacing = 12
            };

            // Görsel feedback
            ListViewButton.BackgroundColor = Colors.Transparent;
            ListViewButton.TextColor = Colors.White;
            GridViewButton.BackgroundColor = Colors.White;
            GridViewButton.TextColor = Color.FromArgb("#1E3A5F");
        }
        else
        {
            // Liste: tek sütun
            ListingsView.ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical)
            {
                ItemSpacing = 0
            };

            ListViewButton.BackgroundColor = Colors.White;
            ListViewButton.TextColor = Color.FromArgb("#1E3A5F");
            GridViewButton.BackgroundColor = Colors.Transparent;
            GridViewButton.TextColor = Colors.White;
        }
    }

    // ============== Logout düğmesi ==============
    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        var confirm = await DisplayAlert(
            "Çıkış Yap",
            "Hesaptan çıkış yapmak istediğinden emin misin?",
            "Evet",
            "Vazgeç");

        if (!confirm) return;

        try { await _api.PostAsync("/api/auth/logout", new { }); } catch { }

        _auth.Clear();

        var services = Application.Current!.Handler.MauiContext!.Services;
        var loginPage = services.GetRequiredService<LoginPage>();

        Application.Current!.MainPage = new NavigationPage(loginPage)
        {
            BarBackgroundColor = Color.FromArgb("#1E3A5F"),
            BarTextColor = Colors.White
        };
    }

    // ============== Hamburger ==============
    private void OnHamburgerClicked(object? sender, EventArgs e)
    {
        if (Shell.Current is not null)
            Shell.Current.FlyoutIsPresented = true;
    }

    // ============== Loading ==============
    private void SetLoading(bool isLoading)
    {
        LoadingIndicator.IsRunning = isLoading;
        LoadingIndicator.IsVisible = isLoading;
        if (isLoading) EmptyView.IsVisible = false;
    }
}