namespace NestSyncAPI.Models;

public class CalendarEvent
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Type { get; set; } = "event";
    public string Date { get; set; } = string.Empty;
    public string? Time { get; set; }
}
