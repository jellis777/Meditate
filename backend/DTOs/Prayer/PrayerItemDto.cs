namespace Meditate.Api.DTOs.Prayer;

public class PrayerItemDto
{
    public int Id { get; set; }

    public int DailyMeditationId { get; set; }

    public string Text { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}
