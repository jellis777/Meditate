namespace Meditate.Api.Models;

public class BiblePlanDayReading
{
    public int Id { get; set; }
    public int BiblePlanDayId { get; set; }
    public int SortOrder { get; set; }

    public string Book { get; set; } = string.Empty;
    public int StartChapter { get; set; }
    public int? StartVerse { get; set; }
    public int? EndChapter { get; set; }
    public int? EndVerse { get; set; }
    public string ReferenceLabel { get; set; } = string.Empty;

    public BiblePlanDay BiblePlanDay { get; set; } = null!;
}
