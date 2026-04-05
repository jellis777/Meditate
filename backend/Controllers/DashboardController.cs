using System.Security.Claims;
using Meditate.Api.DTOs.Dashboard;
using Meditate.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meditate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("today")]
    public async Task<ActionResult<TodayDashboardDto>> GetTodayDashboard()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var dashboard = await _dashboardService.GetTodayDashboardAsync(userId);

        if (dashboard is null)
        {
            return NotFound("No active plan found for this user.");
        }

        return Ok(dashboard);
    }
}
