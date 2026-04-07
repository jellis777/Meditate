using Meditate.Api.Data;
using Meditate.Api.DTOs.VerseSelection;
using Meditate.Api.Interfaces;
using Meditate.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Meditate.Api.Services;

public class VerseSelectionService : IVerseSelectionService
{
    private readonly AppDbContext _context;

    public VerseSelectionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<VerseSelectionDto?> CreateVerseSelectionAsync(string userId, CreateVerseSelectionDto dto)
    {
        var meditationExists = await ValidateUserMeditationAccessAsync(userId, dto.DailyMeditationId);

        if (!meditationExists)
        {
            return null;
        }

        var verseSelection = new VerseSelection
        {
            DailyMeditationId = dto.DailyMeditationId,
            ReferenceLabel = dto.ReferenceLabel.Trim(),
            VerseTextSnapshot = dto.VerseTextSnapshot,
            Note = dto.Note?.Trim()
        };

        _context.VerseSelections.Add(verseSelection);
        await _context.SaveChangesAsync();

        return MapToDto(verseSelection);
    }

    public async Task<List<VerseSelectionDto>> GetVerseSelectionsByMeditationAsync(
        string userId,
        int dailyMeditationId)
    {
        var meditationExists = await ValidateUserMeditationAccessAsync(userId, dailyMeditationId);

        if (!meditationExists)
        {
            throw new KeyNotFoundException();
        }

        return await _context.VerseSelections
            .AsNoTracking()
            .Where(selection => selection.DailyMeditationId == dailyMeditationId)
            .OrderBy(selection => selection.Id)
            .Select(selection => new VerseSelectionDto
            {
                Id = selection.Id,
                DailyMeditationId = selection.DailyMeditationId,
                ReferenceLabel = selection.ReferenceLabel,
                VerseTextSnapshot = selection.VerseTextSnapshot,
                Note = selection.Note
            })
            .ToListAsync();
    }

    private async Task<bool> ValidateUserMeditationAccessAsync(string userId, int dailyMeditationId)
    {
        var meditationOwnerId = await _context.DailyMeditations
            .AsNoTracking()
            .Where(meditation => meditation.Id == dailyMeditationId)
            .Select(meditation => meditation.UserId)
            .FirstOrDefaultAsync();

        if (meditationOwnerId is null)
        {
            return false;
        }

        if (meditationOwnerId != userId)
        {
            throw new UnauthorizedAccessException();
        }

        return true;
    }

    public async Task<bool> DeleteVerseSelectionAsync(string userId, int id)
    {
        var selection = await _context.VerseSelections
            .FirstOrDefaultAsync(vs => vs.Id == id);

        if (selection is null)
        {
            return false;
        }

        var meditationOwnerId = await _context.DailyMeditations
            .AsNoTracking()
            .Where(m => m.Id == selection.DailyMeditationId)
            .Select(m => m.UserId)
            .FirstOrDefaultAsync();

        if (meditationOwnerId != userId)
        {
            throw new UnauthorizedAccessException();
        }

        _context.VerseSelections.Remove(selection);
        await _context.SaveChangesAsync();

        return true;
    }

    private static VerseSelectionDto MapToDto(VerseSelection verseSelection)
    {
        return new VerseSelectionDto
        {
            Id = verseSelection.Id,
            DailyMeditationId = verseSelection.DailyMeditationId,
            ReferenceLabel = verseSelection.ReferenceLabel,
            VerseTextSnapshot = verseSelection.VerseTextSnapshot,
            Note = verseSelection.Note
        };
    }
}
