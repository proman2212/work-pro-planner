namespace WorkProPlanner.Core.Models;

public enum RecurrencePattern { Daily, WorkDays, Weekly, Monthly, Quarterly }

/// <summary>A template that puts a task on matching days automatically.</summary>
public class RecurrenceRule
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public RecurrencePattern Pattern { get; set; }

    /// <summary>For <see cref="RecurrencePattern.Weekly"/>: the days it repeats on.</summary>
    public DayOfWeek[] DaysOfWeek { get; set; } = [];

    /// <summary>For Monthly and Quarterly: day of the month (clamped to the month's length).</summary>
    public int DayOfMonth { get; set; } = 1;

    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public TimeOnly? Time { get; set; }
    public TaskCategory Category { get; set; }
}
