using System.Security.Claims;
using TheatreAds.Api.Data;
using TheatreAds.Api.Entities;

namespace TheatreAds.Api.Services;

public class ActivityLogService
{
    private readonly AppDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ActivityLogService(AppDbContext db, IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task LogAsync(string action, string entityType, string? entityId = null, string? details = null, string? actorOverride = null, string? roleOverride = null)
    {
        var user = _httpContextAccessor.HttpContext?.User;
        var actorName = actorOverride ?? user?.FindFirstValue(ClaimTypes.Name) ?? "System";
        var actorRole = roleOverride ?? user?.FindFirstValue(ClaimTypes.Role) ?? "System";
        var ip = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

        _db.AdminActivityLogs.Add(new AdminActivityLog
        {
            ActorName = actorName,
            ActorRole = actorRole,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Details = details,
            IpAddress = ip,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
    }
}
