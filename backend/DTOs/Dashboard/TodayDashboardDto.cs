namespace Meditate.Api.DTOs.Dashboard;

public class TodayDashboardDto
{
    public int UserPlanId { get; set; }
    public int BiblePlanId { get; set; }
    public string BiblePlanName { get; set; } = string.Empty;
    public int CurrentDayNumber { get; set; }
    public DateOnly TodayDate { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Theme { get; set; }
    public List<ReadingDto> Readings { get; set; } = new();
    public List<WeekDashboardDto> WeekPreview { get; set; } = new();
}
