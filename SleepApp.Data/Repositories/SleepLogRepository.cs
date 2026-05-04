using SleepApp.Core.Models;

namespace SleepApp.Data.Repositories;

public class SleepLogRepository : ISleepLogRepository
{
    private readonly AppDatabase _database;

    public SleepLogRepository(AppDatabase database)
    {
        _database = database;
    }

    public Task<List<SleepEntry>> GetAllAsync(int userId)
        => _database.Connection.Table<SleepEntry>()
                               .Where(e => e.UserId == userId)
                               .ToListAsync();

    public async Task<SleepEntry?> GetByDateAsync(int userId, DateTime date)
    {
        var all = await _database.Connection.Table<SleepEntry>()
                                            .Where(e => e.UserId == userId)
                                            .ToListAsync();
        return all.FirstOrDefault(e => e.Date.Date == date.Date);
    }

    public async Task SaveAsync(SleepEntry entry)
    {
        var existing = await GetByDateAsync(entry.UserId, entry.Date);
        if (existing != null)
        {
            entry.Id = existing.Id;
            await _database.Connection.UpdateAsync(entry);
        }
        else
        {
            await _database.Connection.InsertAsync(entry);
        }
    }

    public Task DeleteAsync(int id)
        => _database.Connection.DeleteAsync<SleepEntry>(id);
}
