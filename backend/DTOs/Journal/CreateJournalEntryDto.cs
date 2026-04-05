using System.ComponentModel.DataAnnotations;

namespace Meditate.Api.DTOs.Journal;

public class CreateJournalEntryDto
{
    [Required]
    public int DailyMeditationId { get; set; }

    [Required]
    [MinLength(1)]
    public string Content { get; set; } = string.Empty;
}
