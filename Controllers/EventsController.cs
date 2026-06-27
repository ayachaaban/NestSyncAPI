using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NestSyncAPI.Data;
using NestSyncAPI.DTOs;
using NestSyncAPI.Models;

namespace NestSyncAPI.Controllers;

[ApiController]
[Route("api/[controller]")]   // /api/events
public class EventsController : ControllerBase
{
    private readonly NestSyncDbContext _db;

    public EventsController(NestSyncDbContext db)
    {
        _db = db;
    }

    // ========================================================================
    // GET: /api/events
    // Returns ALL calendar events, sorted by date.
    // ========================================================================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var events = await _db.CalendarEvents
            .OrderBy(e => e.Date)        // earliest first
            .ToListAsync();

        return Ok(events);
    }

    // ========================================================================
    // GET: /api/events/{id}
    // Returns ONE event by Id.
    // ========================================================================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var ev = await _db.CalendarEvents.FindAsync(id);
        if (ev == null)
            return NotFound(new { message = $"No event found with id {id}." });

        return Ok(ev);
    }

    // ========================================================================
    // GET: /api/events/upcoming
    // Returns only events from today onward (used for the upcoming-events widget).
    // ========================================================================
    [HttpGet("upcoming")]
    public async Task<IActionResult> GetUpcoming()
    {
        // Format today as yyyy-mm-dd so it matches the way Date is stored.
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");

        var events = await _db.CalendarEvents
            .Where(e => string.Compare(e.Date, today) >= 0)   // Date >= today
            .OrderBy(e => e.Date)
            .ToListAsync();

        return Ok(events);
    }

    // ========================================================================
    // POST: /api/events
    // Staff/Admin creates a new calendar event.
    // ========================================================================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEventDto dto)
    {
        // ---------- Basic validation ----------
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest(new { message = "Title is required." });
        if (string.IsNullOrWhiteSpace(dto.Date))
            return BadRequest(new { message = "Date is required." });

        // ---------- Build the model from the DTO ----------
        var ev = new CalendarEvent
        {
            Title = dto.Title,
            Description = dto.Description,
            Type = dto.Type,
            Date = dto.Date,
            Time = dto.Time
        };

        // ---------- Save ----------
        _db.CalendarEvents.Add(ev);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = ev.Id }, ev);
    }

    // ========================================================================
    // PUT: /api/events/{id}
    // Updates an existing event. Only fields React sent get changed.
    // ========================================================================
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEventDto dto)
    {
        var ev = await _db.CalendarEvents.FindAsync(id);
        if (ev == null)
            return NotFound(new { message = $"No event found with id {id}." });

        // Update only the fields React actually sent. "??" = keep old if new is null.
        ev.Title = dto.Title ?? ev.Title;
        ev.Description = dto.Description ?? ev.Description;
        ev.Type = dto.Type ?? ev.Type;
        ev.Date = dto.Date ?? ev.Date;
        ev.Time = dto.Time ?? ev.Time;

        await _db.SaveChangesAsync();
        return Ok(ev);
    }

    // ========================================================================
    // DELETE: /api/events/{id}
    // Removes a calendar event.
    // ========================================================================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ev = await _db.CalendarEvents.FindAsync(id);
        if (ev == null)
            return NotFound(new { message = $"No event found with id {id}." });

        _db.CalendarEvents.Remove(ev);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
