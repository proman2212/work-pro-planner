namespace WorkProPlanner.Core.Models;

public enum WorkWeekPreset { MondayToFriday, MondayToSaturday, Custom }

public class PlannerSettings
{
    public int Id { get; set; } = 1;
    public WorkWeekPreset WorkWeek { get; set; } = WorkWeekPreset.MondayToFriday;

    /// <summary>Used only when <see cref="WorkWeek"/> is Custom.</summary>
    public DayOfWeek[] CustomWorkDays { get; set; } = [];

    /// <summary>ISO 3166 country code for public holidays, for example "IN" or "US".</summary>
    public string HolidayCountry { get; set; } = "IN";

    public TimeOnly WorkStart { get; set; } = new(9, 0);
    public TimeOnly WorkEnd { get; set; } = new(18, 0);
}
