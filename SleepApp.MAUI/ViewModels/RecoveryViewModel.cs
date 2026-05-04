using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SleepApp.Core.Engine;
using SleepApp.Data.Repositories;

namespace SleepApp.MAUI.ViewModels;

public partial class RecoveryViewModel : BaseViewModel
{
    private readonly ISleepLogRepository _repo;
    private const int UserId = 1;

    [ObservableProperty] private DateTime targetDate    = DateTime.Today.AddDays(14);
    [ObservableProperty] private bool     isAchievable;
    [ObservableProperty] private double   dailyTarget;
    [ObservableProperty] private int      daysRemaining;
    [ObservableProperty] private string   resultMessage = string.Empty;

    public RecoveryViewModel(ISleepLogRepository repo)
    {
        _repo = repo;
        Title = "Recovery Planner";
    }

    [RelayCommand]
    private async Task CalculateAsync()
    {
        IsBusy = true;

        var entries = await _repo.GetAllAsync(UserId);
        var hours   = entries.OrderBy(e => e.Date).Select(e => e.HoursSlept).ToArray();
        var traj    = SleepDebtEngine.SimulateDebt(hours);
        double debt = traj[^1];

        var plan = RecoveryPlanner.Plan(debt, TargetDate);

        IsAchievable  = plan.IsAchievable;
        DailyTarget   = plan.DailyTarget;
        DaysRemaining = plan.DaysRemaining;

        ResultMessage = plan.IsAchievable
            ? $"Sleep {plan.DailyTarget:F2} hrs/night for {plan.DaysRemaining} days to reach Rested."
            : $"Not achievable by {TargetDate:MMM d} — choose a later date or consult a doctor.";

        IsBusy = false;
    }
}
