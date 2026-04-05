using System.Security.Claims;
using Meditate.Api.DTOs.Meditation;
using Meditate.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meditate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class MeditationController : ControllerBase
{
    private readonly IMeditationService _meditationService;

    public MeditationController(IMeditationService meditationService)
    {
        _meditationService = meditationService;
    }

    [HttpGet("today")]
    public async Task<ActionResult<TodayMeditationDto>> GetTodayMeditation()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var meditation = await _meditationService.GetOrCreateTodayMeditationAsync(userId);

        return Ok(meditation);
    }
}
