using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheatreAds.Api.Data;
using TheatreAds.Api.DTOs;
using TheatreAds.Api.Entities;
using TheatreAds.Api.Services;

namespace TheatreAds.Api.Controllers;

[ApiController]
[Route("api/admin/movie-posters")]
[Authorize(Roles = "SuperAdmin,Admin,Staff")]
public class AdminMoviePostersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ActivityLogService _logs;
    private readonly IWebHostEnvironment _env;

    private static readonly string[] AllowedImageExt = { ".jpg", ".jpeg", ".png", ".webp" };

    public AdminMoviePostersController(AppDbContext db, ActivityLogService logs, IWebHostEnvironment env)
    {
        _db = db;
        _logs = logs;
        _env = env;
    }

    [HttpGet]
    public async Task<ActionResult<List<MoviePosterDto>>> GetAll([FromQuery] string? search, [FromQuery] bool? isActive)
    {
        var query = _db.MoviePosters.AsNoTracking().AsQueryable();

        if (isActive.HasValue)
            query = query.Where(p => p.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.Title.ToLower().Contains(term) ||
                (p.Language != null && p.Language.ToLower().Contains(term)) ||
                (p.Genre != null && p.Genre.ToLower().Contains(term)));
        }

        var items = await query
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.ReleaseDate)
            .ThenByDescending(p => p.Id)
            .Select(p => MapToDto(p))
            .ToListAsync();

        return Ok(items);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    public async Task<ActionResult<MoviePosterDto>> Create([FromBody] UpsertMoviePosterRequest request)
    {
        var poster = new MoviePoster
        {
            Title = request.Title.Trim(),
            ReleaseDate = request.ReleaseDate.Date,
            Language = request.Language?.Trim(),
            Genre = request.Genre?.Trim(),
            Description = request.Description?.Trim(),
            PosterUrl = string.IsNullOrWhiteSpace(request.PosterUrl) ? null : request.PosterUrl.Trim(),
            IsActive = request.IsActive,
            DisplayOrder = request.DisplayOrder,
            CreatedAt = DateTime.UtcNow
        };

        _db.MoviePosters.Add(poster);
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Create", "MoviePoster", poster.Id.ToString(), $"Added movie poster {poster.Title} (Release {poster.ReleaseDate:yyyy-MM-dd})");

        return Ok(MapToDto(poster));
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<MoviePosterDto>> Update(int id, [FromBody] UpsertMoviePosterRequest request)
    {
        var poster = await _db.MoviePosters.FindAsync(id);
        if (poster == null) return NotFound();

        poster.Title = request.Title.Trim();
        poster.ReleaseDate = request.ReleaseDate.Date;
        poster.Language = request.Language?.Trim();
        poster.Genre = request.Genre?.Trim();
        poster.Description = request.Description?.Trim();
        if (!string.IsNullOrWhiteSpace(request.PosterUrl))
            poster.PosterUrl = request.PosterUrl.Trim();
        poster.IsActive = request.IsActive;
        poster.DisplayOrder = request.DisplayOrder;

        await _db.SaveChangesAsync();
        await _logs.LogAsync("Update", "MoviePoster", poster.Id.ToString(), $"Updated movie poster {poster.Title}");

        return Ok(MapToDto(poster));
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPatch("{id:int}/toggle-status")]
    public async Task<ActionResult<MoviePosterDto>> ToggleStatus(int id)
    {
        var poster = await _db.MoviePosters.FindAsync(id);
        if (poster == null) return NotFound();

        poster.IsActive = !poster.IsActive;
        await _db.SaveChangesAsync();
        await _logs.LogAsync("ToggleStatus", "MoviePoster", poster.Id.ToString(), $"Set movie poster {poster.Title} Active={poster.IsActive}");

        return Ok(MapToDto(poster));
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var poster = await _db.MoviePosters.FindAsync(id);
        if (poster == null) return NotFound();

        DeleteLocalUploadIfAny(poster.PosterUrl);
        _db.MoviePosters.Remove(poster);
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Delete", "MoviePoster", id.ToString(), $"Deleted movie poster {poster.Title}");

        return NoContent();
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost("{id:int}/image")]
    public async Task<IActionResult> UploadPosterImage(int id, IFormFile file)
    {
        var poster = await _db.MoviePosters.FindAsync(id);
        if (poster == null) return NotFound();

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "No poster image file provided." });

        if (file.Length > 5 * 1024 * 1024)
            return BadRequest(new { message = "Poster image size must not exceed 5 MB." });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedImageExt.Contains(ext))
            return BadRequest(new { message = "Only .jpg, .jpeg, .png, and .webp images are allowed." });

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var folder = Path.Combine(webRoot, "uploads", "posters");
        Directory.CreateDirectory(folder);

        DeleteLocalUploadIfAny(poster.PosterUrl);

        var fileName = $"POSTER-{poster.Id}_{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        await using (var fs = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(fs);
        }

        poster.PosterUrl = $"/uploads/posters/{fileName}";
        await _db.SaveChangesAsync();
        await _logs.LogAsync("UploadImage", "MoviePoster", poster.Id.ToString(), $"Uploaded movie poster {fileName}");

        return Ok(new { posterUrl = poster.PosterUrl });
    }

    private void DeleteLocalUploadIfAny(string? posterUrl)
    {
        if (string.IsNullOrWhiteSpace(posterUrl) || !posterUrl.StartsWith("/uploads/posters/", StringComparison.OrdinalIgnoreCase))
            return;

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var existingPath = Path.Combine(webRoot, posterUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(existingPath))
        {
            System.IO.File.Delete(existingPath);
        }
    }

    private static MoviePosterDto MapToDto(MoviePoster p) => new()
    {
        Id = p.Id,
        Title = p.Title,
        ReleaseDate = p.ReleaseDate,
        Language = p.Language,
        Genre = p.Genre,
        Description = p.Description,
        PosterUrl = p.PosterUrl,
        IsActive = p.IsActive,
        DisplayOrder = p.DisplayOrder,
        CreatedAt = p.CreatedAt
    };
}
