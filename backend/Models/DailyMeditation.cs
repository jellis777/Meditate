namespace Meditate.Api.Models;

public class DailyMeditation
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public DateOnly MeditationDate { get; set; }
    public int? BiblePlanDayId { get; set; }

    public string? CustomSummary { get; set; }
    public string? AiSummary { get; set; }
    public string? AiPrayerSuggestionsJson { get; set; }
    public string? AiActionSuggestionsJson { get; set; }
    public DateTime? AiGeneratedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public BiblePlanDay? BiblePlanDay { get; set; }

    public ICollection<VerseSelection> VerseSelections { get; set; } = new List<VerseSelection>();
    public ICollection<JournalEntry> JournalEntries { get; set; } = new List<JournalEntry>();
    public ICollection<PrayerItem> PrayerItems { get; set; } = new List<PrayerItem>();
    public ICollection<ActionItem> ActionItems { get; set; } = new List<ActionItem>();
}
