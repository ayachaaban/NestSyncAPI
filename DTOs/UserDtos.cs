// ===========================================================================
//  User DTOs — used by the Admin dashboard to manage staff/parents.
// ===========================================================================

namespace NestSyncAPI.DTOs;

// Used by POST /api/users — admin creates a staff or parent account
public class CreateUserDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "staff";          // "parent" / "staff" / "admin"
    public string? Group { get; set; }                   // only for staff
}

// Used by PUT /api/users/{id} — admin edits a user
public class UpdateUserDto
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? Role { get; set; }
    public string? Group { get; set; }
}
