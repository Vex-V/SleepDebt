using SleepApp.Core;
using SleepApp.Core.Engine;
using SleepApp.Core.Models;

namespace SleepApp.Tests;

public class SleepDebtEngineTests
{
    [Fact]
    public void SimulateDebt_ZeroDebt_StaysZeroWhenHoursAtOrAboveTarget()
    {
        var hours  = Enumerable.Repeat(ModelParams.HStar, 14).ToArray();
        var result = SleepDebtEngine.SimulateDebt(hours, initialDebt: 0.0);
        Assert.All(result, d => Assert.Equal(0.0, d, precision: 10));
    }

    [Fact]
    public void SimulateDebt_AccumulatesAtCorrectRateFor6h5Night()
    {
        // One night at 6.5h from zero: D = max(0, alpha*0 + (8-6.5) - 0) = 1.5
        var result = SleepDebtEngine.SimulateDebt([6.5], initialDebt: 0.0);
        Assert.Equal(2, result.Length);
        Assert.Equal(0.0, result[0]);
        Assert.Equal(1.5, result[1], precision: 10);
    }

    [Fact]
    public void FixedPoint_Returns12h5_For6h5ConstantSleep()
    {
        // S* = (8 - 6.5) / (1 - 0.88) = 1.5 / 0.12 = 12.5
        double fp = SleepDebtEngine.FixedPoint(6.5);
        Assert.Equal(12.5, fp, precision: 6);
    }
}

public class ZoneClassifierTests
{
    [Theory]
    [InlineData(0.0,              SleepZone.Rested)]
    [InlineData(3.9,              SleepZone.Rested)]
    [InlineData(ModelParams.Tau1, SleepZone.Fatigued)]  // exactly tau1 -> Fatigued
    [InlineData(7.0,              SleepZone.Fatigued)]
    [InlineData(ModelParams.Tau2, SleepZone.Crashed)]   // exactly tau2 -> Crashed
    [InlineData(15.0,             SleepZone.Crashed)]
    public void Classify_ReturnsCorrectZoneAtBoundaries(double debt, SleepZone expected)
    {
        Assert.Equal(expected, ZoneClassifier.Classify(debt));
    }
}

public class PerformanceCalculatorTests
{
    [Fact]
    public void Compute_AtZeroDebt_IsNearlyOne()
    {
        double p = PerformanceCalculator.Compute(0.0);
        // P(0) = (1-Pmin)/(1+exp(k*(0-S0))) + Pmin ≈ 0.98 with these params
        Assert.True(p > 0.97, $"Expected P(0) ≈ 0.98, got {p}");
    }

    [Fact]
    public void Compute_AtInflectionPoint_IsExactlyMidpoint()
    {
        // At S = S0, exp term = 1, P = (1-Pmin)/2 + Pmin = 0.75
        double p = PerformanceCalculator.Compute(ModelParams.S0Perf);
        Assert.Equal(0.75, p, precision: 10);
    }

    [Fact]
    public void Compute_AtLargeDebt_ApproachesPMin()
    {
        double p = PerformanceCalculator.Compute(100.0);
        Assert.True(Math.Abs(p - ModelParams.PMin) < 0.001,
            $"Expected P(large) ≈ Pmin={ModelParams.PMin}, got {p}");
    }
}

public class RecoveryPlannerTests
{
    [Fact]
    public void Plan_HighDebtAndTomorrowTarget_IsNotAchievable()
    {
        // Extreme debt (50h) with only 1 day — impossible even at HMax
        var plan = RecoveryPlanner.Plan(currentDebt: 50.0, targetDate: DateTime.Today.AddDays(1));
        Assert.False(plan.IsAchievable);
    }
}

public class ScheduleOptimizerTests
{
    [Fact]
    public void Optimise_OutputSumsToHBudget()
    {
        var result = ScheduleOptimizer.Optimise(seed: 42);
        Assert.Equal(7, result.Length);
        double sum = result.Sum();
        Assert.True(Math.Abs(sum - ModelParams.HBudget) < 0.01,
            $"Expected sum={ModelParams.HBudget}, got {sum:F4}");
    }
}
