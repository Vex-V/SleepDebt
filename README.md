# SleepApp — Student Sleep Debt Tracker

A .NET MAUI Android app that models sleep debt accumulation across a university semester, gives you a real-time cognitive performance score, and tells you exactly how much sleep you need to recover before exams.

---

## What it does

| Tab | Description |
|-----|-------------|
| **Dashboard** | Log tonight's sleep with a slider. See your current debt, zone (Rested / Fatigued / Crashed), and cognitive capacity % updated instantly. |
| **Week Planner** | Run a Nelder-Mead optimiser to find the weekly sleep schedule that minimises cumulative performance loss within a 49 h/week budget. Toggle exam days and early classes to adjust. |
| **Projection** | Monte Carlo simulation (500 runs) of the full 16-week semester. Shows the fraction of days you'll spend in each zone and your forecast cognitive capacity during exam week. |
| **Recovery** | Pick a target date, and a binary-search planner tells you the minimum nightly sleep needed to reach the Rested zone by that date. |
| **Performance** | Sigmoid performance score P(S) that maps your current debt to a 50–100 % cognitive capacity range with interpretation text. |

---

## Model

The debt dynamics follow a discrete recurrence:

```
S[t+1] = max(0,  α·S[t]  +  max(0, h* − h[t])  −  β·min(S[t], max(0, h[t] − h*)))
```

| Parameter | Value | Meaning |
|-----------|-------|---------|
| h\* | 8.0 h | Target sleep |
| α | 0.88 | Debt retention per day |
| β | 0.60 | Recovery efficiency |
| τ₁ | 4.0 h | Rested → Fatigued threshold |
| τ₂ | 10.0 h | Fatigued → Crashed threshold |

Cognitive performance uses a logistic function:

```
P(S) = (1 − P_min) / (1 + exp(k·(S − S₀)))  +  P_min
```

with k = 0.40, S₀ = 8.0, P_min = 0.50.

---

## Project structure

```
SleepApp.sln
├── SleepApp.Core          # netstandard2.1 — engine, models, no UI dependency
│   ├── ModelParams.cs     # All validated constants
│   ├── Models/            # SleepEntry, WeekTemplate, UserProfile, ProjectionResult
│   └── Engine/
│       ├── SleepDebtEngine.cs       # Recurrence + fixed-point
│       ├── ZoneClassifier.cs        # Rested/Fatigued/Crashed
│       ├── PerformanceCalculator.cs # Sigmoid score
│       ├── RecoveryPlanner.cs       # Binary-search recovery
│       ├── ScheduleOptimizer.cs     # Nelder-Mead over 50 simulations
│       └── SemesterSimulator.cs     # 500-run Monte Carlo
├── SleepApp.Data          # netstandard2.1 — SQLite persistence
│   ├── AppDatabase.cs
│   └── Repositories/
│       ├── SleepLogRepository.cs
│       └── ScheduleRepository.cs
├── SleepApp.MAUI          # net9.0-android — UI
│   ├── ViewModels/        # MVVM with CommunityToolkit.Mvvm
│   └── Views/             # XAML pages
└── SleepApp.Tests         # net9.0 — xUnit (14 tests)
```

---

## Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- `.NET MAUI` workload: `dotnet workload install maui-android`
- Android SDK (via Visual Studio or Android Studio)
- Android device or emulator with USB debugging enabled

---

## Getting started

```bash
# Clone
git clone https://github.com/<you>/SleepApp.git
cd SleepApp

# Restore
dotnet restore

# Run tests
dotnet test SleepApp.Tests/SleepApp.Tests.csproj

# Deploy to connected Android device
dotnet build SleepApp.MAUI/SleepApp.MAUI.csproj -f net9.0-android -t:Run
```

If your Android SDK is not at the default location, pass the path:

```bash
dotnet build SleepApp.MAUI/SleepApp.MAUI.csproj -f net9.0-android -t:Run \
  -p:AndroidSdkDirectory="/path/to/android-sdk"
```

---

## Running the tests

```bash
dotnet test SleepApp.Tests/SleepApp.Tests.csproj --logger "console;verbosity=normal"
```

14 unit tests covering:
- Debt recurrence correctness
- Fixed-point calculation
- Zone boundary classification
- Performance score at zero debt, inflection point, and saturation
- Recovery planner feasibility
- Optimiser budget constraint

---

## Dependencies

| Package | Used in | Purpose |
|---------|---------|---------|
| MathNet.Numerics 5.0 | Core | Nelder-Mead optimiser |
| sqlite-net-pcl 1.9 | Core, Data | SQLite ORM |
| System.Text.Json 9.0 | Core | WeekTemplate serialisation |
| CommunityToolkit.Mvvm 8.3 | MAUI | Source-generated MVVM |
| CommunityToolkit.Maui 9.1 | MAUI | Converters, behaviours |
| xUnit 2.9 | Tests | Unit testing |