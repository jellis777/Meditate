using System.ComponentModel.DataAnnotations;

namespace Meditate.Api.DTOs.AI;

public class GenerateDayRequestDto
{
    [Required]
    public int DailyMeditationId { get; set; }
}
