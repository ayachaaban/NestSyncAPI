// ===========================================================================
//  Notification DTOs — shape of the data React sends when working with
//  bell-icon notifications (new reports, events, media, etc.).
// ===========================================================================

namespace NestSyncAPI.DTOs;

// -----------------------------------------------------------
// CreateNotificationDto — fields React sends to CREATE a new notification.
// Used by: POST /api/notifications
// -----------------------------------------------------------
public class CreateNotificationDto
{
    public int? UserId { get; set; }                          // which user it's for (null = broadcast to all)
    public string Type { get; set; } = string.Empty;          // report / announcement / media / reminder
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? ChildId { get; set; }                         // optional: which child it's about
    public int? EventId { get; set; }                         // optional: which event it relates to
}
