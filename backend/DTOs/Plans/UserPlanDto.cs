namespace Meditate.Api.DTOs.Plans;

public class UserPlanDto
{
    public int Id { get; set; }
    public int BiblePlanId { get; set; }
    public string BiblePlanName { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public bool IsActive { get; set; }
}