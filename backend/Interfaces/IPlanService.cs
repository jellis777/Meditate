using Meditate.Api.DTOs.Plans;

namespace Meditate.Api.Interfaces;

public interface IPlanService
{
    Task<IEnumerable<BiblePlanDto>> GetAvailablePlansAsync();
    Task<UserPlanDto?> GetCurrentUserPlanAsync(string userId);
    Task<UserPlanDto> AssignPlanToUserAsync(string userId, AssignPlanDto dto);
}