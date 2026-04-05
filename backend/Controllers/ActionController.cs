using System.Security.Claims;
using Meditate.Api.DTOs.Action;
using Meditate.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meditate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/actions")]
public class ActionController : ControllerBase
{
    private readonly IActionService _actionService;

    public ActionController(IActionService actionService)
    {
        _actionService = actionService;
    }

    [HttpPost]
    public async Task<ActionResult<ActionItemDto>> CreateActionItem([FromBody] CreateActionItemDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var actionItem = await _actionService.CreateActionItemAsync(userId, dto);

            if (actionItem is null)
            {
                return NotFound("Daily meditation not found.");
            }

            return CreatedAtAction(
                nameof(GetActionItemsByMeditation),
                new { dailyMeditationId = actionItem.DailyMeditationId },
                actionItem);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpGet("by-meditation/{dailyMeditationId:int}")]
    public async Task<ActionResult<List<ActionItemDto>>> GetActionItemsByMeditation(
        int dailyMeditationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var actionItems = await _actionService.GetActionItemsByMeditationAsync(
                userId,
                dailyMeditationId);

            return Ok(actionItems);
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Daily meditation not found.");
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
