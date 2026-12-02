using FitTrack.Services;

namespace FitTrack;

public partial class StatsPage : ContentPage
{
    private string _mode = "Ngày";

    public StatsPage() => InitializeComponent();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RenderStats();
    }

    private void OnDayClicked(object sender, EventArgs e) => SetMode("Ngày");
    private void OnWeekClicked(object sender, EventArgs e) => SetMode("Tuần");
    private void OnMonthClicked(object sender, EventArgs e) => SetMode("Tháng");

    private void SetMode(string mode)
    {
        _mode = mode;
        var buttons = new[] { (btnDay, "Ngày"), (btnWeek, "Tuần"), (btnMonth, "Tháng") };
        foreach (var (btn, name) in buttons)
        {
            bool active = name == _mode;
            btn.BackgroundColor = active ? Color.FromArgb("#2ECC71") : Color.FromArgb("#ECF0F1");
            btn.TextColor = active ? Colors.White : Colors.Black;
        }
        RenderStats();
    }

    private void RenderStats()
    {
        int today = FitTrackService.TodaySteps;
        int mult = _mode == "Tuần" ? 7 : _mode == "Tháng" ? 30 : 1;
        int total = today * mult;

        lblChartTitle.Text = $"Thống kê vận động theo {_mode.ToLower()}";
        lblTotalSteps.Text = $"{total:N0} bước";
        lblTotalDist.Text = $"{FitTrackService.CalculateDistanceKm(total)} km";
        lblTotalCal.Text = $"{FitTrackService.CalculateCalories(total)} kcal";
        lblTotalTime.Text = $"{FitTrackService.ActiveMinutes * mult} phút";

        (string Label, int Value)[] bars = _mode switch
        {
            "Tuần" => [("T2", 5200), ("T3", 7800), ("T4", 6400), ("T5", 8900), ("T6", 7100), ("T7", 9500), ("CN", today)],
            "Tháng" => [("Tuần 1", 42000), ("Tuần 2", 48500), ("Tuần 3", 51000), ("Tuần 4", total / 4)],
            _ => [("07h", 1200), ("10h", 600), ("12h", 850), ("15h", 400), ("17h", Math.Max(600, today - 3050))]
        };

        int maxVal = Math.Max(1, bars.Max(b => b.Value));
        barBox.Children.Clear();
        foreach (var (label, val) in bars)
        {
            barBox.Children.Add(new VerticalStackLayout
            {
                Spacing = 4,
                VerticalOptions = LayoutOptions.End,
                HorizontalOptions = LayoutOptions.Center,
                Children =
                {
                    new BoxView { WidthRequest = 26, HeightRequest = Math.Max(20, (double)val / maxVal * 150), CornerRadius = 6, Color = Color.FromArgb("#2ECC71") },
                    new Label { Text = label, FontSize = 11, HorizontalOptions = LayoutOptions.Center }
                }
            });
        }

        cvHistory.ItemsSource = null;
        cvHistory.ItemsSource = FitTrackService.History;
    }
}