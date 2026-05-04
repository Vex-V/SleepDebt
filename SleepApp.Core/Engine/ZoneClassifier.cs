using SleepApp.Core.Models;

namespace SleepApp.Core.Engine;

public static class ZoneClassifier
{
    public static SleepZone Classify(double debt)
    {
        if (debt < ModelParams.Tau1) return SleepZone.Rested;
        if (debt < ModelParams.Tau2) return SleepZone.Fatigued;
        return SleepZone.Crashed;
    }

    public static SleepZone[] ClassifyAll(double[] debtTrajectory)
        => debtTrajectory.Select(Classify).ToArray();
}
