using FitTrack.Services;

namespace FitTrack;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
        LoadProfile();
    }

    private void LoadProfile()
    {
        txtHeight.Text = FitTrackService.HeightCm.ToString();
        txtWeight.Text = FitTrackService.WeightKg.ToString();
        txtAge.Text = FitTrackService.Age.ToString();
        pkGender.SelectedItem = FitTrackService.Gender;
        txtStride.Text = FitTrackService.StrideLengthM.ToString();
    }

    private async void OnSaveProfile(object sender, EventArgs e)
    {
        if (double.TryParse(txtHeight.Text, out double h)) FitTrackService.HeightCm = h;
        if (double.TryParse(txtWeight.Text, out double w)) FitTrackService.WeightKg = w;
        if (int.TryParse(txtAge.Text, out int a)) FitTrackService.Age = a;
        if (pkGender.SelectedItem is string g) FitTrackService.Gender = g;
        if (double.TryParse(txtStride.Text, out double s)) FitTrackService.StrideLengthM = s;

        await DisplayAlertAsync("Thành công", "Đã lưu hồ sơ cá nhân! Chỉ số quãng đường & calo sẽ tính theo thông số mới.", "OK");
    }

    private async void OnExportData(object sender, EventArgs e)
    {
        string choice = await DisplayActionSheetAsync("Chọn định dạng xuất", "Hủy", null, "Xuất file CSV", "Xuất báo cáo tổng hợp");
        if (string.IsNullOrEmpty(choice) || choice == "Hủy") return;

        string savedPath = await FitTrackService.ExportToCsvAsync();
        await DisplayAlertAsync("Xuất dữ liệu thành công", $"Đã lưu file tại:\n{savedPath}", "OK");
    }

    private async void OnLogout(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
    }
}