using Meditate.Api.DTOs.AI;

namespace Meditate.Api.Interfaces;

public interface IAiService
{
    Task<GenerateDayResponseDto?> GenerateDayAsync(string userId, GenerateDayRequestDto dto);
}
