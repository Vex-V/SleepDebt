namespace SleepApp.Core.Engine;

public class RecoveryPlan
{
    public bool   IsAchievable  { get; init; }
    public double DailyTarget   { get; init; }
    public int    DaysRemaining { get; init; }
    public double ProjectedDebt { get; init; }
}

public static class RecoveryPlanner
{
    public static RecoveryPlan Plan(double currentDebt, DateTime targetDate)
    {
        int days = Math.Max(1, (targetDate.Date - DateTime.Today).Days);

        double debtAtMax = Project(currentDebt, ModelParams.HMax, days);
        if (debtAtMax >= ModelParams.Tau1)
            return new RecoveryPlan { IsAchievable = false, DaysRemaining = days, ProjectedDebt = debtAtMax };

        double lo = ModelParams.HMin, hi = ModelParams.HMax;
        for (int i = 0; i < 40; i++)
        {
            double mid = (lo + hi) / 2.0;
            if (Project(currentDebt, mid, days) < ModelParams.Tau1)
                hi = mid;
            else
                lo = mid;
        }

        double target = Math.Ceiling(hi * 4) / 4.0;
        return new RecoveryPlan
        {
            IsAchievable  = true,
            DailyTarget   = target,
            DaysRemaining = days,
            ProjectedDebt = Project(currentDebt, target, days)
        };
    }

    private static double Project(double debt, double dailyHours, int days)
    {
        var schedule = Enumerable.Repeat(dailyHours, days).ToArray();
        var traj = SleepDebtEngine.SimulateDebt(schedule, debt);
        return traj[^1];
    }
}
