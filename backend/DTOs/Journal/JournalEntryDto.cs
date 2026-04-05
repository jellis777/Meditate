namespace Meditate.Api.DTOs.Journal;

public class JournalEntryDto
{
    public int Id { get; set; }
    public int DailyMeditationId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
