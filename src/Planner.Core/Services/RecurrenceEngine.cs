using WorkProPlanner.Core.Models;

namespace WorkProPlanner.Core.Services;

public static class RecurrenceEngine
{
    /// <summary>True when <paramref name="rule"/> puts a task on <paramref name="date"/>.</summary>
    public static bool OccursOn(RecurrenceRule rule, DateOnly date, PlannerSettings settings)
    {
        if (date < rule.StartDate || (rule.EndDate is { } end && date > end))
            return false;

        return rule.Pattern switch
        {
            RecurrencePattern.Daily => true,
            RecurrencePattern.WorkDays => WorkWeek.IsWorkDay(date, settings),
            RecurrencePattern.Weekly => rule.DaysOfWeek.Contains(date.DayOfWeek),
            RecurrencePattern.Monthly => date.Day == ClampedDay(rule.DayOfMonth, date),
            RecurrencePattern.Quarterly => (date.Month - rule.StartDate.Month) % 3 == 0
                                           && date.Day == ClampedDay(rule.DayOfMonth, date),
            _ => false,
        };
    }

    /// <summary>All dates in [from, to] on which the rule occurs.</summary>
    public static IEnumerable<DateOnly> Occurrences(RecurrenceRule rule, DateOnly from, DateOnly to, PlannerSettings settings)
    {
        for (var d = from; d <= to; d = d.AddDays(1))
            if (OccursOn(rule, d, settings))
                yield return d;
    }

    /// <summary>Creates the task for one occurrence of a rule.</summary>
    public static PlannerTask CreateTask(RecurrenceRule rule, DateOnly date) => new()
    {
        Title = rule.Title,
        Date = date,
        StartTime = rule.Time,
        Category = rule.Category,
        RecurrenceRuleId = rule.Id,
    };

    static int ClampedDay(int dayOfMonth, DateOnly date) =>
        Math.Clamp(dayOfMonth, 1, DateTime.DaysInMonth(date.Year, date.Month));
}
