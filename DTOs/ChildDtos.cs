// ===========================================================================
//  Child DTOs — shape of the data React sends when working with Children.
//  Reminder: a DTO is a "form template" — it lists only the fields the API
//  needs to receive from React (no Id, no DB-only fields).
// ===========================================================================

namespace NestSyncAPI.DTOs;

// -----------------------------------------------------------
// CreateChildDto — fields React sends to ADD a new child.
// Used by: POST /api/children
// -----------------------------------------------------------
public class CreateChildDto
{
    public int ParentId { get; set; }                       // which parent this child belongs to
    public string Name { get; set; } = string.Empty;        // child's name
    public string Dob { get; set; } = string.Empty;         // date of birth (yyyy-mm-dd)
    public string Gender { get; set; } = string.Empty;      // "male" or "female"
    public int Age { get; set; }
    public int AgeMonths { get; set; }
    public string Level { get; set; } = string.Empty;       // Preschool / KG1 / KG2
    public string Group { get; set; } = string.Empty;       // Bumble Bees / Honey Bees / Busy Bees
    public string Teacher { get; set; } = "Not yet assigned";
    public string? Avatar { get; set; }                     // base64 photo (optional)
    public string Allergies { get; set; } = "None";
    public string BloodType { get; set; } = string.Empty;
}

// -----------------------------------------------------------
// UpdateChildDto — fields React sends to EDIT an existing child.
// Used by: PUT /api/children/{id}
// All fields nullable: only the ones you send will get updated.
// -----------------------------------------------------------
public class UpdateChildDto
{
    public string? Name { get; set; }
    public string? Dob { get; set; }
    public string? Gender { get; set; }
    public int? Age { get; set; }
    public int? AgeMonths { get; set; }
    public string? Level { get; set; }
    public string? Group { get; set; }
    public string? Teacher { get; set; }
    public string? Avatar { get; set; }
    public string? Allergies { get; set; }
    public string? BloodType { get; set; }
}
