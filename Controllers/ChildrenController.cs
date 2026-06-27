using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NestSyncAPI.Data;
using NestSyncAPI.DTOs;
using NestSyncAPI.Models;

namespace NestSyncAPI.Controllers;

[ApiController]
[Route("api/[controller]")]   // /api/children   (lowercase of "Children"Controller)
public class ChildrenController : ControllerBase
{
    private readonly NestSyncDbContext _db;

    // Constructor — .NET injects the DbContext via Dependency Injection
    public ChildrenController(NestSyncDbContext db)
    {
        _db = db;
    }

    // ========================================================================
    // GET: /api/children
    // Returns the list of ALL children in the database.
    // Used by: Admin Dashboard to see every registered child.
    // ========================================================================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // ToListAsync() = SELECT * FROM Children
        var children = await _db.Children.ToListAsync();
        return Ok(children);
    }

    // ========================================================================
    // GET: /api/children/{id}
    // Returns ONE child by their Id.
    // The {id} in the route is captured into the "id" parameter automatically.
    // ========================================================================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(int id)
    {
        // FindAsync = SELECT * FROM Children WHERE Id = @id  (uses primary key)
        var child = await _db.Children.FindAsync(id);

        // If no row matched → 404 Not Found
        if (child == null)
            return NotFound(new { message = $"No child found with id {id}." });

        return Ok(child);
    }

    // ========================================================================
    // GET: /api/children/parent/{parentId}
    // Returns ALL children belonging to a specific parent.
    // Used by: Parent Dashboard to show only THIS parent's kids.
    // ========================================================================
    [HttpGet("parent/{parentId}")]
    public async Task<IActionResult> GetByParent(int parentId)
    {
        // Where(...) + ToListAsync() = SELECT * FROM Children WHERE ParentId = @parentId
        var children = await _db.Children
            .Where(c => c.ParentId == parentId)
            .ToListAsync();

        return Ok(children);
    }

    // ========================================================================
    // POST: /api/children
    // Creates a NEW child in the database.
    // React sends the data as JSON → .NET converts it to a CreateChildDto.
    // ========================================================================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateChildDto dto)
    {
        // ---------- STEP 1: Basic validation ----------
        // Make sure the parent actually exists before linking a child to them.
        var parent = await _db.Users.FindAsync(dto.ParentId);
        if (parent == null)
            return BadRequest(new { message = $"Parent with id {dto.ParentId} does not exist." });

        // ---------- STEP 2: Build the Child model from the DTO ----------
        var child = new Child
        {
            ParentId = dto.ParentId,
            Name = dto.Name,
            Dob = dto.Dob,
            Gender = dto.Gender,
            Age = dto.Age,
            AgeMonths = dto.AgeMonths,
            Level = dto.Level,
            Group = dto.Group,
            Teacher = dto.Teacher,
            Avatar = dto.Avatar,
            Allergies = dto.Allergies,
            BloodType = dto.BloodType
        };

        // ---------- STEP 3: Save to DB ----------
        _db.Children.Add(child);              // mark to insert
        await _db.SaveChangesAsync();         // run INSERT INTO Children…

        // ---------- STEP 4: Return the new child (now has DB-generated Id) ----------
        // 201 Created + a Location header pointing to GET /api/children/{newId}
        return CreatedAtAction(nameof(GetOne), new { id = child.Id }, child);
    }

    // ========================================================================
    // PUT: /api/children/{id}
    // Updates an existing child's info.
    // All DTO fields are optional — only the ones that aren't null get updated.
    // ========================================================================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateChildDto dto)
    {
        // ---------- STEP 1: Find the child ----------
        var child = await _db.Children.FindAsync(id);
        if (child == null)
            return NotFound(new { message = $"No child found with id {id}." });

        // ---------- STEP 2: Update only the fields React sent ----------
        // The "??" means: "use the DTO value, but if it's null, keep the existing value".
        child.Name = dto.Name ?? child.Name;
        child.Dob = dto.Dob ?? child.Dob;
        child.Gender = dto.Gender ?? child.Gender;
        child.Age = dto.Age ?? child.Age;
        child.AgeMonths = dto.AgeMonths ?? child.AgeMonths;
        child.Level = dto.Level ?? child.Level;
        child.Group = dto.Group ?? child.Group;
        child.Teacher = dto.Teacher ?? child.Teacher;
        child.Avatar = dto.Avatar ?? child.Avatar;
        child.Allergies = dto.Allergies ?? child.Allergies;
        child.BloodType = dto.BloodType ?? child.BloodType;

        // ---------- STEP 3: Save ----------
        // EF auto-tracks the changes; no need to call _db.Children.Update(child).
        await _db.SaveChangesAsync();

        return Ok(child);
    }

    // ========================================================================
    // DELETE: /api/children/{id}
    // Removes a child from the database.
    // ========================================================================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        // ---------- STEP 1: Find the child ----------
        var child = await _db.Children.FindAsync(id);
        if (child == null)
            return NotFound(new { message = $"No child found with id {id}." });

        // ---------- STEP 2: Remove and save ----------
        _db.Children.Remove(child);           // mark to delete
        await _db.SaveChangesAsync();         // run DELETE FROM Children WHERE Id = @id

        // 204 No Content = "I did it, nothing to send back"
        return NoContent();
    }
}
