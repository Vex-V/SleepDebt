using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SleepApp.Core.Engine;
using SleepApp.Core.Models;
using SleepApp.Data.Repositories;

namespace SleepApp.MAUI.ViewModels;

public partial class WeekPlannerViewModel : BaseViewModel
{
    private readonly IScheduleRepository _repo;
    private const int UserId = 1;

    [ObservableProperty] private bool     isOptimising;
    [ObservableProperty] private double[] suggestedHours = new double[7];
    [ObservableProperty] private bool     hasExamDays;
    [ObservableProperty] private bool     hasEarlyClasses;

    public WeekPlannerViewModel(IScheduleRepository repo)
    {
        _repo  = repo;
        Title  = "Week Planner";
        SuggestedHours = [7.0, 7.0, 7.0, 7.0, 7.0, 8.0, 8.0];
    }

    [RelayCommand]
    private async Task RunOptimizerAsync()
    {
        IsOptimising = true;
        var result = await Task.Run(() => ScheduleOptimizer.Optimise());

        // Apply user context adjustments
        if (HasExamDays)
            for (int i = 0; i < 5; i++) result[i] = Math.Min(result[i] + 0.5, 10.0);
        if (HasEarlyClasses)
            for (int i = 0; i < 5; i++) result[i] = Math.Max(result[i] - 0.5, 4.0);

        SuggestedHours = result;
        IsOptimising = false;
    }

    [RelayCommand]
    private async Task SaveTemplateAsync()
    {
        var template = new WeekTemplate
        {
            UserId = UserId,
            Label  = "Optimised",
            Hours  = SuggestedHours
        };
        await _repo.SaveAsync(template);
    }
}
