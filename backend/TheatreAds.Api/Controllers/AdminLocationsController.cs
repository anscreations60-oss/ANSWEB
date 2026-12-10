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
public class AdminLocationsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ActivityLogService _logs;

    public AdminLocationsController(AppDbContext db, ActivityLogService logs)
    {
        _db = db;
        _logs = logs;
    }

    [HttpGet("states")]
    public async Task<ActionResult<List<StateDto>>> GetStates()
    {
        var list = await _db.States
            .OrderBy(s => s.Name)
            .Select(s => new StateDto
            {
                Id = s.Id,
                Name = s.Name,
                Code = s.Code,
                IsActive = s.IsActive,
                CityCount = s.Cities.Count(),
                TheatreCount = s.Theatres.Count()
            })
            .ToListAsync();
        return Ok(list);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost("states")]
    public async Task<ActionResult<StateDto>> CreateState([FromBody] CreateStateRequest request)
    {
        var name = request.Name.Trim();
        if (await _db.States.AnyAsync(s => s.Name.ToLower() == name.ToLower()))
            return Conflict(new { message = $"State '{name}' already exists." });

        var state = new State
        {
            Name = name,
            Code = request.Code?.Trim().ToUpperInvariant(),
            IsActive = request.IsActive
        };
        _db.States.Add(state);
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Create", "State", state.Id.ToString(), $"Created state {state.Name}");

        return Ok(new StateDto { Id = state.Id, Name = state.Name, Code = state.Code, IsActive = state.IsActive });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPut("states/{id:int}")]
    public async Task<ActionResult<StateDto>> UpdateState(int id, [FromBody] CreateStateRequest request)
    {
        var state = await _db.States.FindAsync(id);
        if (state == null) return NotFound();

        var name = request.Name.Trim();
        if (await _db.States.AnyAsync(s => s.Id != id && s.Name.ToLower() == name.ToLower()))
            return Conflict(new { message = $"State '{name}' already exists." });

        state.Name = name;
        state.Code = request.Code?.Trim().ToUpperInvariant();
        state.IsActive = request.IsActive;
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Update", "State", state.Id.ToString(), $"Updated state {state.Name}");

        return Ok(new StateDto { Id = state.Id, Name = state.Name, Code = state.Code, IsActive = state.IsActive });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpDelete("states/{id:int}")]
    public async Task<IActionResult> DeleteState(int id)
    {
        var state = await _db.States.Include(s => s.Cities).Include(s => s.Theatres).FirstOrDefaultAsync(s => s.Id == id);
        if (state == null) return NotFound();

        if (state.Cities.Any() || state.Theatres.Any())
            return BadRequest(new { message = "Cannot delete state while cities or theatres are mapped to it." });

        _db.States.Remove(state);
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Delete", "State", id.ToString(), $"Deleted state {state.Name}");
        return NoContent();
    }

    [HttpGet("cities")]
    public async Task<ActionResult<List<CityDto>>> GetCities([FromQuery] int? stateId)
    {
        var query = _db.Cities.Include(c => c.State).AsQueryable();
        if (stateId.HasValue) query = query.Where(c => c.StateId == stateId.Value);

        var list = await query
            .OrderBy(c => c.State.Name).ThenBy(c => c.Name)
            .Select(c => new CityDto
            {
                Id = c.Id,
                StateId = c.StateId,
                StateName = c.State.Name,
                Name = c.Name,
                IsActive = c.IsActive,
                TheatreCount = c.Theatres.Count()
            })
            .ToListAsync();
        return Ok(list);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost("cities")]
    public async Task<ActionResult<CityDto>> CreateCity([FromBody] CreateCityRequest request)
    {
        var state = await _db.States.FindAsync(request.StateId);
        if (state == null) return BadRequest(new { message = "Selected State not found." });

        var name = request.Name.Trim();
        if (await _db.Cities.AnyAsync(c => c.StateId == request.StateId && c.Name.ToLower() == name.ToLower()))
            return Conflict(new { message = $"City '{name}' already exists in {state.Name}." });

        var city = new City
        {
            StateId = request.StateId,
            Name = name,
            IsActive = request.IsActive
        };
        _db.Cities.Add(city);
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Create", "City", city.Id.ToString(), $"Created city {city.Name} in {state.Name}");

        return Ok(new CityDto { Id = city.Id, StateId = city.StateId, StateName = state.Name, Name = city.Name, IsActive = city.IsActive });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPut("cities/{id:int}")]
    public async Task<ActionResult<CityDto>> UpdateCity(int id, [FromBody] CreateCityRequest request)
    {
        var city = await _db.Cities.FindAsync(id);
        if (city == null) return NotFound();

        var state = await _db.States.FindAsync(request.StateId);
        if (state == null) return BadRequest(new { message = "Selected State not found." });

        var name = request.Name.Trim();
        if (await _db.Cities.AnyAsync(c => c.Id != id && c.StateId == request.StateId && c.Name.ToLower() == name.ToLower()))
            return Conflict(new { message = $"City '{name}' already exists in {state.Name}." });

        city.StateId = request.StateId;
        city.Name = name;
        city.IsActive = request.IsActive;
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Update", "City", city.Id.ToString(), $"Updated city {city.Name}");

        return Ok(new CityDto { Id = city.Id, StateId = city.StateId, StateName = state.Name, Name = city.Name, IsActive = city.IsActive });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpDelete("cities/{id:int}")]
    public async Task<IActionResult> DeleteCity(int id)
    {
        var city = await _db.Cities.Include(c => c.Theatres).FirstOrDefaultAsync(c => c.Id == id);
        if (city == null) return NotFound();

        if (city.Theatres.Any())
            return BadRequest(new { message = "Cannot delete city while theatres are mapped to it." });

        _db.Cities.Remove(city);
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Delete", "City", id.ToString(), $"Deleted city {city.Name}");
        return NoContent();
    }
}
