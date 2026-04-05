using Meditate.Api.DTOs.VerseSelection;

namespace Meditate.Api.Interfaces;

public interface IVerseSelectionService
{
    Task<VerseSelectionDto?> CreateVerseSelectionAsync(string userId, CreateVerseSelectionDto dto);
    Task<List<VerseSelectionDto>> GetVerseSelectionsByMeditationAsync(string userId, int dailyMeditationId);
}
