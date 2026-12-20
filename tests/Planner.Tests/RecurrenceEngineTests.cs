using WorkProPlanner.Core.Models;
using WorkProPlanner.Core.Services;

namespace WorkProPlanner.Tests;

public class RecurrenceEngineTests
{
    static readonly PlannerSettings MonFri = new() { WorkWeek = WorkWeekPreset.MondayToFriday };
    static readonly DateOnly Jan1 = new(2027, 1, 1); // a Friday

    [Fact]
    public void WorkDays_rule_skips_weekend_for_monday_to_friday()
    {
        var rule = new RecurrenceRule { Pattern = RecurrencePattern.WorkDays, StartDate = Jan1 };
        var days = RecurrenceEngine.Occurrences(rule, Jan1, new(2027, 1, 7), MonFri).ToList();
        Assert.Equal([new(2027, 1, 1), new(2027, 1, 4), new(2027, 1, 5), new(2027, 1, 6), new(2027, 1, 7)], days);
    }

    [Fact]
    public void WorkDays_rule_includes_saturday_for_monday_to_saturday()
    {
        var settings = new PlannerSettings { WorkWeek = WorkWeekPreset.MondayToSaturday };
        var rule = new RecurrenceRule { Pattern = RecurrencePattern.WorkDays, StartDate = Jan1 };
        Assert.True(RecurrenceEngine.OccursOn(rule, new(2027, 1, 2), settings));
        Assert.False(RecurrenceEngine.OccursOn(rule, new(2027, 1, 3), settings));
    }

    [Fact]
    public void Weekly_rule_hits_only_chosen_days()
    {
        var rule = new RecurrenceRule { Pattern = RecurrencePattern.Weekly, DaysOfWeek = [DayOfWeek.Friday], StartDate = Jan1 };
        var days = RecurrenceEngine.Occurrences(rule, Jan1, new(2027, 1, 31), MonFri).ToList();
        Assert.Equal(5, days.Count);
        Assert.All(days, d => Assert.Equal(DayOfWeek.Friday, d.DayOfWeek));
    }

    [Fact]
    public void Monthly_rule_on_31st_falls_on_last_day_of_short_months()
    {
        var rule = new RecurrenceRule { Pattern = RecurrencePattern.Monthly, DayOfMonth = 31, StartDate = Jan1 };
        Assert.True(RecurrenceEngine.OccursOn(rule, new(2027, 2, 28), MonFri));
        Assert.True(RecurrenceEngine.OccursOn(rule, new(2027, 4, 30), MonFri));
        Assert.False(RecurrenceEngine.OccursOn(rule, new(2027, 4, 29), MonFri));
    }

    [Fact]
    public void Quarterly_rule_repeats_every_three_months_from_start()
    {
        var rule = new RecurrenceRule { Pattern = RecurrencePattern.Quarterly, DayOfMonth = 15, StartDate = Jan1 };
        var days = RecurrenceEngine.Occurrences(rule, Jan1, new(2027, 12, 31), MonFri).ToList();
        Assert.Equal([new(2027, 1, 15), new(2027, 4, 15), new(2027, 7, 15), new(2027, 10, 15)], days);
    }

    [Fact]
    public void Rule_respects_end_date()
    {
        var rule = new RecurrenceRule { Pattern = RecurrencePattern.Daily, StartDate = Jan1, EndDate = new(2027, 1, 3) };
        Assert.Equal(3, RecurrenceEngine.Occurrences(rule, Jan1, new(2027, 1, 10), MonFri).Count());
    }

    [Fact]
    public void Custom_work_week_uses_chosen_days()
    {
        var settings = new PlannerSettings
        {
            WorkWeek = WorkWeekPreset.Custom,
            CustomWorkDays = [DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday],
        };
        Assert.True(WorkWeek.IsWorkDay(new(2027, 1, 3), settings));   // Sunday
        Assert.False(WorkWeek.IsWorkDay(new(2027, 1, 1), settings));  // Friday
    }

    [Fact]
    public void Start_of_week_is_monday()
    {
        Assert.Equal(new DateOnly(2026, 12, 28), WorkWeek.StartOfWeek(Jan1));
        Assert.Equal(new DateOnly(2027, 1, 4), WorkWeek.StartOfWeek(new(2027, 1, 4)));
    }
}
