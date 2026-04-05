using System.ComponentModel.DataAnnotations;

namespace Meditate.Api.DTOs.Prayer;

public class CreatePrayerItemDto
{
    [Required]
    public int DailyMeditationId { get; set; }

    [Required]
    [MinLength(1)]
    public string Text { get; set; } = string.Empty;

}
