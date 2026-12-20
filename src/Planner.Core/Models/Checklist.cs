namespace WorkProPlanner.Core.Models;

/// <summary>A reusable checklist, such as a weekly review or a compliance audit.</summary>
public class ChecklistTemplate
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<string> Items { get; set; } = [];
}

/// <summary>One time working through a checklist.</summary>
public class ChecklistRun
{
    public int Id { get; set; }
    public int TemplateId { get; set; }
    public ChecklistTemplate? Template { get; set; }
    public DateOnly Date { get; set; }

    /// <summary>Indexes into the template's items that were ticked.</summary>
    public List<int> CheckedItems { get; set; } = [];

    public bool IsComplete => Template is not null && CheckedItems.Count >= Template.Items.Count;
}
