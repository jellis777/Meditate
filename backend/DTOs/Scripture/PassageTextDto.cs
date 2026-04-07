namespace Meditate.Api.DTOs.Scripture;

public class PassageTextDto
{
    public string ReferenceLabel { get; set; } = string.Empty;
    public List<VerseTextDto> Verses { get; set; } = new();
}
