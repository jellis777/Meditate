using System.ComponentModel.DataAnnotations;

namespace Meditate.Api.DTOs.VerseSelection;

public class CreateVerseSelectionDto
{
    [Required]
    public int DailyMeditationId { get; set; }

    [Required]
    [MinLength(2)]
    public string ReferenceLabel { get; set; } = string.Empty;

    public string? VerseTextSnapshot { get; set; }

    public string? Note { get; set; }
}
