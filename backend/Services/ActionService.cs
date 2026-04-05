using Meditate.Api.Data;
using Meditate.Api.DTOs.Action;
using Meditate.Api.Interfaces;
using Meditate.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Meditate.Api.Services;

public class ActionService : IActionService
{
    private readonly AppDbContext _context;

    public ActionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ActionItemDto?> CreateActionItemAsync(string userId, CreateActionItemDto dto)
    {
        var meditationExists = await ValidateUserMeditationAccessAsync(userId, dto.DailyMeditationId);

        if (!meditationExists)
        {
            return null;
        }

        var actionItem = new ActionItem
        {
            DailyMeditationId = dto.DailyMeditationId,
            Text = dto.Text.Trim(),
        };

        _context.ActionItems.Add(actionItem);
        await _context.SaveChangesAsync();

        return MapToDto(actionItem);
    }

    public async Task<List<ActionItemDto>> GetActionItemsByMeditationAsync(
        string userId,
        int dailyMeditationId)
    {
        var meditationExists = await ValidateUserMeditationAccessAsync(userId, dailyMeditationId);

        if (!meditationExists)
        {
            throw new KeyNotFoundException();
        }

        return await _context.ActionItems
            .AsNoTracking()
            .Where(item => item.DailyMeditationId == dailyMeditationId)
            .OrderBy(item => item.Id)
            .Select(item => new ActionItemDto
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

    private static ActionItemDto MapToDto(ActionItem actionItem)
    {
        return new ActionItemDto
        {
            Id = actionItem.Id,
            DailyMeditationId = actionItem.DailyMeditationId,
            Text = actionItem.Text,
            IsCompleted = actionItem.IsCompleted
        };
    }
}
