using Meditate.Api.DTOs.Scripture;
using Meditate.Api.Interfaces;

namespace Meditate.Api.Services;

/// <summary>
/// Service to fetch Bible passage text from an external API or data source.
/// </summary>
public class BibleTextService : IBibleTextService
{
    private readonly ILogger<BibleTextService> _logger;

    public BibleTextService(ILogger<BibleTextService> logger)
    {
        _logger = logger;
    }

    public async Task<List<VerseTextDto>> GetPassageVersesAsync(
        string book,
        int startChapter,
        int? startVerse,
        int? endChapter,
        int? endVerse)
    {
        try
        {
            // Provider-specific Bible lookup will live here when you wire a real API.
            // For now this returns mock text so /api/scripture/today works end-to-end.
            // TODO: Add Bible API settings (base URL, API key) in configuration.
            // TODO: Replace mock text with an HTTP call to your Bible provider.

            var mockVerses = BuildMockVerses(
                book,
                startChapter,
                startVerse,
                endChapter,
                endVerse);

            return await Task.FromResult(mockVerses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching passage text for {Book} {Chapter}:{Verse}", book, startChapter, startVerse);
            return new List<VerseTextDto>();
        }
    }

    private static List<VerseTextDto> BuildMockVerses(
        string book,
        int startChapter,
        int? startVerse,
        int? endChapter,
        int? endVerse)
    {
        var firstVerse = startVerse ?? 1;
        var lastVerse = endVerse ?? firstVerse + 2;

        if (endChapter.HasValue && endChapter.Value != startChapter)
        {
            lastVerse = 3;
        }

        var verses = new List<VerseTextDto>();

        for (var verseNumber = firstVerse; verseNumber <= lastVerse; verseNumber++)
        {
            verses.Add(new VerseTextDto
            {
                VerseNumber = verseNumber,
                ReferenceLabel = $"{book} {startChapter}:{verseNumber}",
                Text = $"Mock passage text for {book} {startChapter}:{verseNumber}"
            });
        }

        return verses;
    }
}
