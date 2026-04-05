using System.Security.Claims;
using Meditate.Api.DTOs.Prayer;
using Meditate.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meditate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/prayers")]
public class PrayerController : ControllerBase
{
    private readonly IPrayerService _prayerService;

    public PrayerController(IPrayerService prayerService)
    {
        _prayerService = prayerService;
    }

    [HttpPost]
    public async Task<ActionResult<PrayerItemDto>> CreatePrayerItem([FromBody] CreatePrayerItemDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var prayerItem = await _prayerService.CreatePrayerItemAsync(userId, dto);

            if (prayerItem is null)
            {
                return NotFound("Daily meditation not found.");
            }

            return CreatedAtAction(
                nameof(GetPrayerItemsByMeditation),
                new { dailyMeditationId = prayerItem.DailyMeditationId },
                prayerItem);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpGet("by-meditation/{dailyMeditationId:int}")]
    public async Task<ActionResult<List<PrayerItemDto>>> GetPrayerItemsByMeditation(
        int dailyMeditationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var prayerItems = await _prayerService.GetPrayerItemsByMeditationAsync(
                userId,
                dailyMeditationId);

            return Ok(prayerItems);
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
