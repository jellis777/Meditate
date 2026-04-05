using System.Linq.Expressions;
using Meditate.Api.Data;
using Meditate.Api.DTOs.Journal;
using Meditate.Api.Interfaces;
using Meditate.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Meditate.Api.Services;

public class JournalService : IJournalService
{
    private readonly AppDbContext _context;

    public JournalService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<JournalEntryDto?> CreateJournalEntryAsync(string userId, CreateJournalEntryDto dto)
    {
        var ownsMeditation = await UserOwnsMeditationAsync(userId, dto.DailyMeditationId);

        if (!ownsMeditation)
        {
            return null;
        }

        var journalEntry = new JournalEntry
        {
            DailyMeditationId = dto.DailyMeditationId,
            Content = dto.Content.Trim()
        };

        _context.JournalEntries.Add(journalEntry);
        await _context.SaveChangesAsync();

        return MapToDto(journalEntry);
    }

    public async Task<List<JournalEntryDto>> GetJournalEntriesByMeditationAsync(
        string userId,
        int dailyMeditationId)
    {
        var ownsMeditation = await UserOwnsMeditationAsync(userId, dailyMeditationId);

        if (!ownsMeditation)
        {
            throw new UnauthorizedAccessException();
        }

        return await _context.JournalEntries
            .AsNoTracking()
            .Where(entry => entry.DailyMeditationId == dailyMeditationId)
            .OrderByDescending(entry => entry.CreatedAt)
            .Select(entry => new JournalEntryDto
            {
                Id = entry.Id,
                DailyMeditationId = entry.DailyMeditationId,
                Content = entry.Content,
                CreatedAt = entry.CreatedAt,
                UpdatedAt = entry.UpdatedAt
            })
            .ToListAsync();
    }

    private async Task<bool> UserOwnsMeditationAsync(string userId, int dailyMeditationId)
    {
        return await _context.DailyMeditations
            .AsNoTracking()
            .AnyAsync(meditation =>
                meditation.Id == dailyMeditationId &&
                meditation.UserId == userId);
    }

    private static JournalEntryDto MapToDto(JournalEntry journalEntry)
    {
        return new JournalEntryDto
        {
            Id = journalEntry.Id,
            DailyMeditationId = journalEntry.DailyMeditationId,
            Content = journalEntry.Content,
            CreatedAt = journalEntry.CreatedAt,
            UpdatedAt = journalEntry.UpdatedAt
        };
    }
}
