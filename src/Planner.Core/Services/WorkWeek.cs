using WorkProPlanner.Core.Models;

namespace WorkProPlanner.Core.Services;

public static class WorkWeek
{
    static readonly DayOfWeek[] MonFri =
        [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday];

    static readonly DayOfWeek[] MonSat = [.. MonFri, DayOfWeek.Saturday];

    public static IReadOnlyList<DayOfWeek> WorkDays(PlannerSettings settings) => settings.WorkWeek switch
    {
        WorkWeekPreset.MondayToFriday => MonFri,
        WorkWeekPreset.MondayToSaturday => MonSat,
        _ => settings.CustomWorkDays.Distinct().OrderBy(d => ((int)d + 6) % 7).ToArray(),
    };

    public static bool IsWorkDay(DateOnly date, PlannerSettings settings) =>
        WorkDays(settings).Contains(date.DayOfWeek);

    /// <summary>The Monday on or before <paramref name="date"/>. Weeks always start on Monday.</summary>
    public static DateOnly StartOfWeek(DateOnly date) =>
        date.AddDays(-(((int)date.DayOfWeek + 6) % 7));
}
