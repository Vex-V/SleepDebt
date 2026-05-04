using SleepApp.Core.Models;

namespace SleepApp.Data.Repositories;

public class ScheduleRepository : IScheduleRepository
{
    private readonly AppDatabase _database;

    public ScheduleRepository(AppDatabase database)
    {
        _database = database;
    }

    public async Task<WeekTemplate?> GetLatestAsync(int userId)
    {
        var all = await _database.Connection.Table<WeekTemplate>()
                                            .Where(t => t.UserId == userId)
                                            .ToListAsync();
        return all.LastOrDefault();
    }

    public async Task SaveAsync(WeekTemplate template)
    {
        if (template.Id == 0)
            await _database.Connection.InsertAsync(template);
        else
            await _database.Connection.UpdateAsync(template);
    }
}
