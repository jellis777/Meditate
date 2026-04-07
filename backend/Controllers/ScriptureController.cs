using System.Security.Claims;
using Meditate.Api.DTOs.Scripture;
using Meditate.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meditate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ScriptureController : ControllerBase
{
    private readonly IScriptureService _scriptureService;

    public ScriptureController(IScriptureService scriptureService)
    {
        _scriptureService = scriptureService;
    }

    /// <summary>
    /// Get today's scripture readings for the user's active Bible plan, including passage text.
    /// </summary>
    /// <returns>Today's scripture with passages</returns>
    [HttpGet("today")]
    public async Task<ActionResult<TodayScriptureDto>> GetTodayScripture()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var scripture = await _scriptureService.GetTodayScriptureAsync(userId);

        if (scripture is null)
        {
            return NotFound("No active plan found for this user.");
        }

        return Ok(scripture);
    }
}
