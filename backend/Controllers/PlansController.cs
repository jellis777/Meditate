using System.Security.Claims;
using Meditate.Api.DTOs.Plans;
using Meditate.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meditate.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlansController : ControllerBase
{
    private readonly IPlanService _planService;

    public PlansController(IPlanService planService)
    {
        _planService = planService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BiblePlanDto>>> GetPlans()
    {
        var plans = await _planService.GetAvailablePlansAsync();
        return Ok(plans);
    }

    [Authorize]
    [HttpGet("current")]
    public async Task<ActionResult<UserPlanDto>> GetCurrentPlan()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var currentPlan = await _planService.GetCurrentUserPlanAsync(userId);

        if (currentPlan is null)
        {
            return NotFound("No active plan found for this user.");
        }

        return Ok(currentPlan);
    }

    [Authorize]
    [HttpPost("assign")]
    public async Task<ActionResult<UserPlanDto>> AssignPlan([FromBody] AssignPlanDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var userPlan = await _planService.AssignPlanToUserAsync(userId, dto);
            return Ok(userPlan);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}