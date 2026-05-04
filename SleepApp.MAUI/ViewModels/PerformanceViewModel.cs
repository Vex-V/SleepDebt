using CommunityToolkit.Mvvm.ComponentModel;
using SleepApp.Core.Engine;
using SleepApp.Core.Models;
using SleepApp.Data.Repositories;

namespace SleepApp.MAUI.ViewModels;

public partial class PerformanceViewModel : BaseViewModel
{
    private readonly ISleepLogRepository _repo;
    private const int UserId = 1;

    [ObservableProperty] private double    scorePercent;
    [ObservableProperty] private double    currentDebt;
    [ObservableProperty] private SleepZone zone;
    [ObservableProperty] private string    interpretation = string.Empty;

    public PerformanceViewModel(ISleepLogRepository repo)
    {
        _repo = repo;
        Title = "Performance Score";
    }

    public async Task LoadAsync()
    {
        IsBusy = true;

        var entries = await _repo.GetAllAsync(UserId);
        var hours   = entries.OrderBy(e => e.Date).Select(e => e.HoursSlept).ToArray();
        var traj    = SleepDebtEngine.SimulateDebt(hours);

        CurrentDebt  = traj[^1];
        Zone         = ZoneClassifier.Classify(CurrentDebt);
        ScorePercent = PerformanceCalculator.Compute(CurrentDebt) * 100.0;

        Interpretation = ScorePercent switch
        {
            >= 85 => "Sharp — you're well rested",
            >= 65 => "Moderate — some sleep debt building",
            >= 50 => "Low — significant impairment likely",
            _     => "Critical — seek recovery sleep now"
        };

        IsBusy = false;
    }
}
