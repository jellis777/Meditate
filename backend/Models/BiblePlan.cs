namespace Meditate.Api.Models;

public class BiblePlan
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<BiblePlanDay> Days { get; set; } = new List<BiblePlanDay>();
    public ICollection<UserPlan> UserPlans { get; set; } = new List<UserPlan>();
}
