// ===========================================================================
//  Chat DTOs — shape of the data React sends when working with group chat.
// ===========================================================================

namespace NestSyncAPI.DTOs;

// -----------------------------------------------------------
// CreateChatMessageDto — fields React sends to POST a new chat message.
// Used by: POST /api/chat/{group}
// Note: GroupName comes from the URL ({group}), NOT from the body.
// -----------------------------------------------------------
public class CreateChatMessageDto
{
    public string SenderName { get; set; } = string.Empty;   // who sent it
    public string SenderRole { get; set; } = string.Empty;   // parent / staff / admin
    public string Text { get; set; } = string.Empty;         // the actual message
}
