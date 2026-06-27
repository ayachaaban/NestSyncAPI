namespace NestSyncAPI.Models;

public class MenuItem
{
    public int Id { get; set; }
    public string Meal { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public string Mon { get; set; } = string.Empty;
    public string Tue { get; set; } = string.Empty;
    public string Wed { get; set; } = string.Empty;
    public string Thu { get; set; } = string.Empty;
    public string Fri { get; set; } = string.Empty;
}
