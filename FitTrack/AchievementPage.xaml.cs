using FitTrack.Services;

namespace FitTrack;

public record FriendRank(string Name, int Steps);

public partial class AchievementPage : ContentPage
{
    public AchievementPage() => InitializeComponent();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        int steps = FitTrackService.TodaySteps;
        lblStreak.Text = $"🔥 Chuỗi {FitTrackService.CurrentStreak} ngày đạt mục tiêu";

        var badges = new List<string>
        {
            steps >= 1000 ? "🏅 Người mới bắt đầu (1.000+ bước) - Đã mở khóa" : "🔒 Người mới bắt đầu (1.000 bước)",
            steps >= FitTrackService.TargetSteps ? "🎯 Chinh phục mục tiêu ngày - Đã mở khóa" : $"🔒 Đạt mục tiêu ({FitTrackService.TargetSteps:N0} bước)",
            steps >= 10000 ? "🔥 Siêu vận động (10.000+ bước) - Đã mở khóa" : "🔒 Siêu vận động (10.000 bước)"
        };
        cvBadge.ItemsSource = badges;

        cvLeaderboard.ItemsSource = new List<FriendRank>
        {
            new("Bạn (Tôi)", steps),
            new("Lan Phương", 6400),
            new("Phương Anh", 5150),
            new("Minh Anh", 2900)
        }.OrderByDescending(x => x.Steps).ToList();
    }

    private async void OnShareClicked(object sender, EventArgs e)
    {
        int steps = FitTrackService.TodaySteps;
        double km = FitTrackService.CalculateDistanceKm(steps);
        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Title = "Chia sẻ thành tích FitTrack",
            Text = $"Hôm nay mình đạt {steps:N0} bước ({km} km) trên FitTrack! Streak: {FitTrackService.CurrentStreak} ngày."
        });
    }
}