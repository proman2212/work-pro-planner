namespace WorkProPlanner.Core.Models;

public enum GoalPeriod { Week, Month, Year }

public class Goal
{
    public int Id { get; set; }
    public GoalPeriod Period { get; set; }

    /// <summary>First day of the week, month or year the goal belongs to.</summary>
    public DateOnly PeriodStart { get; set; }

    public string Text { get; set; } = "";
    public bool IsDone { get; set; }
}
