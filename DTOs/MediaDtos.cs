// ===========================================================================
//  Media DTOs — shape of the data React sends when uploading photos/videos.
//  Used when staff upload photos/videos of children during the day.
// ===========================================================================

namespace NestSyncAPI.DTOs;

// -----------------------------------------------------------
// CreateMediaDto — fields React sends to UPLOAD a new photo/video.
// Used by: POST /api/media  (Staff dashboard → "Upload Photo/Video")
// -----------------------------------------------------------
public class CreateMediaDto
{
    public int ChildId { get; set; }                           // which child is in the media
    public string ChildName { get; set; } = string.Empty;      // child's name (for display)
    public string Type { get; set; } = "photo";                // "photo" or "video"
    public string Url { get; set; } = string.Empty;            // base64 string OR a hosted URL
    public string Caption { get; set; } = string.Empty;        // short description
    public string UploadedBy { get; set; } = string.Empty;     // staff name who uploaded
    public string? Date { get; set; }                          // optional — defaults to today
}
