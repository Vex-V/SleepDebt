using SQLite;
using SleepApp.Core.Models;

namespace SleepApp.Data;

public class AppDatabase
{
    private readonly SQLiteAsyncConnection _db;

    public AppDatabase(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitAsync()
    {
        await _db.CreateTableAsync<SleepEntry>();
        await _db.CreateTableAsync<WeekTemplate>();
        await _db.CreateTableAsync<UserProfile>();
    }

    public SQLiteAsyncConnection Connection => _db;
}
