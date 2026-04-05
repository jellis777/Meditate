using Meditate.Api.DTOs.Dashboard;

namespace Meditate.Api.Interfaces;

public interface IDashboardService
{
    Task<TodayDashboardDto?> GetTodayDashboardAsync(string userId);
}
