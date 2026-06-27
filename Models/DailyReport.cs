namespace NestSyncAPI.Models;

public class DailyReport
{
    public int Id { get; set; }
    public int ChildId { get; set; }
    public string ChildName { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string Mood { get; set; } = string.Empty;
    public string BreakfastPortion { get; set; } = string.Empty;
    public string LunchPortion { get; set; } = string.Empty;
    public string SnackPortion { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;

    // ---- Extra fields (Nap, Diapers, Items Needed) ----
    public string? NapFrom { get; set; }            // e.g. "10:00"
    public string? NapTo { get; set; }              // e.g. "11:30"
    public string? NapNotes { get; set; }
    public string? DiapersJson { get; set; }        // JSON list: [{"type":"wet","time":"10:00"}, ...]
    public string? ItemsNeededJson { get; set; }    // JSON list: ["Diapers", "Milk"]
}
