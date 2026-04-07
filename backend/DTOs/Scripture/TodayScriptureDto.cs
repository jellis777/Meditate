namespace Meditate.Api.DTOs.Scripture;

public class TodayScriptureDto
{
    public string BiblePlanName { get; set; } = string.Empty;
    public int CurrentDayNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Theme { get; set; }
    public List<PassageTextDto> Passages { get; set; } = new();
}
