using Meditate.Api.Data;
using Meditate.Api.DTOs.Plans;
using Meditate.Api.Interfaces;
using Meditate.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Meditate.Api.Services;

public class PlanService : IPlanService
{
    private readonly AppDbContext _context;

    public PlanService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BiblePlanDto>> GetAvailablePlansAsync()
    {
        return await _context.BiblePlans
            .Where(plan => plan.IsActive)
            .OrderBy(plan => plan.Name)
            .Select(plan => new BiblePlanDto
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                IsActive = plan.IsActive
            })
            .ToListAsync();
    }

    public async Task<UserPlanDto?> GetCurrentUserPlanAsync(string userId)
    {
        return await _context.UserPlans
            .Where(userPlan => userPlan.UserId == userId && userPlan.IsActive)
            .Select(userPlan => new UserPlanDto
            {
                Id = userPlan.Id,
                BiblePlanId = userPlan.BiblePlanId,
                BiblePlanName = userPlan.BiblePlan.Name,
                StartDate = userPlan.StartDate,
                IsActive = userPlan.IsActive
            })
            .FirstOrDefaultAsync();
    }

    public async Task<UserPlanDto> AssignPlanToUserAsync(string userId, AssignPlanDto dto)
    {
        var biblePlan = await _context.BiblePlans
            .FirstOrDefaultAsync(plan => plan.Id == dto.BiblePlanId && plan.IsActive);

        if (biblePlan is null)
        {
            throw new InvalidOperationException("The selected Bible plan was not found.");
        }

        var activePlans = await _context.UserPlans
            .Where(userPlan => userPlan.UserId == userId && userPlan.IsActive)
            .ToListAsync();

        foreach (var activePlan in activePlans)
        {
            activePlan.IsActive = false;
        }

        var userPlan = new UserPlan
        {
            UserId = userId,
            BiblePlanId = dto.BiblePlanId,
            StartDate = dto.StartDate,
            IsActive = true
        };

        _context.UserPlans.Add(userPlan);
        await _context.SaveChangesAsync();

        return new UserPlanDto
        {
            Id = userPlan.Id,
            BiblePlanId = userPlan.BiblePlanId,
            BiblePlanName = biblePlan.Name,
            StartDate = userPlan.StartDate,
            IsActive = userPlan.IsActive
        };
    }
}