namespace Meditate.Api.DTOs.Action;

public class ActionItemDto
{
    public int Id { get; set; }

    public int DailyMeditationId { get; set; }

    public string Text { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}
