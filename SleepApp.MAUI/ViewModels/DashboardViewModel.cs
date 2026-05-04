using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SleepApp.Core.Engine;
using SleepApp.Core.Models;
using SleepApp.Data.Repositories;

namespace SleepApp.MAUI.ViewModels;

public partial class DashboardViewModel : BaseViewModel
{
    private readonly ISleepLogRepository _repo;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private const int UserId = 1;

    [ObservableProperty] private double    currentDebt;
    [ObservableProperty] private SleepZone currentZone;
    [ObservableProperty] private double    performanceScore;
    [ObservableProperty] private string    zoneLabelText = string.Empty;
    [ObservableProperty] private Color     zoneColor     = Colors.Gray;
    [ObservableProperty] private double    todayHours    = 7.5;
    [ObservableProperty] private string    errorMessage  = string.Empty;

    public DashboardViewModel(ISleepLogRepository repo)
    {
        _repo = repo;
        Title = "Sleep Dashboard";
    }

    public async Task LoadAsync()
    {
        if (!await _lock.WaitAsync(0)) return; // skip if already loading
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var entries = await _repo.GetAllAsync(UserId);
            var hours   = entries.OrderBy(e => e.Date).Select(e => e.HoursSlept).ToArray();
            UpdateDebt(hours);
        }
        catch (Exception ex)
        {
            ErrorMessage = "Could not load data.";
            System.Diagnostics.Debug.WriteLine($"[Dashboard] LoadAsync failed: {ex}");
        }
        finally
        {
            IsBusy = false;
            _lock.Release();
        }
    }

    private void UpdateDebt(double[] hours)
    {
        var trajectory = SleepDebtEngine.SimulateDebt(hours);
        CurrentDebt      = trajectory[^1];
        CurrentZone      = ZoneClassifier.Classify(CurrentDebt);
        PerformanceScore = PerformanceCalculator.Compute(CurrentDebt) * 100.0;
        ZoneLabelText    = CurrentZone.ToString();
        ZoneColor        = CurrentZone switch
        {
            SleepZone.Rested   => Color.FromArgb("#1D9E75"),
            SleepZone.Fatigued => Color.FromArgb("#EF9F27"),
            _                  => Color.FromArgb("#D85A30")
        };
    }

    [RelayCommand]
    private async Task LogTodaySleepAsync()
    {
        ErrorMessage = string.Empty;
        try
        {
            var entry = new SleepEntry
            {
                UserId     = UserId,
                Date       = DateTime.Today,
                HoursSlept = TodayHours
            };
            await _repo.SaveAsync(entry);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Failed to save sleep entry.";
            System.Diagnostics.Debug.WriteLine($"[Dashboard] LogTodaySleep failed: {ex}");
        }
    }
}