using SQLite;

namespace SleepApp.Core.Models;

public class SleepEntry
{
    [PrimaryKey, AutoIncrement]
    public int      Id          { get; set; }
    public int      UserId      { get; set; }
    public DateTime Date        { get; set; }
    public double   HoursSlept  { get; set; }
}