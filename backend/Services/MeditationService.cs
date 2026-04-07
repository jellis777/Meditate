using System.Text.Json;
using Meditate.Api.Data;
using Meditate.Api.DTOs.Meditation;
using Meditate.Api.Interfaces;
using Meditate.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Meditate.Api.Services;

public class MeditationService : IMeditationService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly AppDbContext _context;

    public MeditationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TodayMeditationDto> GetOrCreateTodayMeditationAsync(string userId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var existingMeditation = await _context.DailyMeditations
            .AsNoTracking()
            .Include(meditation => meditation.BiblePlanDay)
            .FirstOrDefaultAsync(meditation =>
                meditation.UserId == userId &&
                meditation.MeditationDate == today);

        if (existingMeditation is not null)
        {
            return MapToDto(existingMeditation);
        }

        var biblePlanDayId = await GetCurrentBiblePlanDayIdAsync(userId, today);

        var meditation = new DailyMeditation
        {
            UserId = userId,
            MeditationDate = today,
            BiblePlanDayId = biblePlanDayId
        };

        _context.DailyMeditations.Add(meditation);
        await _context.SaveChangesAsync();

        var createdMeditation = await _context.DailyMeditations
            .AsNoTracking()
            .Include(item => item.BiblePlanDay)
            .FirstAsync(item => item.Id == meditation.Id);

        return MapToDto(createdMeditation);
    }

    private async Task<int?> GetCurrentBiblePlanDayIdAsync(string userId, DateOnly today)
    {
        var activeUserPlan = await _context.UserPlans
            .AsNoTracking()
            .Include(userPlan => userPlan.BiblePlan)
                .ThenInclude(plan => plan.Days)
            .FirstOrDefaultAsync(userPlan => userPlan.UserId == userId && userPlan.IsActive);

        if (activeUserPlan is null)
        {
            return null;
        }

        var currentDayNumber = (today.ToDateTime(TimeOnly.MinValue)
            - activeUserPlan.StartDate.ToDateTime(TimeOnly.MinValue)).Days + 1;

        currentDayNumber = Math.Max(1, currentDayNumber);
        currentDayNumber = Math.Min(currentDayNumber, activeUserPlan.BiblePlan.DurationDays);

        return activeUserPlan.BiblePlan.Days
            .OrderBy(day => day.DayNumber)
            .FirstOrDefault(day => day.DayNumber == currentDayNumber)
            ?.Id;
    }

    private static TodayMeditationDto MapToDto(DailyMeditation meditation)
    {
        return new TodayMeditationDto
        {
            Id = meditation.Id,
            MeditationDate = meditation.MeditationDate,
            BiblePlanDayId = meditation.BiblePlanDayId,
            PlanDayTitle = meditation.BiblePlanDay?.Title,
            PlanDayTheme = meditation.BiblePlanDay?.Theme,
            CustomSummary = meditation.CustomSummary,
            AiSummary = meditation.AiSummary,
            PrayerSuggestions = DeserializeStringList(meditation.AiPrayerSuggestionsJson),
            ActionSuggestions = DeserializeStringList(meditation.AiActionSuggestionsJson),
            AiGeneratedAt = meditation.AiGeneratedAt
        };
    }

    private static List<string> DeserializeStringList(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<string>();
        }

        return JsonSerializer.Deserialize<List<string>>(json, JsonOptions) ?? new List<string>();
    }
}
