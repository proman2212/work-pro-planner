namespace WorkProPlanner.Core.Models;

public enum TaskCategory { Work, Recharge }

public enum TaskPriority { Normal, High, Top3 }

/// <summary>A single task on a given day.</summary>
public class PlannerTask
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateOnly Date { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public TaskPriority Priority { get; set; }
    public TaskCategory Category { get; set; }
    public bool IsDone { get; set; }
    public string? Notes { get; set; }

    /// <summary>Set when this task was generated from a recurrence rule.</summary>
    public int? RecurrenceRuleId { get; set; }
}
