using COMP1786_Hybrid.Models;
using COMP1786_Hybrid.Data;

namespace COMP1786_Hybrid.Views;

public partial class HikeEntryPage : ContentPage
{
    HikeRepository _repo;

    public HikeEntryPage()
    {
        InitializeComponent();
        _repo = new HikeRepository();
    }

    // Hàm này chạy khi trang hiện lên -> Dùng để kiểm tra ẩn/hiện nút Delete
    protected override void OnAppearing()
    {
        base.OnAppearing();

        var currentHike = (Hike)BindingContext;

        // Nếu Hike đã có ID (tức là đang sửa), thì hiện nút Delete
        if (currentHike != null && currentHike.Id != 0)
        {
            DeleteButton.IsVisible = true;
            this.Title = "Edit Hike"; 
        }
        else
        {
            DeleteButton.IsVisible = false; // Ẩn nếu là thêm mới
            this.Title = "New Hike";
        }
    }

    // --- Logic XÓA TỪNG MỤC ---
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var hike = (Hike)BindingContext;

        bool confirm = await DisplayAlert("Delete Hike",
                                          $"Are you sure you want to delete '{hike.Name}'?",
                                          "Yes", "No");
        if (confirm)
        {
            await _repo.DeleteHikeAsync(hike);
            await Navigation.PopAsync(); // Quay về danh sách sau khi xóa
        }
    }

    // --- Logic LƯU (Giữ nguyên như cũ) ---
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        // ... (Logic Validate và Save giữ nguyên như cũ) ...
        if (string.IsNullOrWhiteSpace(NameEntry.Text)) { /*...*/ return; }
        // ...

        var hike = (Hike)BindingContext;
        // Map dữ liệu từ UI vào object...

        await _repo.SaveHikeAsync(hike);
        await DisplayAlert("Success", "Hike saved", "OK");
        await Navigation.PopAsync();
    }
}