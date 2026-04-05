namespace Meditate.Api.Models;

public class ActionItem
{
    public int Id { get; set; }

    public int DailyMeditationId { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }

    public DailyMeditation DailyMeditation { get; set; } = null!;
}