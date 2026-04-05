namespace Meditate.Api.DTOs.Dashboard;

public class ReadingDto
{
    public string Book { get; set; } = string.Empty;
    public int StartChapter { get; set; }
    public int? StartVerse { get; set; }
    public int? EndChapter { get; set; }
    public int? EndVerse { get; set; }
    public string ReferenceLabel { get; set; } = string.Empty;
}
