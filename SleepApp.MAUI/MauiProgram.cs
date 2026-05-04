using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using SleepApp.Data;
using SleepApp.Data.Repositories;
using SleepApp.MAUI.ViewModels;
using SleepApp.MAUI.Views;

namespace SleepApp.MAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<AppDatabase>(sp =>
        {
            SQLitePCL.Batteries_V2.Init();
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "sleepapp.db3");
            var db = new AppDatabase(dbPath);
            Task.Run(() => db.InitAsync()).GetAwaiter().GetResult();
            return db;
        });

        builder.Services.AddSingleton<ISleepLogRepository, SleepLogRepository>();
        builder.Services.AddSingleton<IScheduleRepository, ScheduleRepository>();

        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<WeekPlannerViewModel>();
        builder.Services.AddTransient<ProjectionViewModel>();
        builder.Services.AddTransient<RecoveryViewModel>();
        builder.Services.AddTransient<PerformanceViewModel>();

        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<WeekPlannerPage>();
        builder.Services.AddTransient<ProjectionPage>();
        builder.Services.AddTransient<RecoveryPage>();
        builder.Services.AddTransient<PerformancePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
