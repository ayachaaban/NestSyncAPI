using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NestSyncAPI.Data;
using NestSyncAPI.DTOs;
using NestSyncAPI.Models;

namespace NestSyncAPI.Controllers;

[ApiController]
[Route("api/[controller]")]   // /api/menu
public class MenuController : ControllerBase
{
    private readonly NestSyncDbContext _db;

    public MenuController(NestSyncDbContext db)
    {
        _db = db;
    }

    // ========================================================================
    // GET: /api/menu
    // Returns the WHOLE weekly menu (all meals, in order).
    // ========================================================================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _db.MenuItems
            .OrderBy(m => m.Id)        // keep them in the order they were added
            .ToListAsync();

        return Ok(items);
    }

    // ========================================================================
    // PUT: /api/menu
    // Replaces the ENTIRE menu with the new one React sent.
    // React sends an array of menu items — we wipe the old ones and insert new.
    // ========================================================================
    [HttpPut]
    public async Task<IActionResult> ReplaceAll([FromBody] List<MenuItemDto> dtos)
    {
        // ---------- STEP 1: Delete every existing menu item ----------
        var existing = await _db.MenuItems.ToListAsync();
        _db.MenuItems.RemoveRange(existing);

        // ---------- STEP 2: Insert the new ones ----------
        var newItems = dtos.Select(d => new MenuItem
        {
            Meal = d.Meal,
            Time = d.Time,
            Mon = d.Mon,
            Tue = d.Tue,
            Wed = d.Wed,
            Thu = d.Thu,
            Fri = d.Fri
        }).ToList();

        _db.MenuItems.AddRange(newItems);

        // ---------- STEP 3: Save (both deletes and inserts run together) ----------
        await _db.SaveChangesAsync();

        return Ok(newItems);
    }

    // ========================================================================
    // PUT: /api/menu/{id}
    // Updates ONE menu item (e.g. change Wednesday's lunch).
    // ========================================================================
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOne(int id, [FromBody] MenuItemDto dto)
    {
        var item = await _db.MenuItems.FindAsync(id);
        if (item == null)
            return NotFound(new { message = $"No menu item found with id {id}." });

        item.Meal = dto.Meal;
        item.Time = dto.Time;
        item.Mon = dto.Mon;
        item.Tue = dto.Tue;
        item.Wed = dto.Wed;
        item.Thu = dto.Thu;
        item.Fri = dto.Fri;

        await _db.SaveChangesAsync();
        return Ok(item);
    }

    // ========================================================================
    // POST: /api/menu
    // Adds a new menu item (e.g. extending the menu with another meal).
    // ========================================================================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MenuItemDto dto)
    {
        var item = new MenuItem
        {
            Meal = dto.Meal,
            Time = dto.Time,
            Mon = dto.Mon,
            Tue = dto.Tue,
            Wed = dto.Wed,
            Thu = dto.Thu,
            Fri = dto.Fri
        };

        _db.MenuItems.Add(item);
        await _db.SaveChangesAsync();

        return Created(string.Empty, item);
    }

    // ========================================================================
    // DELETE: /api/menu/{id}
    // Removes one menu item.
    // ========================================================================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.MenuItems.FindAsync(id);
        if (item == null)
            return NotFound(new { message = $"No menu item found with id {id}." });

        _db.MenuItems.Remove(item);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
