using SleepApp.Core.Models;

namespace SleepApp.Core.Engine;

public static class SemesterSimulator
{
    public static ProjectionResult Run(double[] weekTemplate, int seed = 99)
    {
        const int N = 500;
        int T = ModelParams.SemesterT;
        var rng = new Random(seed);

        var allDebt = new double[N][];
        for (int i = 0; i < N; i++)
        {
            var hours = GenerateSchedule(weekTemplate, rng);
            allDebt[i] = SleepDebtEngine.SimulateDebt(hours);
        }

        var p5  = Percentile(allDebt, 0.05, T + 1);
        var p50 = Percentile(allDebt, 0.50, T + 1);
        var p95 = Percentile(allDebt, 0.95, T + 1);

        var rested   = new double[T + 1];
        var fatigued = new double[T + 1];
        var crashed  = new double[T + 1];
        for (int d = 0; d <= T; d++)
        {
            foreach (var traj in allDebt)
            {
                var z = ZoneClassifier.Classify(traj[d]);
                if (z == SleepZone.Rested)        rested[d]++;
                else if (z == SleepZone.Fatigued) fatigued[d]++;
                else                               crashed[d]++;
            }
            rested[d] /= N; fatigued[d] /= N; crashed[d] /= N;
        }

        double examPerf = PerformanceCalculator.Compute(p50[ModelParams.ExamStart]);

        return new ProjectionResult
        {
            P5Debt               = p5,
            MedianDebt           = p50,
            P95Debt              = p95,
            RestedFraction       = rested,
            FatiguedFraction     = fatigued,
            CrashedFraction      = crashed,
            ExamWeekPerformance  = examPerf
        };
    }

    private static double[] Percentile(double[][] data, double p, int length)
    {
        var result = new double[length];
        for (int d = 0; d < length; d++)
        {
            var col = data.Select(t => t[d]).OrderBy(x => x).ToArray();
            double idx = p * (col.Length - 1);
            int lo = (int)idx;
            result[d] = col[lo] + (idx - lo) * (lo + 1 < col.Length ? col[lo + 1] - col[lo] : 0);
        }
        return result;
    }

    private static double[] GenerateSchedule(double[] template, Random rng)
    {
        var h = new double[ModelParams.SemesterT];
        for (int t = 0; t < ModelParams.SemesterT; t++)
        {
            int dow    = t % 7;
            bool exam  = t >= ModelParams.ExamStart;
            double noise   = rng.NextGaussian() * 1.2;
            double examHit = (exam && dow < 5) ? 1.2 : 0.0;
            double mu      = (dow >= 5 ? 8.0 : 6.5) - examHit;
            h[t] = Math.Clamp(mu + noise, ModelParams.HMin, ModelParams.HMax);
        }
        return h;
    }
}
