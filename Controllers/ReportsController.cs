using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NestSyncAPI.Data;
using NestSyncAPI.DTOs;
using NestSyncAPI.Models;

namespace NestSyncAPI.Controllers;

[ApiController]
[Route("api/[controller]")]   // /api/reports
public class ReportsController : ControllerBase
{
    private readonly NestSyncDbContext _db;

    // Constructor — .NET injects the DbContext automatically.
    public ReportsController(NestSyncDbContext db)
    {
        _db = db;
    }

    // ========================================================================
    // GET: /api/reports
    // Returns ALL daily reports (newest first).
    // Used by: Admin Dashboard to monitor all reports across the school.
    // ========================================================================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // OrderByDescending = sort newest report first.
        var reports = await _db.DailyReports
            .OrderByDescending(r => r.Id)
            .ToListAsync();

        return Ok(reports);
    }

    // ========================================================================
    // GET: /api/reports/{id}
    // Returns ONE report by Id.
    // ========================================================================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var report = await _db.DailyReports.FindAsync(id);
        if (report == null)
            return NotFound(new { message = $"No report found with id {id}." });

        return Ok(report);
    }

    // ========================================================================
    // GET: /api/reports/child/{childId}
    // Returns ALL reports for one specific child.
    // Used by: Parent Dashboard → "My Child's Reports" section.
    // ========================================================================
    [HttpGet("child/{childId}")]
    public async Task<IActionResult> GetByChild(int childId)
    {
        var reports = await _db.DailyReports
            .Where(r => r.ChildId == childId)
            .OrderByDescending(r => r.Id)
            .ToListAsync();

        return Ok(reports);
    }

    // ========================================================================
    // POST: /api/reports
    // Staff submits a new daily report.
    // ========================================================================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReportDto dto)
    {
        // ---------- STEP 1: Make sure the child actually exists ----------
        var child = await _db.Children.FindAsync(dto.ChildId);
        if (child == null)
            return BadRequest(new { message = $"Child with id {dto.ChildId} does not exist." });

        // ---------- STEP 2: Build the DailyReport from the DTO ----------
        // Diapers + ItemsNeeded are LISTS so we serialize them to JSON strings
        // (so they fit in a regular text column in SQL Server).
        var report = new DailyReport
        {
            ChildId = dto.ChildId,
            ChildName = dto.ChildName,
            StaffName = dto.StaffName,
            Mood = dto.Mood,
            BreakfastPortion = dto.BreakfastPortion,
            LunchPortion = dto.LunchPortion,
            SnackPortion = dto.SnackPortion,
            Notes = dto.Notes,
            Date = string.IsNullOrWhiteSpace(dto.Date)
                ? DateTime.UtcNow.ToString("yyyy-MM-dd")
                : dto.Date,
            NapFrom = dto.NapFrom,
            NapTo = dto.NapTo,
            NapNotes = dto.NapNotes,
            DiapersJson = dto.Diapers != null && dto.Diapers.Count > 0
                ? JsonSerializer.Serialize(dto.Diapers) : null,
            ItemsNeededJson = dto.ItemsNeeded != null && dto.ItemsNeeded.Count > 0
                ? JsonSerializer.Serialize(dto.ItemsNeeded) : null
        };

        // ---------- STEP 3: Save to DB ----------
        _db.DailyReports.Add(report);
        await _db.SaveChangesAsync();

        // 201 Created + Location header → GET /api/reports/{newId}
        return CreatedAtAction(nameof(GetOne), new { id = report.Id }, report);
    }

    // ========================================================================
    // DELETE: /api/reports/{id}
    // Removes a daily report (admin-only in practice).
    // ========================================================================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var report = await _db.DailyReports.FindAsync(id);
        if (report == null)
            return NotFound(new { message = $"No report found with id {id}." });

        _db.DailyReports.Remove(report);
        await _db.SaveChangesAsync();

        return NoContent();   // 204 = success, no body
    }
}
