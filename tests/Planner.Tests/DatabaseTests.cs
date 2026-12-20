using WorkProPlanner.Core.Models;
using WorkProPlanner.Data;

namespace WorkProPlanner.Tests;

public class DatabaseTests : IDisposable
{
    readonly string _path = Path.Combine(Path.GetTempPath(), $"wpp-test-{Guid.NewGuid():N}.db");

    [Fact]
    public void First_open_seeds_settings_and_reminders()
    {
        using var db = PlannerDbContext.Open(_path);
        Assert.Single(db.Settings);
        Assert.Equal(4, db.Reminders.Count());
    }

    [Fact]
    public void Tasks_and_custom_work_week_round_trip()
    {
        using (var db = PlannerDbContext.Open(_path))
        {
            db.Tasks.Add(new PlannerTask { Title = "Plan Q1", Date = new(2027, 1, 4), Category = TaskCategory.Work });
            var s = db.Settings.Single();
            s.WorkWeek = WorkWeekPreset.Custom;
            s.CustomWorkDays = [DayOfWeek.Monday, DayOfWeek.Wednesday];
            db.SaveChanges();
        }
        using (var db = PlannerDbContext.Open(_path))
        {
            Assert.Equal("Plan Q1", db.Tasks.Single().Title);
            Assert.Equal([DayOfWeek.Monday, DayOfWeek.Wednesday], db.Settings.Single().CustomWorkDays);
        }
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        File.Delete(_path);
    }
}
