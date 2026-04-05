using Meditate.Api.Data;
using Meditate.Api.DTOs.Prayer;
using Meditate.Api.Interfaces;
using Meditate.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Meditate.Api.Services;

public class PrayerService : IPrayerService
{
    private readonly AppDbContext _context;

    public PrayerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PrayerItemDto?> CreatePrayerItemAsync(string userId, CreatePrayerItemDto dto)
    {
        var meditationExists = await ValidateUserMeditationAccessAsync(userId, dto.DailyMeditationId);

        if (!meditationExists)
        {
            return null;
        }

        var prayerItem = new PrayerItem
        {
            DailyMeditationId = dto.DailyMeditationId,
            Text = dto.Text.Trim(),
        };

        _context.PrayerItems.Add(prayerItem);
        await _context.SaveChangesAsync();

        return MapToDto(prayerItem);
    }

    public async Task<List<PrayerItemDto>> GetPrayerItemsByMeditationAsync(
        string userId,
        int dailyMeditationId)
    {
        var meditationExists = await ValidateUserMeditationAccessAsync(userId, dailyMeditationId);

        if (!meditationExists)
        {
            throw new KeyNotFoundException();
        }

        return await _context.PrayerItems
            .AsNoTracking()
            .Where(item => item.DailyMeditationId == dailyMeditationId)
            .OrderBy(item => item.Id)
            .Select(item => new PrayerItemDto
            {
                Id = item.Id,
                DailyMeditationId = item.DailyMeditationId,
                Text = item.Text,
                IsCompleted = item.IsCompleted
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

    private static PrayerItemDto MapToDto(PrayerItem prayerItem)
    {
        return new PrayerItemDto
        {
            Id = prayerItem.Id,
            DailyMeditationId = prayerItem.DailyMeditationId,
            Text = prayerItem.Text,
            IsCompleted = prayerItem.IsCompleted
        };
    }
}
