using COMP1786_Hybrid.Models;
using COMP1786_Hybrid.Data;
using System.Collections.ObjectModel;

namespace COMP1786_Hybrid.Views;

public partial class HikeListPage : ContentPage
{
    private readonly HikeRepository _repo;
    private List<Hike> _allHikes;

    public HikeListPage()
    {
        InitializeComponent();
        _repo = new HikeRepository();
        _allHikes = new List<Hike>(); // Sửa Warning CS8618
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadData();
    }

    private async Task LoadData()
    {
        _allHikes = await _repo.GetHikesAsync();
        HikeCollection.ItemsSource = _allHikes;
    }

    // --- ĐÂY LÀ HÀM BẠN ĐANG THIẾU (Sửa lỗi XFC0002) ---
    private async void OnAddHikeClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HikeEntryPage
        {
            BindingContext = new Hike()
        });
    }
    // ----------------------------------------------------

    private async void OnHikeSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Hike selectedHike)
        {
            await Navigation.PushAsync(new HikeEntryPage
            {
                BindingContext = selectedHike
            });
            HikeCollection.SelectedItem = null;
        }
    }

    private void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        var searchTerm = e.NewTextValue;

        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            HikeCollection.ItemsSource = _allHikes;
        }
        else
        {
            var filteredList = _allHikes.Where(h =>
                h.Name.ToLower().Contains(searchTerm.ToLower())).ToList();

            HikeCollection.ItemsSource = filteredList;
        }
    }

    private async void OnResetDatabaseClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Warning", "Delete ALL data?", "YES", "NO");
        if (confirm)
        {
            await _repo.DeleteAllHikesAsync();
            await LoadData();
        }
    }
}