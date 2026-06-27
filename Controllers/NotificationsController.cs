using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NestSyncAPI.Data;
using NestSyncAPI.DTOs;
using NestSyncAPI.Models;

namespace NestSyncAPI.Controllers;

[ApiController]
[Route("api/[controller]")]   // /api/notifications
public class NotificationsController : ControllerBase
{
    private readonly NestSyncDbContext _db;

    public NotificationsController(NestSyncDbContext db)
    {
        _db = db;
    }

    // ========================================================================
    // GET: /api/notifications
    // Returns ALL notifications (newest first).
    // Used by: Admin Dashboard to monitor the whole system.
    // ========================================================================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var notifications = await _db.Notifications
            .OrderByDescending(n => n.Id)   // newest first
            .ToListAsync();

        return Ok(notifications);
    }

    // ========================================================================
    // GET: /api/notifications/user/{userId}
    // Returns notifications for ONE specific user (plus broadcast ones).
    // A "broadcast" notification has UserId == null and goes to everyone.
    //used by: the bell-icon dropdown in the navbar
    //used by parent and staff dashboards to show their own notifications
    // ========================================================================
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        var notifications = await _db.Notifications
            .Where(n => n.UserId == userId || n.UserId == null)   // mine OR broadcast
            .OrderByDescending(n => n.Id)
            .ToListAsync();

        return Ok(notifications);
    }

    // ========================================================================
    // GET: /api/notifications/user/{userId}/unread
    // Returns ONLY unread notifications for one user.
    // Used by: the bell-icon badge count in the navbar.
    // ========================================================================
    [HttpGet("user/{userId}/unread")]
    public async Task<IActionResult> GetUnread(int userId)
    {
        var notifications = await _db.Notifications
            .Where(n => (n.UserId == userId || n.UserId == null) && !n.IsRead)
            .OrderByDescending(n => n.Id)
            .ToListAsync();

        return Ok(notifications);
    }

    // ========================================================================
    // POST: /api/notifications
    // Creates a new notification.
    // Usually called by OTHER endpoints (e.g. after a report is added)
    // but exposing it lets admin/staff send custom announcements too.
    //when otheir controllers want to create a notification, they can call this endpoint
    // ========================================================================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateNotificationDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest(new { message = "Title is required." });

        var notification = new Notification
        {
            UserId = dto.UserId,
            Type = dto.Type,
            Title = dto.Title,
            Message = dto.Message,
            ChildId = dto.ChildId,
            EventId = dto.EventId,
            IsRead = false,                                      // brand new = unread
            Date = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm")
        };

        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync();

        return Created(string.Empty, notification);
    }

    // ========================================================================
    // PUT: /api/notifications/{id}/read
    // Flips IsRead from false → true
    // When user clicks on a notification in the dropdown
    // ========================================================================
    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkRead(int id)
    {
        var notification = await _db.Notifications.FindAsync(id);
        if (notification == null)
            return NotFound(new { message = $"No notification found with id {id}." });

        notification.IsRead = true;
        await _db.SaveChangesAsync();

        return Ok(notification);
    }

    // ========================================================================
    // PUT: /api/notifications/user/{userId}/read-all
    // "Mark all as read" button at the top of the bell dropdown
    // ========================================================================
    [HttpPut("user/{userId}/read-all")]
    public async Task<IActionResult> MarkAllRead(int userId)
    {
        // Find every unread notification for this user (and broadcasts).
        var unread = await _db.Notifications
            .Where(n => (n.UserId == userId || n.UserId == null) && !n.IsRead)
            .ToListAsync();

        // Flip them all to read.
        foreach (var n in unread)
            n.IsRead = true;

        // One SaveChangesAsync() handles all updates together (a single transaction).
        await _db.SaveChangesAsync();

        return Ok(new { message = $"Marked {unread.Count} notifications as read." });
    }

    // ========================================================================
    // DELETE: /api/notifications/{id}
    // used by:Trash/X icon on each notification
    // ========================================================================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var notification = await _db.Notifications.FindAsync(id);
        if (notification == null)
            return NotFound(new { message = $"No notification found with id {id}." });

        _db.Notifications.Remove(notification);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
