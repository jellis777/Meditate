namespace Meditate.Api.Interfaces;

public interface IBibleTextService
{
    Task<List<Meditate.Api.DTOs.Scripture.VerseTextDto>> GetPassageVersesAsync(
        string book,
        int startChapter,
        int? startVerse,
        int? endChapter,
        int? endVerse);
}
