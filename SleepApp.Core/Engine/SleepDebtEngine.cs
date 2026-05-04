namespace SleepApp.Core.Engine;

public static class SleepDebtEngine
{
    /// S[t+1] = max(0, alpha*S[t] + D_t - R_t)
    public static double[] SimulateDebt(double[] hours, double initialDebt = 0.0)
    {
        int T = hours.Length;
        var S = new double[T + 1];
        S[0] = initialDebt;
        for (int t = 0; t < T; t++)
        {
            double deficit  = Math.Max(0.0, ModelParams.HStar - hours[t]);
            double recovery = ModelParams.Beta * Math.Min(S[t], Math.Max(0.0, hours[t] - ModelParams.HStar));
            S[t + 1] = Math.Max(0.0, ModelParams.Alpha * S[t] + deficit - recovery);
        }
        return S;
    }

    /// S* = (h* - h_bar) / (1 - alpha), or 0 if h_bar >= h*
    public static double FixedPoint(double hBar)
        => hBar >= ModelParams.HStar
            ? 0.0
            : (ModelParams.HStar - hBar) / (1.0 - ModelParams.Alpha);
}
