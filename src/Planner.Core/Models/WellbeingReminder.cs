namespace WorkProPlanner.Core.Models;

public enum ReminderKind { DrinkWater, StandUp, LookFarAway, Meditate, Custom }

/// <summary>A repeating nudge shown as a Windows notification during work hours.</summary>
public class WellbeingReminder
{
    public int Id { get; set; }
    public ReminderKind Kind { get; set; }
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public bool IsEnabled { get; set; }
    public int IntervalMinutes { get; set; }

    public static IReadOnlyList<WellbeingReminder> Defaults() =>
    [
        new() { Kind = ReminderKind.DrinkWater, Title = "Drink water", Message = "Time for a glass of water.", IntervalMinutes = 60 },
        new() { Kind = ReminderKind.StandUp, Title = "Stand up", Message = "Stand up and stretch for a minute.", IntervalMinutes = 45 },
        new() { Kind = ReminderKind.LookFarAway, Title = "Rest your eyes", Message = "Look at something 20 feet away for 20 seconds.", IntervalMinutes = 20 },
        new() { Kind = ReminderKind.Meditate, Title = "1-minute meditation", Message = "Close your eyes and take ten slow breaths.", IntervalMinutes = 120 },
    ];
}
