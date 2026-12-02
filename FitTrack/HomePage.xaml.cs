using FitTrack.Services;

namespace FitTrack;

public partial class HomePage : ContentPage
{
    private readonly IDispatcherTimer _timer;

    public HomePage()
    {
        InitializeComponent();
        StartAccelerometerIfSupported();

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(500);
        _timer.Tick += async (_, _) =>
        {
            bool reachedGoal = FitTrackService.AddSteps(10);
            RefreshDashboard();
            if (reachedGoal)
            {
                _timer.Stop();
                await DisplayAlertAsync("Chúc mừng!", $"Bạn đã đạt mục tiêu {FitTrackService.TargetSteps:N0} bước! Streak: {FitTrackService.CurrentStreak} ngày.", "OK");
            }
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshDashboard();
    }

    private void OnToggleRun(object sender, EventArgs e)
    {
        if (_timer.IsRunning)
            _timer.Stop();
        else
            _timer.Start();
    }

    private async void OnSimulateSteps(object sender, EventArgs e)
    {
        bool reachedGoal = FitTrackService.AddSteps(500);
        RefreshDashboard();
        if (reachedGoal)
        {
            await DisplayAlertAsync("Chúc mừng!", $"Bạn đã đạt mục tiêu {FitTrackService.TargetSteps:N0} bước! Streak hiện tại: {FitTrackService.CurrentStreak} ngày.", "OK");
        }
    }

    private async void OnSyncCloud(object sender, EventArgs e)
    {
        await Task.Delay(400);
        await DisplayAlertAsync("Đồng bộ Cloud", $"Đã đồng bộ {FitTrackService.TodaySteps:N0} bước chân và chỉ số vận động lên máy chủ.", "OK");
    }

    private void StartAccelerometerIfSupported()
    {
        if (Accelerometer.Default.IsSupported && !Accelerometer.Default.IsMonitoring)
        {
            Accelerometer.Default.ReadingChanged += (_, e) =>
            {
                var v = e.Reading.Acceleration;
                double magnitude = Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
                if (FitTrackService.IsValidStep(magnitude))
                {
                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        bool reachedGoal = FitTrackService.AddSteps(1);
                        RefreshDashboard();
                        if (reachedGoal)
                        {
                            await DisplayAlertAsync("Chúc mừng!", $"Bạn đã hoàn thành mục tiêu {FitTrackService.TargetSteps:N0} bước hôm nay!", "OK");
                        }
                    });
                }
            };
            Accelerometer.Default.Start(SensorSpeed.UI);
        }
    }

    private void RefreshDashboard()
    {
        int steps = FitTrackService.TodaySteps;
        int target = FitTrackService.TargetSteps;
        double km = FitTrackService.CalculateDistanceKm(steps);
        double kcal = FitTrackService.CalculateCalories(steps);

        lblSteps.Text = steps.ToString("N0");
        prg.Progress = target > 0 ? Math.Min(1.0, (double)steps / target) : 0;
        lblGoal.Text = $"Mục tiêu: {steps:N0} / {target:N0} bước ({(int)(prg.Progress * 100)}%)";
        lblDist.Text = $"{km} km";
        lblCal.Text = $"{kcal} kcal";
        lblTime.Text = $"{FitTrackService.ActiveMinutes} phút";
    }
}