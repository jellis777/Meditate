using Meditate.Api.Data;
using Meditate.Api.DTOs.Dashboard;
using Meditate.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Meditate.Api.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TodayDashboardDto?> GetTodayDashboardAsync(string userId)
    {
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

        // Clamp min to 1 and max to plan duration. 
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var currentDayNumber = (today.ToDateTime(TimeOnly.MinValue)
            - userPlan.StartDate.ToDateTime(TimeOnly.MinValue)).Days + 1;
        currentDayNumber = Math.Max(1, currentDayNumber);
        currentDayNumber = Math.Min(currentDayNumber, userPlan.BiblePlan.DurationDays);

        var currentDay = userPlan.BiblePlan.Days
            .OrderBy(day => day.DayNumber)
            .FirstOrDefault(day => day.DayNumber == currentDayNumber);

        if (currentDay is null)
        {
            return null;
        }

        return new TodayDashboardDto
        {
            UserPlanId = userPlan.Id,
            BiblePlanId = userPlan.BiblePlanId,
            BiblePlanName = userPlan.BiblePlan.Name,
            CurrentDayNumber = currentDay.DayNumber,
            TodayDate = today,
            Title = currentDay.Title,
            Theme = currentDay.Theme,
            Readings = MapReadings(currentDay.Readings),
            WeekPreview = BuildWeekPreview(userPlan.StartDate, currentDay.DayNumber, userPlan.BiblePlan.Days)
        };
    }

    private static List<WeekDashboardDto> BuildWeekPreview(
        DateOnly startDate,
        int currentDayNumber,
        IEnumerable<Models.BiblePlanDay> planDays)
    {
        return planDays
            .Where(day => day.DayNumber >= currentDayNumber)
            .OrderBy(day => day.DayNumber)
            .Take(7)
            .Select(day => new WeekDashboardDto
            {
                DayNumber = day.DayNumber,
                PlanDate = startDate.AddDays(day.DayNumber - 1),
                Title = day.Title,
                Theme = day.Theme,
                Readings = MapReadings(day.Readings)
            })
            .ToList();
    }

    private static List<ReadingDto> MapReadings(IEnumerable<Models.BiblePlanDayReading> readings)
    {
        return readings
            .OrderBy(reading => reading.SortOrder)
            .Select(reading => new ReadingDto
            {
                Book = reading.Book,
                StartChapter = reading.StartChapter,
                StartVerse = reading.StartVerse,
                EndChapter = reading.EndChapter,
                EndVerse = reading.EndVerse,
                ReferenceLabel = reading.ReferenceLabel
            })
            .ToList();
    }
}
