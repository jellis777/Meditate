namespace Meditate.Api.DTOs.Meditation;

public class TodayMeditationDto
{
    public int Id { get; set; }
    public DateOnly MeditationDate { get; set; }
    public int? BiblePlanDayId { get; set; }
    public string? PlanDayTitle { get; set; }
    public string? PlanDayTheme { get; set; }
    public string? CustomSummary { get; set; }
    public string? AiSummary { get; set; }
    public List<string> PrayerSuggestions { get; set; } = new();
    public List<string> ActionSuggestions { get; set; } = new();
    public DateTime? AiGeneratedAt { get; set; }
}
