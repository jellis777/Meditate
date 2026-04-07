using Meditate.Api.DTOs.Scripture;

namespace Meditate.Api.Interfaces;

public interface IScriptureService
{
    /// <summary>
    /// Get today's scripture readings for the user's active plan, including passage text.
    /// </summary>
    /// <param name="userId">The user's ID</param>
    /// <returns>TodayScriptureDto with plan info and passage text, or null if no active plan</returns>
    Task<TodayScriptureDto?> GetTodayScriptureAsync(string userId);
}
