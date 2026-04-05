namespace Meditate.Api.Models;

public class UserPlan
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int BiblePlanId { get; set; }
    public DateOnly StartDate { get; set; }
    public bool IsActive { get; set; } = true;

    public ApplicationUser User { get; set; } = null!;
    public BiblePlan BiblePlan { get; set; } = null!;
}
