using CommunityToolkit.Mvvm.ComponentModel;
using SleepApp.Core;
using SleepApp.Core.Engine;
using SleepApp.Core.Models;
using SleepApp.Data.Repositories;

namespace SleepApp.MAUI.ViewModels;

public partial class ProjectionViewModel : BaseViewModel
{
    private readonly IScheduleRepository _repo;
    private const int UserId = 1;

    // Zone fractions at end of semester (0-1)
    [ObservableProperty] private double restedFraction;
    [ObservableProperty] private double fatiguedFraction;
    [ObservableProperty] private double crashedFraction;

    // Peak debt stats
    [ObservableProperty] private double medianPeakDebt;
    [ObservableProperty] private double worstCasePeakDebt;

    // Exam week
    [ObservableProperty] private double examWeekPerformance;
    [ObservableProperty] private double examCrashedPercent;
    [ObservableProperty] private string examZoneMessage = string.Empty;

    // Formatted percentages for display
    public string RestedPercent   => $"{RestedFraction   * 100:F0}%";
    public string FatiguedPercent => $"{FatiguedFraction * 100:F0}%";
    public string CrashedPercent  => $"{CrashedFraction  * 100:F0}%";

    public ProjectionViewModel(IScheduleRepository repo)
    {
        _repo  = repo;
        Title  = "Semester Projection";
    }

    public async Task LoadAsync()
    {
        IsBusy = true;

        var template = await _repo.GetLatestAsync(UserId);
        double[] hours = template?.Hours ?? [6.5, 6.5, 6.5, 6.5, 6.5, 8.0, 8.0];

        var result = await Task.Run(() => SemesterSimulator.Run(hours));

        // Average zone fractions over the whole semester
        RestedFraction   = result.RestedFraction  .Average();
        FatiguedFraction = result.FatiguedFraction.Average();
        CrashedFraction  = result.CrashedFraction .Average();

        MedianPeakDebt   = result.MedianDebt.Max();
        WorstCasePeakDebt= result.P95Debt   .Max();

        ExamWeekPerformance = result.ExamWeekPerformance * 100.0;
        ExamCrashedPercent  = result.CrashedFraction
                                    .Skip(ModelParams.ExamStart)
                                    .Average() * 100.0;

        ExamZoneMessage = ExamCrashedPercent < 10
            ? "You'll be mostly Rested during exams"
            : $"You'll be Crashed for ~{ExamCrashedPercent:F0}% of exam period";

        OnPropertyChanged(nameof(RestedPercent));
        OnPropertyChanged(nameof(FatiguedPercent));
        OnPropertyChanged(nameof(CrashedPercent));

        IsBusy = false;
    }
}