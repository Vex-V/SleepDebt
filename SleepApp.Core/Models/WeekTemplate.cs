using SQLite;

namespace SleepApp.Core.Models;

public class WeekTemplate
{
    [PrimaryKey, AutoIncrement]
    public int    Id        { get; set; }
    public int    UserId    { get; set; }
    public string Label     { get; set; } = string.Empty;
    public string HoursJson { get; set; } = "[]";

    [Ignore]
    public double[] Hours
    {
        get => System.Text.Json.JsonSerializer.Deserialize<double[]>(HoursJson) ?? new double[7];
        set => HoursJson = System.Text.Json.JsonSerializer.Serialize(value);
    }
}
