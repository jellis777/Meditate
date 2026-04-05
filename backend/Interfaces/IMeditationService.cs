using Meditate.Api.DTOs.Meditation;

namespace Meditate.Api.Interfaces;

public interface IMeditationService
{
    Task<TodayMeditationDto> GetOrCreateTodayMeditationAsync(string userId);
}
