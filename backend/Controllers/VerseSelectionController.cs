using System.Security.Claims;
using Meditate.Api.DTOs.VerseSelection;
using Meditate.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meditate.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/verses")]
public class VerseSelectionController : ControllerBase
{
    private readonly IVerseSelectionService _verseSelectionService;

    public VerseSelectionController(IVerseSelectionService verseSelectionService)
    {
        _verseSelectionService = verseSelectionService;
    }

    [HttpPost]
    public async Task<ActionResult<VerseSelectionDto>> CreateVerseSelection(
        [FromBody] CreateVerseSelectionDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var verseSelection = await _verseSelectionService.CreateVerseSelectionAsync(userId, dto);

            if (verseSelection is null)
            {
                return NotFound("Daily meditation not found.");
            }

            return CreatedAtAction(
                nameof(GetVerseSelectionsByMeditation),
                new { dailyMeditationId = verseSelection.DailyMeditationId },
                verseSelection);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpGet("by-meditation/{dailyMeditationId:int}")]
    public async Task<ActionResult<List<VerseSelectionDto>>> GetVerseSelectionsByMeditation(
        int dailyMeditationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var verseSelections =
                await _verseSelectionService.GetVerseSelectionsByMeditationAsync(
                    userId,
                    dailyMeditationId);

            if (verseSelections is null)
            {
                return NotFound("Daily meditation not found.");
            }

            return Ok(verseSelections);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteVerseSelection(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var deleted = await _verseSelectionService.DeleteVerseSelectionAsync(userId, id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
