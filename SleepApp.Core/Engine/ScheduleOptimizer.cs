using MathNet.Numerics.Optimization;
using MathNet.Numerics.LinearAlgebra;

namespace SleepApp.Core.Engine;

public static class ScheduleOptimizer
{
    private static readonly double[] Baseline = [6.5, 6.5, 6.5, 6.5, 6.5, 8.0, 8.0];

    public static double[] Optimise(int seed = 42)
    {
        var rng = new Random(seed);

        double Objective(Vector<double> x)
        {
            var h = x.ToArray().Select(v => Math.Clamp(v, ModelParams.HOptMin, ModelParams.HOptMax)).ToArray();
            double budgetPenalty = 1000.0 * Math.Pow(h.Sum() - ModelParams.HBudget, 2);
            return MeanLoss(h, rng, nSims: 50) + budgetPenalty;
        }

        var starts = new[]
        {
            Baseline,
            Enumerable.Repeat(ModelParams.HBudget / 7.0, 7).ToArray(),
            new[] { 8.0, 8.0, 7.0, 7.0, 6.0, 6.5, 6.5 },
        };

        double bestValue = double.MaxValue;
        double[]? bestX = null;

        foreach (var start in starts)
        {
            try
            {
                var x0 = Vector<double>.Build.DenseOfArray(start);
                var obj = ObjectiveFunction.Value(Objective);
                var result = NelderMeadSimplex.Minimum(obj, x0, convergenceTolerance: 1e-4, maximumIterations: 2000);
                if (result.FunctionInfoAtMinimum.Value < bestValue)
                {
                    bestValue = result.FunctionInfoAtMinimum.Value;
                    bestX = result.MinimizingPoint.ToArray();
                }
            }
            catch (MathNet.Numerics.Optimization.MaximumIterationsException)
            {
                // Use the starting point as fallback for this seed
                if (bestX == null) bestX = start;
            }
        }

        var opt = bestX!.Select(v => Math.Clamp(v, ModelParams.HOptMin, ModelParams.HOptMax)).ToArray();
        double scale = ModelParams.HBudget / opt.Sum();
        return opt.Select(v => v * scale).ToArray();
    }

    private static double MeanLoss(double[] weekTemplate, Random rng, int nSims)
    {
        double total = 0.0;
        for (int i = 0; i < nSims; i++)
        {
            var hours = GenerateSchedule(weekTemplate, rng);
            var debt  = SleepDebtEngine.SimulateDebt(hours);
            total += CumulativeLoss(debt);
        }
        return total / nSims;
    }

    private static double[] GenerateSchedule(double[] template, Random rng)
    {
        var h = new double[ModelParams.SemesterT];
        for (int t = 0; t < ModelParams.SemesterT; t++)
        {
            int dow    = t % 7;
            bool exam  = t >= ModelParams.ExamStart;
            double noise   = rng.NextGaussian() * 0.3;
            double examHit = (exam && dow < 5) ? 0.6 : 0.0;
            h[t] = Math.Clamp(template[dow] - examHit + noise, ModelParams.HMin, ModelParams.HMax);
        }
        return h;
    }

    private static double CumulativeLoss(double[] debtTrajectory)
        => debtTrajectory.Take(debtTrajectory.Length - 1).Sum(s => 1.0 - PerformanceCalculator.Compute(s));
}
