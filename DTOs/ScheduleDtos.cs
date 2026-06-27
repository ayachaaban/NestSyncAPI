// ===========================================================================
//  Schedule DTOs — shape of the data React sends when working with the
//  weekly schedule (time slots Mon-Fri).
// ===========================================================================

namespace NestSyncAPI.DTOs;

// -----------------------------------------------------------
// ScheduleSlotDto — one row of the weekly timetable.
// Used by: POST /api/schedule  and  PUT /api/schedule  (bulk replace).
// -----------------------------------------------------------
public class ScheduleSlotDto
{
    public string Time { get; set; } = string.Empty;   // e.g. "7:30 - 8:00"
    public string Mon { get; set; } = string.Empty;    // activity for Monday
    public string Tue { get; set; } = string.Empty;
    public string Wed { get; set; } = string.Empty;
    public string Thu { get; set; } = string.Empty;
    public string Fri { get; set; } = string.Empty;
}
