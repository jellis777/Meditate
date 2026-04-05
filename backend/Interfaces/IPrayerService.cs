using Meditate.Api.DTOs.Prayer;

namespace Meditate.Api.Interfaces;

public interface IPrayerService
{
    Task<PrayerItemDto?> CreatePrayerItemAsync(string userId, CreatePrayerItemDto dto);
    Task<List<PrayerItemDto>> GetPrayerItemsByMeditationAsync(string userId, int dailyMeditationId);
}
