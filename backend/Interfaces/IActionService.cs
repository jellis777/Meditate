using Meditate.Api.DTOs.Action;

namespace Meditate.Api.Interfaces;

public interface IActionService
{
    Task<ActionItemDto?> CreateActionItemAsync(string userId, CreateActionItemDto dto);
    Task<List<ActionItemDto>> GetActionItemsByMeditationAsync(string userId, int dailyMeditationId);
}
