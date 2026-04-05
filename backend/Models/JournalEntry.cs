namespace Meditate.Api.Models;

public class JournalEntry
{
    public int Id { get; set; }

    public int DailyMeditationId { get; set; }
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DailyMeditation DailyMeditation { get; set; } = null!;
}