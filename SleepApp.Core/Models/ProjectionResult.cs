namespace SleepApp.Core.Models;

public class ProjectionResult
{
    public double[] MedianDebt           { get; init; } = [];
    public double[] P5Debt               { get; init; } = [];
    public double[] P95Debt              { get; init; } = [];
    public double[] RestedFraction       { get; init; } = [];
    public double[] FatiguedFraction     { get; init; } = [];
    public double[] CrashedFraction      { get; init; } = [];
    public double   ExamWeekPerformance  { get; init; }
}
