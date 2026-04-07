using Meditate.Api.Data;
using Meditate.Api.DTOs.Scripture;
using Meditate.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Meditate.Api.Services;

public class ScriptureService : IScriptureService
{
    private readonly AppDbContext _context;
    private readonly IBibleTextService _bibleTextService;
    private readonly ILogger<ScriptureService> _logger;

    public ScriptureService(
        AppDbContext context,
        IBibleTextService bibleTextService,
        ILogger<ScriptureService> logger)
    {
        _context = context;
        _bibleTextService = bibleTextService;
        _logger = logger;
    }

    public async Task<TodayScriptureDto?> GetTodayScriptureAsync(string userId)
    {
        // Load user's active plan with plan structure
        var userPlan = await _context.UserPlans
            .AsNoTracking()
            .Include(plan => plan.BiblePlan)
                .ThenInclude(plan => plan.Days)
                    .ThenInclude(day => day.Readings)
            .FirstOrDefaultAsync(plan => plan.UserId == userId && plan.IsActive);

        if (userPlan is null)
        {
            return null;
        }

        // Calculate current day number based on plan start date and today
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var currentDayNumber = (today.ToDateTime(TimeOnly.MinValue)
            - userPlan.StartDate.ToDateTime(TimeOnly.MinValue)).Days + 1;
        currentDayNumber = Math.Max(1, currentDayNumber);
        currentDayNumber = Math.Min(currentDayNumber, userPlan.BiblePlan.DurationDays);

        // Get the current day's readings
        var currentDay = userPlan.BiblePlan.Days
            .OrderBy(day => day.DayNumber)
            .FirstOrDefault(day => day.DayNumber == currentDayNumber);

        if (currentDay is null)
        {
            return null;
        }

        // Fetch passage text for each reading
        var passages = new List<PassageTextDto>();

        foreach (var reading in currentDay.Readings.OrderBy(r => r.SortOrder))
        {
            var verses = await _bibleTextService.GetPassageVersesAsync(
                reading.Book,
                reading.StartChapter,
                reading.StartVerse,
                reading.EndChapter,
                reading.EndVerse);

            if (verses.Count > 0)
            {
                passages.Add(new PassageTextDto
                {
                    ReferenceLabel = reading.ReferenceLabel,
                    Verses = verses
                });
            }
            else
            {
                _logger.LogWarning("Failed to fetch passage text for {Reference}", reading.ReferenceLabel);
            }
        }

        return new TodayScriptureDto
        {
            BiblePlanName = userPlan.BiblePlan.Name,
            CurrentDayNumber = currentDay.DayNumber,
            Title = currentDay.Title,
            Theme = currentDay.Theme,
            Passages = passages
        };
    }
}
