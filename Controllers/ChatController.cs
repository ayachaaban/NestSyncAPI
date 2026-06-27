using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NestSyncAPI.Data;
using NestSyncAPI.DTOs;
using NestSyncAPI.Models;

namespace NestSyncAPI.Controllers;

[ApiController]
[Route("api/[controller]")]   // /api/chat
public class ChatController : ControllerBase
{
    private readonly NestSyncDbContext _db;

    public ChatController(NestSyncDbContext db)
    {
        _db = db;
    }

    // ========================================================================
    // GET: /api/chat/{group}
    // Returns ALL messages for ONE group ("Bumble Bees", "Honey Bees", "Busy Bees").
    // The {group} part is captured into the "group" parameter automatically.
    // Sorted by Id (so oldest message first — typical chat order).
    // ========================================================================
    [HttpGet("{group}")]
    public async Task<IActionResult> GetByGroup(string group)
    {
        var messages = await _db.ChatMessages
            .Where(m => m.GroupName == group)
            .OrderBy(m => m.Id)        // oldest first (chat order)
            .ToListAsync();

        return Ok(messages);
    }

    // ========================================================================
    // POST: /api/chat/{group}
    // Sends a new message to ONE group.
    // ========================================================================
    [HttpPost("{group}")]
    public async Task<IActionResult> Send(string group, [FromBody] CreateChatMessageDto dto)
    {
        // ---------- Basic validation ----------
        if (string.IsNullOrWhiteSpace(dto.Text))
            return BadRequest(new { message = "Message text is required." });

        // ---------- Build the ChatMessage from the DTO ----------
        // GroupName comes from the URL, NOT from the body — that's why we
        // pass the "group" parameter from the route into the new message.
        var message = new ChatMessage
        {
            GroupName = group,
            SenderName = dto.SenderName,
            SenderRole = dto.SenderRole,
            Text = dto.Text,
            Date = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            Time = DateTime.UtcNow.ToString("hh:mm tt")   // 12-hour with AM/PM
        };

        // ---------- Save to DB ----------
        _db.ChatMessages.Add(message);
        await _db.SaveChangesAsync();

        // 201 Created + the saved message (now has Id, Date, Time)
        return Created(string.Empty, message);
    }

    // ========================================================================
    // DELETE: /api/chat/{id}
    // Removes a message (admin-only in practice).
    // ========================================================================
    [HttpDelete("{id:int}")]   // ":int" forces this route to only match numbers
    public async Task<IActionResult> Delete(int id)
    {
        var message = await _db.ChatMessages.FindAsync(id);
        if (message == null)
            return NotFound(new { message = $"No message found with id {id}." });

        _db.ChatMessages.Remove(message);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
