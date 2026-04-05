namespace Meditate.Api.Models;

public class VerseSelection
{
    public int Id { get; set; }

    public int DailyMeditationId { get; set; }
    public string ReferenceLabel { get; set; } = string.Empty;
    public string? VerseTextSnapshot { get; set; }
    public string? Note { get; set; }

    public DailyMeditation DailyMeditation { get; set; } = null!;
}