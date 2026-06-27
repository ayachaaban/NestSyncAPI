// ===========================================================================
//  Report DTOs — shape of the data React sends when working with daily reports.
//  Daily reports are submitted by STAFF at the end of each day about each child.
// ===========================================================================

namespace NestSyncAPI.DTOs;

// -----------------------------------------------------------
// CreateReportDto — fields React sends to SUBMIT a new daily report.
// Used by: POST /api/reports  (Staff dashboard → "Send Report" button)
// -----------------------------------------------------------
public class CreateReportDto
{
    public int ChildId { get; set; }                              // which child this report is about
    public string ChildName { get; set; } = string.Empty;         // child's name (for display)
    public string StaffName { get; set; } = string.Empty;         // staff who wrote the report
    public string Mood { get; set; } = string.Empty;              // happy / calm / tired / fussy / energetic
    public string BreakfastPortion { get; set; } = string.Empty;  // full / half / none
    public string LunchPortion { get; set; } = string.Empty;      // full / half / none
    public string SnackPortion { get; set; } = string.Empty;      // full / half / none
    public string Notes { get; set; } = string.Empty;             // free-text comments
    public string Date { get; set; } = string.Empty;              // yyyy-mm-dd

    // ---- Extra fields (Nap, Diapers, Items Needed) ----
    public string? NapFrom { get; set; }
    public string? NapTo { get; set; }
    public string? NapNotes { get; set; }
    public List<DiaperDto>? Diapers { get; set; }
    public List<string>? ItemsNeeded { get; set; }
}

public class DiaperDto
{
    public string Type { get; set; } = "wet";    // wet / soiled / both
    public string Time { get; set; } = string.Empty;
}
