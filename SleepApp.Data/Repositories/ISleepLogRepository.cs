using SleepApp.Core.Models;

namespace SleepApp.Data.Repositories;

public interface ISleepLogRepository
{
    Task<List<SleepEntry>> GetAllAsync(int userId);
    Task<SleepEntry?>      GetByDateAsync(int userId, DateTime date);
    Task                   SaveAsync(SleepEntry entry);
    Task                   DeleteAsync(int id);
}
