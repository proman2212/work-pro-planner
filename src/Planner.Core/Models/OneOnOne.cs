namespace WorkProPlanner.Core.Models;

/// <summary>Someone you meet with regularly.</summary>
public class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Role { get; set; }

    /// <summary>Days between 1:1s, for example 7 for weekly or 14 for fortnightly.</summary>
    public int CadenceDays { get; set; } = 7;

    public DateOnly? NextMeeting { get; set; }

    /// <summary>Running list of topics to raise at the next 1:1.</summary>
    public string? TalkingPoints { get; set; }

    public List<OneOnOneMeeting> Meetings { get; set; } = [];
}

public class OneOnOneMeeting
{
    public int Id { get; set; }
    public int PersonId { get; set; }
    public Person? Person { get; set; }
    public DateOnly Date { get; set; }
    public string? Notes { get; set; }
    public string? ActionItems { get; set; }
}
