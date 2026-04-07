namespace Meditate.Api.DTOs.AI;

public class GenerateDayResponseDto
{
    public int DailyMeditationId { get; set; }

    public string Summary { get; set; } = string.Empty;

    public List<string> PrayerSuggestions { get; set; } = new();

    public List<string> ActionSuggestions { get; set; } = new();

    public DateTime? GeneratedAt { get; set; }
}
