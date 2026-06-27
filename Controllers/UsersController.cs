using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NestSyncAPI.Data;
using NestSyncAPI.DTOs;
using NestSyncAPI.Models;

namespace NestSyncAPI.Controllers;

[ApiController]
[Route("api/[controller]")]   // /api/users
public class UsersController : ControllerBase
{
    private readonly NestSyncDbContext _db;

    public UsersController(NestSyncDbContext db)
    {
        _db = db;
    }

    // ========================================================================
    // GET: /api/users
    // Returns ALL users (parents + staff). Used by Admin Dashboard.
    // ========================================================================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _db.Users.ToListAsync();
        return Ok(users);
    }

    // ========================================================================
    // GET: /api/users/{id}
    // Returns ONE user by Id.
    // ========================================================================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null)
            return NotFound(new { message = $"No user found with id {id}." });
        return Ok(user);
    }

    // ========================================================================
    // POST: /api/users
    // Admin creates a new staff or parent (without a child for staff).
    // ========================================================================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(new { message = "Email and password are required." });

        var existing = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (existing != null)
            return Conflict(new { message = "Email already registered." });

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Password = dto.Password,
            Role = dto.Role,
            Group = dto.Group
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = user.Id }, user);
    }

    // ========================================================================
    // PUT: /api/users/{id}
    // Admin edits a user. Only fields React sends get updated.
    // ========================================================================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null)
            return NotFound(new { message = $"No user found with id {id}." });

        user.Name = dto.Name ?? user.Name;
        user.Email = dto.Email ?? user.Email;
        if (!string.IsNullOrWhiteSpace(dto.Password)) user.Password = dto.Password;
        user.Role = dto.Role ?? user.Role;
        user.Group = dto.Group ?? user.Group;

        await _db.SaveChangesAsync();
        return Ok(user);
    }

    // ========================================================================
    // DELETE: /api/users/{id}
    // Admin removes a user. Also removes their children (if a parent).
    // ========================================================================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null)
            return NotFound(new { message = $"No user found with id {id}." });

        // If parent → also remove their children
        if (user.Role == "parent")
        {
            var children = await _db.Children.Where(c => c.ParentId == id).ToListAsync();
            _db.Children.RemoveRange(children);
        }

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
