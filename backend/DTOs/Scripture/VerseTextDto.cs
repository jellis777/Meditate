namespace Meditate.Api.DTOs.Scripture;

public class VerseTextDto
{
    public int VerseNumber { get; set; }
    public string ReferenceLabel { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}