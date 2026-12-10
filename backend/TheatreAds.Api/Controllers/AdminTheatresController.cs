using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheatreAds.Api.Data;
using TheatreAds.Api.DTOs;
using TheatreAds.Api.Entities;
using TheatreAds.Api.Services;

namespace TheatreAds.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "SuperAdmin,Admin,Staff")]
public class AdminTheatresController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ExcelService _excelService;
    private readonly ActivityLogService _logs;
    private readonly IWebHostEnvironment _env;

    private static readonly string[] AllowedImageExt = { ".jpg", ".jpeg", ".png", ".webp" };

    public AdminTheatresController(AppDbContext db, ExcelService excelService, ActivityLogService logs, IWebHostEnvironment env)
    {
        _db = db;
        _excelService = excelService;
        _logs = logs;
        _env = env;
    }

    [HttpGet("theatres")]
    public async Task<ActionResult<PagedResult<TheatreDto>>> GetTheatres(
        [FromQuery] int? stateId,
        [FromQuery] int? cityId,
        [FromQuery] string? search,
        [FromQuery] bool? isActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = BuildTheatreQuery(stateId, cityId, search, isActive);
        var total = await query.CountAsync();
        var items = await ProjectTheatres(query)
            .OrderByDescending(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedResult<TheatreDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpGet("theatres/{id:int}")]
    public async Task<ActionResult<TheatreDto>> GetTheatre(int id)
    {
        var dto = await ProjectTheatres(_db.Theatres.Where(t => t.Id == id)).FirstOrDefaultAsync();
        if (dto == null) return NotFound();
        return Ok(dto);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost("theatres")]
    public async Task<ActionResult<TheatreDto>> CreateTheatre([FromBody] UpsertTheatreRequest request)
    {
        var city = await _db.Cities.FirstOrDefaultAsync(c => c.Id == request.CityId && c.StateId == request.StateId);
        if (city == null)
            return BadRequest(new { message = "Selected City does not belong to the selected State." });

        var count = await _db.Theatres.CountAsync();
        int seq = count + 1;
        string code;
        do
        {
            code = $"TH-{seq:D4}";
            seq++;
        } while (await _db.Theatres.AnyAsync(t => t.TheatreCode == code));

        var theatre = new Theatre
        {
            TheatreCode = code,
            Name = request.Name.Trim(),
            CinemaChain = request.CinemaChain?.Trim(),
            StateId = request.StateId,
            CityId = request.CityId,
            Address = request.Address.Trim(),
            PinCode = request.PinCode.Trim(),
            NumberOfScreens = request.NumberOfScreens,
            ContactPerson = request.ContactPerson?.Trim(),
            ContactNumber = request.ContactNumber?.Trim(),
            Email = request.Email?.Trim(),
            ImageUrl = request.ImageUrl,
            IsActive = request.IsActive
        };

        _db.Theatres.Add(theatre);
        await _db.SaveChangesAsync();

        await SyncTheatreFormatsAsync(theatre.Id, request.FormatIds);
        await _logs.LogAsync("Create", "Theatre", theatre.TheatreCode, $"Added theatre {theatre.Name}");

        var created = await ProjectTheatres(_db.Theatres.Where(t => t.Id == theatre.Id)).FirstAsync();
        return Ok(created);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPut("theatres/{id:int}")]
    public async Task<ActionResult<TheatreDto>> UpdateTheatre(int id, [FromBody] UpsertTheatreRequest request)
    {
        var theatre = await _db.Theatres.FindAsync(id);
        if (theatre == null) return NotFound();

        var city = await _db.Cities.FirstOrDefaultAsync(c => c.Id == request.CityId && c.StateId == request.StateId);
        if (city == null)
            return BadRequest(new { message = "Selected City does not belong to the selected State." });

        theatre.Name = request.Name.Trim();
        theatre.CinemaChain = request.CinemaChain?.Trim();
        theatre.StateId = request.StateId;
        theatre.CityId = request.CityId;
        theatre.Address = request.Address.Trim();
        theatre.PinCode = request.PinCode.Trim();
        theatre.NumberOfScreens = request.NumberOfScreens;
        theatre.ContactPerson = request.ContactPerson?.Trim();
        theatre.ContactNumber = request.ContactNumber?.Trim();
        theatre.Email = request.Email?.Trim();
        if (!string.IsNullOrWhiteSpace(request.ImageUrl))
            theatre.ImageUrl = request.ImageUrl;
        theatre.IsActive = request.IsActive;
        theatre.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        await SyncTheatreFormatsAsync(theatre.Id, request.FormatIds);
        await _logs.LogAsync("Update", "Theatre", theatre.TheatreCode, $"Updated theatre {theatre.Name}");

        var updated = await ProjectTheatres(_db.Theatres.Where(t => t.Id == id)).FirstAsync();
        return Ok(updated);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPatch("theatres/{id:int}/toggle-status")]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var theatre = await _db.Theatres.FindAsync(id);
        if (theatre == null) return NotFound();

        theatre.IsActive = !theatre.IsActive;
        theatre.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _logs.LogAsync("ToggleStatus", "Theatre", theatre.TheatreCode, $"Set active={theatre.IsActive}");
        return Ok(new { id = theatre.Id, isActive = theatre.IsActive });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpDelete("theatres/{id:int}")]
    public async Task<IActionResult> DeleteTheatre(int id)
    {
        var theatre = await _db.Theatres.Include(t => t.EnquiryTheatres).FirstOrDefaultAsync(t => t.Id == id);
        if (theatre == null) return NotFound();

        if (theatre.EnquiryTheatres.Any())
            return BadRequest(new { message = "Cannot delete a theatre linked to existing enquiries. You can deactivate it instead." });

        _db.Theatres.Remove(theatre);
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Delete", "Theatre", theatre.TheatreCode, $"Deleted theatre {theatre.Name}");
        return NoContent();
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost("theatres/{id:int}/image")]
    public async Task<IActionResult> UploadTheatreImage(int id, IFormFile file)
    {
        var theatre = await _db.Theatres.FindAsync(id);
        if (theatre == null) return NotFound();

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "No image file provided." });

        if (file.Length > 5 * 1024 * 1024)
            return BadRequest(new { message = "Image size must not exceed 5 MB." });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedImageExt.Contains(ext))
            return BadRequest(new { message = "Only .jpg, .jpeg, .png, and .webp images are allowed." });

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var folder = Path.Combine(webRoot, "uploads", "theatres");
        Directory.CreateDirectory(folder);

        var fileName = $"{theatre.TheatreCode}_{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        await using (var fs = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(fs);
        }

        theatre.ImageUrl = $"/uploads/theatres/{fileName}";
        theatre.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _logs.LogAsync("UploadImage", "Theatre", theatre.TheatreCode, $"Uploaded image {fileName}");

        return Ok(new { imageUrl = theatre.ImageUrl });
    }

    // Theatre Screens CRUD
    [HttpGet("theatres/{theatreId:int}/screens")]
    public async Task<ActionResult<List<TheatreScreenDto>>> GetScreens(int theatreId)
    {
        var screens = await _db.TheatreScreens
            .Where(s => s.TheatreId == theatreId)
            .OrderBy(s => s.Id)
            .Select(s => new TheatreScreenDto
            {
                Id = s.Id,
                TheatreId = s.TheatreId,
                ScreenName = s.ScreenName,
                SeatingCapacity = s.SeatingCapacity,
                ScreenType = s.ScreenType,
                IsActive = s.IsActive
            }).ToListAsync();

        return Ok(screens);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost("theatres/{theatreId:int}/screens")]
    public async Task<ActionResult<TheatreScreenDto>> AddScreen(int theatreId, [FromBody] UpsertScreenRequest request)
    {
        var theatre = await _db.Theatres.FindAsync(theatreId);
        if (theatre == null) return NotFound();

        var screen = new TheatreScreen
        {
            TheatreId = theatreId,
            ScreenName = request.ScreenName.Trim(),
            SeatingCapacity = request.SeatingCapacity,
            ScreenType = request.ScreenType?.Trim(),
            IsActive = request.IsActive
        };
        _db.TheatreScreens.Add(screen);
        await _db.SaveChangesAsync();

        var activeScreenCount = await _db.TheatreScreens.CountAsync(s => s.TheatreId == theatreId && s.IsActive);
        if (activeScreenCount > theatre.NumberOfScreens)
        {
            theatre.NumberOfScreens = activeScreenCount;
            await _db.SaveChangesAsync();
        }

        await _logs.LogAsync("AddScreen", "Theatre", theatre.TheatreCode, $"Added screen {screen.ScreenName}");

        return Ok(new TheatreScreenDto
        {
            Id = screen.Id,
            TheatreId = screen.TheatreId,
            ScreenName = screen.ScreenName,
            SeatingCapacity = screen.SeatingCapacity,
            ScreenType = screen.ScreenType,
            IsActive = screen.IsActive
        });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpDelete("theatres/{theatreId:int}/screens/{screenId:int}")]
    public async Task<IActionResult> DeleteScreen(int theatreId, int screenId)
    {
        var screen = await _db.TheatreScreens.FirstOrDefaultAsync(s => s.Id == screenId && s.TheatreId == theatreId);
        if (screen == null) return NotFound();

        _db.TheatreScreens.Remove(screen);
        await _db.SaveChangesAsync();
        await _logs.LogAsync("DeleteScreen", "Theatre", theatreId.ToString(), $"Deleted screen {screen.ScreenName}");
        return NoContent();
    }

    // Advertising Formats CRUD
    [HttpGet("formats")]
    public async Task<ActionResult<List<AdvertisingFormatDto>>> GetFormats()
    {
        var formats = await _db.AdvertisingFormats
            .OrderBy(f => f.DisplayOrder)
            .Select(f => new AdvertisingFormatDto
            {
                Id = f.Id,
                Name = f.Name,
                Description = f.Description,
                IconName = f.IconName,
                SampleImageUrl = f.SampleImageUrl,
                DisplayOrder = f.DisplayOrder,
                IsActive = f.IsActive,
                TheatreCount = f.TheatreFormats.Count()
            }).ToListAsync();
        return Ok(formats);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost("formats")]
    public async Task<ActionResult<AdvertisingFormatDto>> CreateFormat([FromBody] CreateFormatRequest request)
    {
        var name = request.Name.Trim();
        if (await _db.AdvertisingFormats.AnyAsync(f => f.Name.ToLower() == name.ToLower()))
            return Conflict(new { message = $"Format '{name}' already exists." });

        var fmt = new AdvertisingFormat
        {
            Name = name,
            Description = request.Description?.Trim(),
            IconName = request.IconName?.Trim() ?? "bi-film",
            SampleImageUrl = request.SampleImageUrl?.Trim(),
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };
        _db.AdvertisingFormats.Add(fmt);
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Create", "AdvertisingFormat", fmt.Id.ToString(), $"Created format {fmt.Name}");

        return Ok(new AdvertisingFormatDto
        {
            Id = fmt.Id, Name = fmt.Name, Description = fmt.Description,
            IconName = fmt.IconName, SampleImageUrl = fmt.SampleImageUrl,
            DisplayOrder = fmt.DisplayOrder, IsActive = fmt.IsActive
        });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPut("formats/{id:int}")]
    public async Task<ActionResult<AdvertisingFormatDto>> UpdateFormat(int id, [FromBody] CreateFormatRequest request)
    {
        var fmt = await _db.AdvertisingFormats.FindAsync(id);
        if (fmt == null) return NotFound();

        fmt.Name = request.Name.Trim();
        fmt.Description = request.Description?.Trim();
        fmt.IconName = request.IconName?.Trim() ?? fmt.IconName;
        if (!string.IsNullOrWhiteSpace(request.SampleImageUrl))
            fmt.SampleImageUrl = request.SampleImageUrl.Trim();
        fmt.DisplayOrder = request.DisplayOrder;
        fmt.IsActive = request.IsActive;
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Update", "AdvertisingFormat", fmt.Id.ToString(), $"Updated format {fmt.Name}");

        return Ok(new AdvertisingFormatDto
        {
            Id = fmt.Id, Name = fmt.Name, Description = fmt.Description,
            IconName = fmt.IconName, SampleImageUrl = fmt.SampleImageUrl,
            DisplayOrder = fmt.DisplayOrder, IsActive = fmt.IsActive
        });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost("formats/{id:int}/image")]
    public async Task<IActionResult> UploadFormatImage(int id, IFormFile file)
    {
        var fmt = await _db.AdvertisingFormats.FindAsync(id);
        if (fmt == null) return NotFound();

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "No image file provided." });

        if (file.Length > 5 * 1024 * 1024)
            return BadRequest(new { message = "Image size must not exceed 5 MB." });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedImageExt.Contains(ext))
            return BadRequest(new { message = "Only .jpg, .jpeg, .png, and .webp images are allowed." });

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var folder = Path.Combine(webRoot, "uploads", "formats");
        Directory.CreateDirectory(folder);

        var fileName = $"FMT-{fmt.Id}_{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        await using (var fs = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(fs);
        }

        fmt.SampleImageUrl = $"/uploads/formats/{fileName}";
        await _db.SaveChangesAsync();
        await _logs.LogAsync("UploadImage", "AdvertisingFormat", fmt.Id.ToString(), $"Uploaded sample image {fileName}");

        return Ok(new { sampleImageUrl = fmt.SampleImageUrl });
    }

    // Excel Bulk Import / Export / Template
    [HttpGet("theatres/export")]
    public async Task<IActionResult> ExportTheatres([FromQuery] int? stateId, [FromQuery] int? cityId, [FromQuery] string? search, [FromQuery] bool? isActive)
    {
        var query = BuildTheatreQuery(stateId, cityId, search, isActive);
        var list = await ProjectTheatres(query).OrderBy(t => t.StateName).ThenBy(t => t.CityName).ThenBy(t => t.Name).ToListAsync();
        var bytes = _excelService.ExportTheatresToExcel(list);
        await _logs.LogAsync("Export", "Theatre", null, $"Exported {list.Count} theatres to Excel.");
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Theatres_{DateTime.UtcNow:yyyyMMdd}.xlsx");
    }

    [HttpGet("theatres/template")]
    public IActionResult DownloadTemplate()
    {
        var bytes = _excelService.GenerateTheatreTemplateExcel();
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Theatre_Bulk_Upload_Template.xlsx");
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost("theatres/bulk-upload")]
    public async Task<ActionResult<BulkUploadResultDto>> BulkUpload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "Please upload an Excel (.xlsx) or CSV (.csv) file." });

        if (file.Length > 15 * 1024 * 1024)
            return BadRequest(new { message = "File size must not exceed 15 MB." });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext != ".xlsx" && ext != ".csv")
            return BadRequest(new { message = "Only .xlsx and .csv files are supported." });

        await using var stream = file.OpenReadStream();
        var result = await _excelService.ImportTheatresAsync(stream, file.FileName);
        await _logs.LogAsync("BulkUpload", "Theatre", null, $"Imported {result.ImportedCount} of {result.TotalRows} rows.");
        return Ok(result);
    }

    private IQueryable<Theatre> BuildTheatreQuery(int? stateId, int? cityId, string? search, bool? isActive)
    {
        var query = _db.Theatres
            .Include(t => t.State)
            .Include(t => t.City)
            .Include(t => t.TheatreFormats).ThenInclude(tf => tf.AdvertisingFormat)
            .Include(t => t.Screens)
            .AsQueryable();

        if (stateId.HasValue) query = query.Where(t => t.StateId == stateId.Value);
        if (cityId.HasValue) query = query.Where(t => t.CityId == cityId.Value);
        if (isActive.HasValue) query = query.Where(t => t.IsActive == isActive.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(t =>
                t.Name.ToLower().Contains(term) ||
                t.TheatreCode.ToLower().Contains(term) ||
                (t.CinemaChain != null && t.CinemaChain.ToLower().Contains(term)) ||
                t.City.Name.ToLower().Contains(term));
        }

        return query;
    }

    private static IQueryable<TheatreDto> ProjectTheatres(IQueryable<Theatre> query)
    {
        return query.Select(t => new TheatreDto
        {
            Id = t.Id,
            TheatreCode = t.TheatreCode,
            Name = t.Name,
            CinemaChain = t.CinemaChain,
            StateId = t.StateId,
            StateName = t.State.Name,
            CityId = t.CityId,
            CityName = t.City.Name,
            Address = t.Address,
            PinCode = t.PinCode,
            NumberOfScreens = t.NumberOfScreens,
            ContactPerson = t.ContactPerson,
            ContactNumber = t.ContactNumber,
            Email = t.Email,
            ImageUrl = t.ImageUrl,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            Formats = t.TheatreFormats.Select(tf => new AdvertisingFormatDto
            {
                Id = tf.AdvertisingFormat.Id,
                Name = tf.AdvertisingFormat.Name,
                IconName = tf.AdvertisingFormat.IconName
            }).ToList(),
            Screens = t.Screens.Select(s => new TheatreScreenDto
            {
                Id = s.Id,
                TheatreId = s.TheatreId,
                ScreenName = s.ScreenName,
                SeatingCapacity = s.SeatingCapacity,
                ScreenType = s.ScreenType,
                IsActive = s.IsActive
            }).ToList()
        });
    }

    private async Task SyncTheatreFormatsAsync(int theatreId, List<int> formatIds)
    {
        var existing = await _db.TheatreAdvertisingFormats.Where(tf => tf.TheatreId == theatreId).ToListAsync();
        _db.TheatreAdvertisingFormats.RemoveRange(existing);

        var distinctIds = formatIds.Distinct().ToList();
        foreach (var fid in distinctIds)
        {
            _db.TheatreAdvertisingFormats.Add(new TheatreAdvertisingFormat
            {
                TheatreId = theatreId,
                AdvertisingFormatId = fid
            });
        }
        await _db.SaveChangesAsync();
    }
}
