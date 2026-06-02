// Pages — Kullanıcının kendi ilanlarını yönettiği sayfa
using System.Collections.ObjectModel;
using AutoHaraj.App.Models;
using AutoHaraj.App.Services;

namespace AutoHaraj.App.Pages;

public partial class MyListingsPage : ContentPage
{
    private readonly IApiClient _api;
    private readonly AuthState _auth;

    private readonly ObservableCollection<Listing> _listings = new();

    public MyListingsPage(IApiClient api, AuthState auth)
    {
        InitializeComponent();
        _api = api;
        _auth = auth;
        ListingsView.ItemsSource = _listings;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadMyListingsAsync();
    }

    // ============== Sadece kullanıcının ilanlarını çek ==============
    private async Task LoadMyListingsAsync()
    {
        SetLoading(true);

        var userId = _auth.CurrentUserId;
        if (userId is null)
        {
            await DisplayAlert("Hata", "Kullanıcı girişi yapılmamış.", "Tamam");
            return;
        }

        // includeSold=true → satılanlar da görünsün (kendi ilanlarımız)
        var url = $"/api/listings?ownerUserId={userId}&includeSold=true";
        var result = await _api.GetAsync<List<Listing>>(url);

        _listings.Clear();
        if (result is not null)
        {
            foreach (var l in result) _listings.Add(l);
        }

        UpdateStatistics();

        EmptyView.IsVisible = _listings.Count == 0;
        SetLoading(false);
    }

    // ============== İstatistik kartlarını güncelle ==============
    private void UpdateStatistics()
    {
        // LINQ kullanımı — Requirement #24
        var total = _listings.Count;
        var sold = _listings.Count(l => l.IsSold);
        var active = total - sold;

        TotalCountLabel.Text = total.ToString();
        ActiveCountLabel.Text = active.ToString();
        SoldCountLabel.Text = sold.ToString();
    }

    // ============== Pull-to-refresh ==============
    private async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadMyListingsAsync();
        RefreshView.IsRefreshing = false;
    }

    // ============== İlana tıklayınca: detay sayfası ==============
    private async void OnListingTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not int id) return;
        await OpenDetailAsync(id);
    }

    private async Task OpenDetailAsync(int id)
    {
        var services = Application.Current!.Handler.MauiContext!.Services;
        var detailPage = services.GetRequiredService<ListingDetailPage>();
        detailPage.SetListingId(id);
        await Navigation.PushAsync(detailPage);
    }

    // ============== ✏️ Düzenle ==============
    private async void OnEditClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not int id) return;

        var services = Application.Current!.Handler.MauiContext!.Services;
        var editPage = services.GetRequiredService<AddEditListingPage>();
        editPage.SetEditingId(id);
        await Navigation.PushAsync(editPage);
    }

    // ============== ✅ Satıldı olarak işaretle ==============
    private async void OnMarkSoldClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not int id) return;

        var confirm = await DisplayAlert(
            "Satıldı Olarak İşaretle",
            "Bu ilanı satıldı olarak işaretlemek istediğine emin misin?",
            "Evet",
            "Vazgeç");

        if (!confirm) return;

        var success = await _api.PatchAsync($"/api/listings/{id}/sold");

        if (success)
        {
            await DisplayAlert("Başarılı ✅", "İlan satıldı olarak işaretlendi.", "Tamam");
            await LoadMyListingsAsync();
        }
        else
        {
            await DisplayAlert("Hata", "İşlem başarısız oldu.", "Tamam");
        }
    }

    // ============== 🗑 Sil ==============
    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not int id) return;

        var confirm = await DisplayAlert(
            "İlanı Sil",
            "Bu ilanı kalıcı olarak silmek istediğine emin misin?",
            "Evet, Sil",
            "Vazgeç");

        if (!confirm) return;

        var success = await _api.DeleteAsync($"/api/listings/{id}");

        if (success)
        {
            await DisplayAlert("Silindi 🗑", "İlan başarıyla silindi.", "Tamam");
            await LoadMyListingsAsync();
        }
        else
        {
            await DisplayAlert("Hata", "Silme işlemi başarısız oldu.", "Tamam");
        }
    }

    // ============== ➕ Yeni ilan ==============
    private async void OnNewListingClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//addlisting");
    }

    // ============== ☰ Hamburger ==============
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