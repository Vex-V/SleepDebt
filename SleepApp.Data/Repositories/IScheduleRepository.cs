using SleepApp.Core.Models;

namespace SleepApp.Data.Repositories;

public interface IScheduleRepository
{
    Task<WeekTemplate?> GetLatestAsync(int userId);
    Task                SaveAsync(WeekTemplate template);
}
