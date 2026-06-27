using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NestSyncAPI.Data;
using NestSyncAPI.DTOs;
using NestSyncAPI.Models;

namespace NestSyncAPI.Controllers;

[ApiController]
[Route("api/[controller]")]   // /api/schedule
public class ScheduleController : ControllerBase
{
    private readonly NestSyncDbContext _db;

    public ScheduleController(NestSyncDbContext db)
    {
        _db = db;
    }

    // ========================================================================
    // GET: /api/schedule
    // Returns the WHOLE weekly schedule (all time slots, in order).
    // ========================================================================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var slots = await _db.ScheduleSlots
            .OrderBy(s => s.Id)        // keep them in the order they were added
            .ToListAsync();

        return Ok(slots);
    }

    // ========================================================================
    // PUT: /api/schedule
    // Replaces the ENTIRE schedule with the new one React sent.
    // React sends an array of slots — we wipe the old ones and insert the new.
    // This matches how the app saves the schedule as a whole.
    // ========================================================================
    [HttpPut]
    public async Task<IActionResult> ReplaceAll([FromBody] List<ScheduleSlotDto> dtos)
    {
        // ---------- STEP 1: Delete every existing slot ----------
        var existing = await _db.ScheduleSlots.ToListAsync();
        _db.ScheduleSlots.RemoveRange(existing);   // mark them all for deletion

        // ---------- STEP 2: Insert the new ones ----------
        var newSlots = dtos.Select(d => new ScheduleSlot
        {
            Time = d.Time,
            Mon = d.Mon,
            Tue = d.Tue,
            Wed = d.Wed,
            Thu = d.Thu,
            Fri = d.Fri
        }).ToList();

        _db.ScheduleSlots.AddRange(newSlots);

        // ---------- STEP 3: Save (both deletes and inserts run together) ----------
        await _db.SaveChangesAsync();

        return Ok(newSlots);
    }

    // ========================================================================
    // PUT: /api/schedule/{id}
    // Updates ONE time slot (e.g. change just Monday's activity for 9:00-9:30).
    // ========================================================================
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOne(int id, [FromBody] ScheduleSlotDto dto)
    {
        var slot = await _db.ScheduleSlots.FindAsync(id);
        if (slot == null)
            return NotFound(new { message = $"No schedule slot found with id {id}." });

        slot.Time = dto.Time;
        slot.Mon = dto.Mon;
        slot.Tue = dto.Tue;
        slot.Wed = dto.Wed;
        slot.Thu = dto.Thu;
        slot.Fri = dto.Fri;

        await _db.SaveChangesAsync();
        return Ok(slot);
    }

    // ========================================================================
    // POST: /api/schedule
    // Adds a new time slot (e.g. extending the schedule).
    // ========================================================================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ScheduleSlotDto dto)
    {
        var slot = new ScheduleSlot
        {
            Time = dto.Time,
            Mon = dto.Mon,
            Tue = dto.Tue,
            Wed = dto.Wed,
            Thu = dto.Thu,
            Fri = dto.Fri
        };

        _db.ScheduleSlots.Add(slot);
        await _db.SaveChangesAsync();

        return Created(string.Empty, slot);
    }

    // ========================================================================
    // DELETE: /api/schedule/{id}
    // Removes one time slot.
    // ========================================================================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var slot = await _db.ScheduleSlots.FindAsync(id);
        if (slot == null)
            return NotFound(new { message = $"No schedule slot found with id {id}." });

        _db.ScheduleSlots.Remove(slot);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
