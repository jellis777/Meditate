using Meditate.Api.DTOs.Journal;

namespace Meditate.Api.Interfaces;

public interface IJournalService
{
    Task<JournalEntryDto?> CreateJournalEntryAsync(string userId, CreateJournalEntryDto dto);
    Task<List<JournalEntryDto>> GetJournalEntriesByMeditationAsync(string userId, int dailyMeditationId);
}
