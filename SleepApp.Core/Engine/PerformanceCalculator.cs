namespace SleepApp.Core.Engine;

public static class PerformanceCalculator
{
    /// P(S) = (1 - P_min) / (1 + exp(k * (S - S0))) + P_min
    public static double Compute(double debt)
    {
        double exp = Math.Exp(ModelParams.KPerf * (debt - ModelParams.S0Perf));
        return (1.0 - ModelParams.PMin) / (1.0 + exp) + ModelParams.PMin;
    }

    public static double[] ComputeAll(double[] debtTrajectory)
        => debtTrajectory.Select(Compute).ToArray();
}
