// ===========================================================================
//  Menu DTOs — shape of the data React sends when working with the
//  weekly meal menu (Breakfast / Lunch / Snack × Mon-Fri).
// ===========================================================================

namespace NestSyncAPI.DTOs;

// -----------------------------------------------------------
// MenuItemDto — one meal row (Breakfast / Lunch / Snack) with the food
// served each day Mon-Fri.
// Used by: POST /api/menu  and  PUT /api/menu  (bulk replace).
// -----------------------------------------------------------
public class MenuItemDto
{
    public string Meal { get; set; } = string.Empty;   // Breakfast / Lunch / Snack
    public string Time { get; set; } = string.Empty;   // e.g. "9:30 AM"
    public string Mon { get; set; } = string.Empty;    // food served on Monday
    public string Tue { get; set; } = string.Empty;
    public string Wed { get; set; } = string.Empty;
    public string Thu { get; set; } = string.Empty;
    public string Fri { get; set; } = string.Empty;
}
