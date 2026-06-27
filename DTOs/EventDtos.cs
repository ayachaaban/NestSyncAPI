// ===========================================================================
//  Event DTOs — shape of the data React sends when working with calendar events.
//  Events are announcements made by staff/admin (parties, meetings, etc.).
// ===========================================================================

namespace NestSyncAPI.DTOs;

// -----------------------------------------------------------
// CreateEventDto — fields React sends to ADD a new calendar event.
// Used by: POST /api/events  (Staff/Admin → "Add Event" button)
// -----------------------------------------------------------
public class CreateEventDto
{
    public string Title { get; set; } = string.Empty;       // event title
    public string? Description { get; set; }                // optional details
    public string Type { get; set; } = "event";             // event / meeting / health / offday
    public string Date { get; set; } = string.Empty;        // yyyy-mm-dd
    public string? Time { get; set; }                       // optional, e.g. "10:00 AM"
}

// -----------------------------------------------------------
// UpdateEventDto — fields React sends to EDIT an existing event.
// All fields nullable: only the ones provided get updated.
// -----------------------------------------------------------
public class UpdateEventDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Type { get; set; }
    public string? Date { get; set; }
    public string? Time { get; set; }
}
