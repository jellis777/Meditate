namespace Meditate.Api.DTOs.Dashboard;

public class WeekDashboardDto
{
    public int DayNumber { get; set; }
    public DateOnly PlanDate { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Theme { get; set; }
    public List<ReadingDto> Readings { get; set; } = new();
}
