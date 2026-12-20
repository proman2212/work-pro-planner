using Microsoft.EntityFrameworkCore;
using WorkProPlanner.Core.Models;

namespace WorkProPlanner.Data;

public class PlannerDbContext(DbContextOptions<PlannerDbContext> options) : DbContext(options)
{
    public DbSet<PlannerTask> Tasks => Set<PlannerTask>();
    public DbSet<RecurrenceRule> RecurrenceRules => Set<RecurrenceRule>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<OneOnOneMeeting> Meetings => Set<OneOnOneMeeting>();
    public DbSet<ChecklistTemplate> ChecklistTemplates => Set<ChecklistTemplate>();
    public DbSet<ChecklistRun> ChecklistRuns => Set<ChecklistRun>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<WellbeingReminder> Reminders => Set<WellbeingReminder>();
    public DbSet<PlannerSettings> Settings => Set<PlannerSettings>();

    /// <summary>Default location: %LOCALAPPDATA%\WorkProPlanner\planner.db</summary>
    public static string DefaultDatabasePath()
    {
        var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WorkProPlanner");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, "planner.db");
    }

    public static PlannerDbContext Open(string? path = null)
    {
        var options = new DbContextOptionsBuilder<PlannerDbContext>()
            .UseSqlite($"Data Source={path ?? DefaultDatabasePath()}")
            .Options;
        var db = new PlannerDbContext(options);
        db.Database.EnsureCreated();
        db.SeedDefaults();
        return db;
    }

    /// <summary>Adds settings and the built-in wellbeing reminders on first run.</summary>
    public void SeedDefaults()
    {
        if (!Settings.Any())
            Settings.Add(new PlannerSettings());
        if (!Reminders.Any())
            Reminders.AddRange(WellbeingReminder.Defaults());
        SaveChanges();
    }

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<PlannerTask>().HasIndex(t => t.Date);
        b.Entity<PlannerTask>().HasIndex(t => new { t.RecurrenceRuleId, t.Date });
        b.Entity<Goal>().HasIndex(g => new { g.Period, g.PeriodStart });
        b.Entity<ChecklistRun>().Ignore(r => r.IsComplete);

        // Arrays of days are stored as comma-separated numbers, e.g. "1,3,5".
        b.Entity<RecurrenceRule>().Property(r => r.DaysOfWeek).HasConversion(
            v => string.Join(',', v.Select(d => (int)d)),
            v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => (DayOfWeek)int.Parse(s)).ToArray());
        b.Entity<PlannerSettings>().Property(s => s.CustomWorkDays).HasConversion(
            v => string.Join(',', v.Select(d => (int)d)),
            v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => (DayOfWeek)int.Parse(s)).ToArray());
        b.Entity<PlannerSettings>().Property(s => s.Id).ValueGeneratedNever();
    }
}
