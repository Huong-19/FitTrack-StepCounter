using System.Collections.ObjectModel;

namespace FitTrack;

public class AdminUserItem
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsLocked { get; set; }
    public string StatusText => IsLocked ? "Trạng thái: Đã khóa" : "Trạng thái: Hoạt động";
    public string ActionText => IsLocked ? "Mở khóa" : "Khóa";
}

public partial class AdminPage : ContentPage
{
    private readonly ObservableCollection<AdminUserItem> _users =
    [
        new() { FullName = "Nguyễn Văn A", Email = "user1@fittrack.vn", IsLocked = false },
        new() { FullName = "Trần Thị B", Email = "user2@fittrack.vn", IsLocked = false },
        new() { FullName = "Lê Minh C", Email = "user3@fittrack.vn", IsLocked = true }
    ];

    public AdminPage()
    {
        InitializeComponent();
        cvUsers.ItemsSource = _users;
        UpdateUserCount();
    }

    private void UpdateUserCount() =>
        lblUserCount.Text = $"Tổng số người dùng: {_users.Count}";

    private async void OnToggleLock(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is AdminUserItem user)
        {
            user.IsLocked = !user.IsLocked;
            cvUsers.ItemsSource = null;
            cvUsers.ItemsSource = _users;
            await DisplayAlertAsync("Cập nhật", $"{user.Email} -> {(user.IsLocked ? "Đã khóa" : "Hoạt động")}", "OK");
        }
    }
}