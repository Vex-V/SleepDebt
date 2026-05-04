using SQLite;

namespace SleepApp.Core.Models;

public class UserProfile
{
    [PrimaryKey, AutoIncrement]
    public int      Id            { get; set; }
    public string   Name          { get; set; } = "Student";
    public DateTime SemesterStart { get; set; } = DateTime.Today;
}