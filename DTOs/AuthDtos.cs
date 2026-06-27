// ===========================================================================
//  WHAT IS A DTO?
//  ---------------------------------------------------------------------------
//  DTO = "Data Transfer Object".
//  It's a simple C# class that defines the SHAPE of data sent between
//  React (frontend) and the API (backend).
//
//  WHY USE A DTO INSTEAD OF THE MODEL DIRECTLY?
//  - SECURITY: We don't expose dangerous fields like Id or Role.
//             (Without a DTO, a hacker could send "role": "admin" and
//              make themselves an admin.)
//  - CLEAN INPUT: Only the fields the form actually needs — nothing extra.
//  - SEPARATION: Models describe the DATABASE; DTOs describe the API REQUEST.
//
//  WHAT GOES IN THE DTOs FOLDER?
//  One class per "kind of request". For example:
//     SignupDto  → fields the Signup form sends
//     LoginDto   → fields the Login form sends
//     ResetPasswordDto → fields the Forgot-password modal sends
//
//  THE FLOW:
//     React form  →  JSON  →  [DTO]  →  Controller  →  [Model]  →  Database
// ===========================================================================

namespace NestSyncAPI.DTOs;

// -----------------------------------------------------------
// SignupDto — fields the Signup PAGE sends from React.
// Combines fields from TWO models (User + Child) into ONE form.
// -----------------------------------------------------------
public class SignupDto
{
    // ---- Fields that fill the User model ----
    public string Name { get; set; } = string.Empty;       // parent's name
    public string Email { get; set; } = string.Empty;      // login email
    public string Password { get; set; } = string.Empty;   // login password
    public string Role { get; set; } = "parent";           // always "parent" from signup form

    // ---- Fields that fill the Child model (nullable because they're optional) ----
    public string? ChildName { get; set; }
    public string? ChildDob { get; set; }                  // date of birth (yyyy-mm-dd)
    public string? ChildGender { get; set; }               // "male" or "female"
    public int? ChildAge { get; set; }
    public int? ChildAgeMonths { get; set; }
    public string? ChildLevel { get; set; }                // Preschool / KG1 / KG2
    public string? ChildGroup { get; set; }                // Bumble Bees / Honey Bees / Busy Bees
    public string? ChildTeacher { get; set; }
    public string? ChildAvatar { get; set; }               // base64 photo
    public string? ChildAllergies { get; set; }
    public string? ChildBloodType { get; set; }
}

// -----------------------------------------------------------
// LoginDto — fields the Login PAGE sends from React.
// Only 2 fields — no need for anything else.
// -----------------------------------------------------------
public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

// -----------------------------------------------------------
// ResetPasswordDto — fields the "Forgot password?" modal sends.
// Email = whose account, NewPassword = what to change it to.
// -----------------------------------------------------------
public class ResetPasswordDto
{
    public string Email { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
