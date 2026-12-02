using System.Text;

namespace FitTrack.Services;

public class ActivityLog
{
    public DateTime Time { get; set; }
    public int Steps { get; set; }
    public double DistanceKm { get; set; }
    public double Calories { get; set; }
    public int ActiveMinutes { get; set; }
}

public static class FitTrackService
{
    // Hồ sơ người dùng (lưu bền vững bằng Preferences)
    public static double HeightCm
    {
        get => Preferences.Get(nameof(HeightCm), 170.0);
        set => Preferences.Set(nameof(HeightCm), value);
    }

    public static double WeightKg
    {
        get => Preferences.Get(nameof(WeightKg), 60.0);
        set => Preferences.Set(nameof(WeightKg), value);
    }

    public static int Age
    {
        get => Preferences.Get(nameof(Age), 20);
        set => Preferences.Set(nameof(Age), value);
    }

    public static string Gender
    {
        get => Preferences.Get(nameof(Gender), "Nữ");
        set => Preferences.Set(nameof(Gender), value);
    }

    public static double StrideLengthM
    {
        get => Preferences.Get(nameof(StrideLengthM), 0.72);
        set => Preferences.Set(nameof(StrideLengthM), value);
    }

    // Mục tiêu & tiến độ vận động
    public static int TargetSteps
    {
        get => Preferences.Get(nameof(TargetSteps), 8000);
        set => Preferences.Set(nameof(TargetSteps), value);
    }

    public static double TargetCalories
    {
        get => Preferences.Get(nameof(TargetCalories), 350.0);
        set => Preferences.Set(nameof(TargetCalories), value);
    }

    public static int TodaySteps
    {
        get => Preferences.Get(nameof(TodaySteps), 3250);
        set => Preferences.Set(nameof(TodaySteps), value);
    }

    public static int ActiveMinutes
    {
        get => Preferences.Get(nameof(ActiveMinutes), 32);
        set => Preferences.Set(nameof(ActiveMinutes), value);
    }

    public static int CurrentStreak
    {
        get => Preferences.Get(nameof(CurrentStreak), 5);
        set => Preferences.Set(nameof(CurrentStreak), value);
    }

    public static List<ActivityLog> History { get; } = new()
    {
        new ActivityLog { Time = DateTime.Today.AddHours(7), Steps = 1200, DistanceKm = 0.86, Calories = 48, ActiveMinutes = 12 },
        new ActivityLog { Time = DateTime.Today.AddHours(12), Steps = 850, DistanceKm = 0.61, Calories = 34, ActiveMinutes = 9 },
        new ActivityLog { Time = DateTime.Today.AddHours(17), Steps = 1200, DistanceKm = 0.86, Calories = 48, ActiveMinutes = 11 }
    };

    // Lọc nhiễu tín hiệu gia tốc (loại bỏ rung lắc bất thường > 2.8g hoặc < 1.15g)
    public static bool IsValidStep(double accelerationMagnitude)
    {
        return accelerationMagnitude >= 1.15 && accelerationMagnitude <= 2.8;
    }

    // Tính quãng đường (km) theo độ dài bước chân
    public static double CalculateDistanceKm(int steps)
    {
        return Math.Round((steps * StrideLengthM) / 1000.0, 2);
    }

    // Tính lượng calo tiêu thụ (kcal) theo cân nặng & số bước
    public static double CalculateCalories(int steps)
    {
        double distanceKm = CalculateDistanceKm(steps);
        return Math.Round(distanceKm * WeightKg * 0.75, 1);
    }

    // Ghi nhận thêm bước chân mới & cập nhật lịch sử + streak
    public static bool AddSteps(int addedSteps)
    {
        bool wasCompleted = TodaySteps >= TargetSteps;
        TodaySteps += addedSteps;
        ActiveMinutes += Math.Max(1, addedSteps / 100);

        History.Insert(0, new ActivityLog
        {
            Time = DateTime.Now,
            Steps = addedSteps,
            DistanceKm = CalculateDistanceKm(addedSteps),
            Calories = CalculateCalories(addedSteps),
            ActiveMinutes = Math.Max(1, addedSteps / 100)
        });

        bool justCompleted = !wasCompleted && TodaySteps >= TargetSteps;
        if (justCompleted)
            CurrentStreak += 1;

        return justCompleted;
    }

    // Xuất file CSV thật ra thư mục AppDataDirectory
    public static async Task<string> ExportToCsvAsync()
    {
        var sb = new StringBuilder();
        sb.AppendLine("ThoiGian,SoBuoc,QuangDuong_km,Calo_kcal,ThoiGianVanDong_phut");
        foreach (var item in History)
        {
            sb.AppendLine($"{item.Time:dd/MM/yyyy HH:mm},{item.Steps},{item.DistanceKm},{item.Calories},{item.ActiveMinutes}");
        }

        string filePath = Path.Combine(FileSystem.AppDataDirectory, $"FitTrack_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        await File.WriteAllTextAsync(filePath, sb.ToString(), Encoding.UTF8);
        return filePath;
    }
}