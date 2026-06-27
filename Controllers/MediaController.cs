using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NestSyncAPI.Data;
using NestSyncAPI.DTOs;
using NestSyncAPI.Models;

namespace NestSyncAPI.Controllers;

[ApiController]
[Route("api/[controller]")]   // /api/media
public class MediaController : ControllerBase
{
    private readonly NestSyncDbContext _db;

    public MediaController(NestSyncDbContext db)
    {
        _db = db;
    }

    // ========================================================================
    // GET: /api/media
    // Returns ALL media uploads (newest first).
    // ========================================================================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var media = await _db.MediaUploads
            .OrderByDescending(m => m.Id)
            .ToListAsync();

        return Ok(media);
    }

    // ========================================================================
    // GET: /api/media/{id}
    // Returns ONE media by Id.
    // ========================================================================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var media = await _db.MediaUploads.FindAsync(id);
        if (media == null)
            return NotFound(new { message = $"No media found with id {id}." });

        return Ok(media);
    }

    // ========================================================================
    // GET: /api/media/child/{childId}
    // Returns ALL media uploads for one specific child.
    // Used by: Parent Dashboard → "Photos & Videos" section.
    // ========================================================================
    [HttpGet("child/{childId}")]
    public async Task<IActionResult> GetByChild(int childId)
    {
        var media = await _db.MediaUploads
            .Where(m => m.ChildId == childId)
            .OrderByDescending(m => m.Id)
            .ToListAsync();

        return Ok(media);
    }

    // ========================================================================
    // POST: /api/media
    // Staff uploads a new photo/video.
    // ========================================================================
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMediaDto dto)
    {
        // ---------- STEP 1: Make sure the child exists ----------
        var child = await _db.Children.FindAsync(dto.ChildId);
        if (child == null)
            return BadRequest(new { message = $"Child with id {dto.ChildId} does not exist." });

        // ---------- STEP 2: Make sure URL was provided ----------
        if (string.IsNullOrWhiteSpace(dto.Url))
            return BadRequest(new { message = "Media URL or file data is required." });

        // ---------- STEP 3: Build the model ----------
        var media = new MediaUpload
        {
            ChildId = dto.ChildId,
            ChildName = dto.ChildName,
            Type = dto.Type,
            Url = dto.Url,
            Caption = dto.Caption,
            UploadedBy = dto.UploadedBy,
            // If no date sent, use today.
            Date = string.IsNullOrWhiteSpace(dto.Date)
                ? DateTime.UtcNow.ToString("yyyy-MM-dd")
                : dto.Date
        };

        // ---------- STEP 4: Save ----------
        _db.MediaUploads.Add(media);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = media.Id }, media);
    }

    // ========================================================================
    // DELETE: /api/media/{id}
    // Removes a media upload.
    // ========================================================================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var media = await _db.MediaUploads.FindAsync(id);
        if (media == null)
            return NotFound(new { message = $"No media found with id {id}." });

        _db.MediaUploads.Remove(media);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
