using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NestSyncAPI.Data;
using NestSyncAPI.DTOs;
using NestSyncAPI.Models;

namespace NestSyncAPI.Controllers;

[ApiController] //tells .NET "this class is an API controller"
[Route("api/[controller]")] // [controller] is a placeholder that will be replaced with "auth"
//api/auth(because the class is named AuthController)
public class AuthController : ControllerBase
{
    private readonly NestSyncDbContext _db;

    public AuthController(NestSyncDbContext db)//in constructor, we ask .NET to give us
    //  an instance of NestSyncDbContext (which is our database connection)
    {
        _db = db;
    }

    // POST: /api/auth/signup
    // This endpoint runs when React sends a POST request to /api/auth/signup
    [HttpPost("signup")] // Tells .NET: only accept POST requests at "signup" route
    // async = method runs without blocking; Task<IActionResult> = returns an API response (any status code).
    // [FromBody] = take the JSON React sent in the request body and convert it into a SignupDto object called "dto".
    public async Task<IActionResult> Signup([FromBody] SignupDto dto)
    {
        // ---------- STEP 1: Validate the input ----------
        // IsNullOrWhiteSpace = true if the string is null, empty, or only spaces.
        // If email OR password is missing, stop and return 400 Bad Request with an error message.
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(new { message = "Email and password are required." });

        // ---------- STEP 2: Check if email is already taken ----------
        // _db.Users = the Users table in the database.
        // FirstOrDefaultAsync = find the FIRST row matching the condition, or return null if none found.
        // u => u.Email == dto.Email  →  SQL: WHERE Email = 'whatever the user typed'
        // await = wait for the database to answer before continuing.
        var existing = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        // If we found someone with the same email → reject with 409 Conflict.
        if (existing != null)
            return Conflict(new { message = "Email already registered." });

        // ---------- STEP 3: Build a new User object from the data React sent ----------
        // "new User { ... }" creates a new User in memory (NOT in the database yet).
        // We copy each field from the DTO into the User model.
        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Password = dto.Password, // (for now plain text — can be hashed later for security)
            Role = dto.Role
        };

        // ---------- STEP 4: Save the User to the database ----------
        _db.Users.Add(user);              // Mark the user to be inserted (still not saved!)
        await _db.SaveChangesAsync();     // Actually run INSERT INTO Users in SQL. After this, user.Id is auto-filled by the DB.

        // ---------- STEP 5: If the role is "parent", also create a Child linked to this parent ----------
        Child? child = null; // Start with no child (the "?" means this variable is allowed to be null).
        // Only create a child if BOTH conditions are true:
        //   - role is "parent"
        //   - child's name is not empty
        if (dto.Role == "parent" && !string.IsNullOrWhiteSpace(dto.ChildName))
        {
            // Build a Child object using info from the DTO.
            // "??" is the null-coalescing operator: "use this value, but if it's null, use the fallback".
            // Example: dto.ChildDob ?? string.Empty → if ChildDob is null, use "" instead.
            child = new Child
            {
                ParentId = user.Id,            // FOREIGN KEY: links this child to the parent we just saved.
                Name = dto.ChildName,
                Dob = dto.ChildDob ?? string.Empty,
                Gender = dto.ChildGender ?? string.Empty,
                Age = dto.ChildAge ?? 0,
                AgeMonths = dto.ChildAgeMonths ?? 0,
                Level = dto.ChildLevel ?? string.Empty,
                Group = dto.ChildGroup ?? string.Empty,
                Teacher = dto.ChildTeacher ?? "Not yet assigned",
                Avatar = dto.ChildAvatar,
                Allergies = dto.ChildAllergies ?? "None",
                BloodType = dto.ChildBloodType ?? string.Empty
            };
            _db.Children.Add(child);          // Mark the child to be inserted.
            await _db.SaveChangesAsync();     // Actually run INSERT INTO Children in SQL.
        }

        // ---------- STEP 6: Send the response back to React ----------
        // Ok(...) = HTTP 200 OK + JSON body.
        // We send back the new user's info so React can immediately log them in
        // (no need to call /login right after).
        return Ok(new
        {
            id = user.Id,         // database-generated ID
            name = user.Name,
            email = user.Email,
            role = user.Role,
            child                 // include the child object too (or null if not a parent)
        });
    }

    // POST: /api/auth/login
    // This endpoint runs when React sends a POST request to /api/auth/login
    [HttpPost("login")] // Tells .NET: only accept POST requests at "login" route
    // [FromBody] LoginDto dto = React sends JSON { email, password }, .NET turns it into a LoginDto object.
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        // ---------- STEP 1: Find a user where BOTH email AND password match ----------
        // _db.Users = the Users table.
        // FirstOrDefaultAsync = return the first matching row, or null if none found.
        // u => u.Email == dto.Email && u.Password == dto.Password
        //      →  SQL: WHERE Email = 'x' AND Password = 'y'
        // "&&" = AND (both conditions must be true).
        var user = await _db.Users.FirstOrDefaultAsync(
            u => u.Email == dto.Email && u.Password == dto.Password);

        // ---------- STEP 2: If no match → wrong credentials ----------
        // Unauthorized(...) = HTTP 401 → tells React "your email or password is wrong".
        if (user == null)
            return Unauthorized(new { message = "Invalid email or password." });

        // ---------- STEP 3: Fetch the user's children (only useful if role == parent) ----------
        // _db.Children = the Children table.
        // Where(c => c.ParentId == user.Id) →  SQL: WHERE ParentId = (the logged-in user's Id)
        // ToListAsync() = return all matching rows as a List.
        // If this user is staff/admin, this list will simply be empty.
        var children = await _db.Children
            .Where(c => c.ParentId == user.Id)
            .ToListAsync();

        // ---------- STEP 4: Send back the user info + their children ----------
        // React will save this in useState and use it for the dashboard.
        return Ok(new
        {
            id = user.Id,
            name = user.Name,
            email = user.Email,
            role = user.Role,       // tells React which dashboard to show (parent/staff/admin)
            group = user.Group,     // only filled for staff (Bumble Bees / Honey Bees / Busy Bees)
            children                // list of children (empty for staff/admin)
        });
    }

    // POST: /api/auth/reset-password
    // This endpoint runs when React sends a POST request to /api/auth/reset-password
    // (called from the "Forgot password?" modal on the Login page).
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        // ---------- STEP 1: Find the user by email ----------
        // We look up the account by email only (no password check here — they forgot it).
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

        // ---------- STEP 2: If no account exists with that email → 404 ----------
        // NotFound(...) = HTTP 404 → tells React "no account with that email".
        if (user == null)
            return NotFound(new { message = "No account found with that email." });

        // ---------- STEP 3: Overwrite the password with the new one ----------
        // We just change the property on the C# object.
        // EF Core automatically TRACKS this change — we DON'T need _db.Users.Update(user).
        user.Password = dto.NewPassword;

        // ---------- STEP 4: Save the change to the database ----------
        // SaveChangesAsync() runs: UPDATE Users SET Password = 'new' WHERE Id = user.Id
        await _db.SaveChangesAsync();

        // ---------- STEP 5: Tell React the reset succeeded ----------
        return Ok(new { message = "Password updated successfully." });
    }
}
