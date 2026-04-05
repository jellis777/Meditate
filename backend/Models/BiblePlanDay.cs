namespace Meditate.Api.Models;

public class BiblePlanDay
{
    public int Id { get; set; }
    public int BiblePlanId { get; set; }
    public int DayNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Theme { get; set; }

    public BiblePlan BiblePlan { get; set; } = null!;
    public ICollection<BiblePlanDayReading> Readings { get; set; } = new List<BiblePlanDayReading>();
    public ICollection<DailyMeditation> DailyMeditations { get; set; } = new List<DailyMeditation>();
}
