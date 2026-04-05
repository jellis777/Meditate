using System.Linq.Expressions;
using System.Security.Claims;
using Meditate.Api.DTOs.Journal;
using Meditate.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meditate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class JournalController : ControllerBase
{
    private readonly IJournalService _journalService;

    public JournalController(IJournalService journalService)
    {
        _journalService = journalService;
    }

    [HttpPost]
    public async Task<ActionResult<JournalEntryDto>> CreateJournalEntry([FromBody] CreateJournalEntryDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var journalEntry = await _journalService.CreateJournalEntryAsync(userId, dto);

        if (journalEntry is null)
        {
            return NotFound("Daily meditation not found for this user.");
        }

        return CreatedAtAction(nameof(GetJournalEntriesByMeditation),
            new { dailyMeditationId = journalEntry.DailyMeditationId },
            journalEntry
        );
    }

    [HttpGet("by-meditation/{dailyMeditationId:int}")]
    public async Task<ActionResult<List<JournalEntryDto>>> GetJournalEntriesByMeditation(int dailyMeditationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var journalEntries = await _journalService.GetJournalEntriesByMeditationAsync(
                userId,
                dailyMeditationId);

            return Ok(journalEntries);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
