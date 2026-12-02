using FitTrack.Services;

namespace FitTrack;

public partial class GoalPage : ContentPage
{
    public GoalPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        sldSteps.Value = FitTrackService.TargetSteps;
        lblTarget.Text = $"{FitTrackService.TargetSteps:N0} bước";
        entTargetCal.Text = FitTrackService.TargetCalories.ToString();
    }

    private void OnTargetChanged(object? sender, ValueChangedEventArgs e)
    {
        int steps = (int)Math.Round(e.NewValue / 500.0) * 500;
        lblTarget.Text = $"{steps:N0} bước";
    }

    private async void OnSaveGoal(object sender, EventArgs e)
    {
        int steps = (int)Math.Round(sldSteps.Value / 500.0) * 500;
        FitTrackService.TargetSteps = steps;

        if (double.TryParse(entTargetCal.Text, out double cal) && cal > 0)
            FitTrackService.TargetCalories = cal;

        await DisplayAlertAsync("Thành công", $"Đã lưu mục tiêu: {FitTrackService.TargetSteps:N0} bước & {FitTrackService.TargetCalories} kcal/ngày!", "OK");
    }

    private async void OnTriggerReminder(object sender, EventArgs e)
    {
        if (!swReminder.IsToggled)
        {
            await DisplayAlertAsync("Thông báo", "Bạn đang tắt nhắc nhở vận động. Hãy bật công tắc để nhận nhắc nhở.", "OK");
            return;
        }

        int remaining = Math.Max(0, FitTrackService.TargetSteps - FitTrackService.TodaySteps);
        string msg = remaining > 0
            ? $"Nhắc nhở vận động: Bạn còn thiếu {remaining:N0} bước để đạt mục tiêu hôm nay. Đứng dậy đi lại vài phút nhé!"
            : "Tuyệt vời! Bạn đã hoàn thành mục tiêu vận động hôm nay rồi.";

        await DisplayAlertAsync("Nhắc nhở vận động", msg, "OK");
    }
}