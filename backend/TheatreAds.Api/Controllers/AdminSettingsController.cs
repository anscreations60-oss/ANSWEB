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
public class AdminSettingsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly EmailService _emailService;
    private readonly ActivityLogService _logs;
    private readonly IWebHostEnvironment _env;

    public AdminSettingsController(
        AppDbContext db,
        EmailService emailService,
        ActivityLogService logs,
        IWebHostEnvironment env)
    {
        _db = db;
        _emailService = emailService;
        _logs = logs;
        _env = env;
    }

    // Staff list (also used by enquiry assignment dropdown)
    [HttpGet("staff")]
    public async Task<ActionResult<List<StaffUserDto>>> GetStaff()
    {
        var list = await _db.StaffUsers
            .OrderBy(s => s.FullName)
            .Select(s => new StaffUserDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email,
                MobileNumber = s.MobileNumber,
                Designation = s.Designation,
                Role = s.Role,
                IsActive = s.IsActive,
                LastLoginAt = s.LastLoginAt,
                CreatedAt = s.CreatedAt
            }).ToListAsync();
        return Ok(list);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost("staff")]
    public async Task<ActionResult<StaffUserDto>> CreateStaff([FromBody] CreateStaffRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.StaffUsers.AnyAsync(s => s.Email.ToLower() == email) ||
            await _db.AdminUsers.AnyAsync(a => a.Email.ToLower() == email))
            return Conflict(new { message = "Email is already registered." });

        var staff = new StaffUser
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            MobileNumber = request.MobileNumber?.Trim(),
            Designation = request.Designation?.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "Staff",
            IsActive = true
        };
        _db.StaffUsers.Add(staff);
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Create", "StaffUser", staff.Id.ToString(), $"Created staff user {staff.FullName}");

        return Ok(new StaffUserDto
        {
            Id = staff.Id, FullName = staff.FullName, Email = staff.Email,
            MobileNumber = staff.MobileNumber, Designation = staff.Designation,
            Role = staff.Role, IsActive = staff.IsActive, CreatedAt = staff.CreatedAt
        });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPut("staff/{id:int}")]
    public async Task<ActionResult<StaffUserDto>> UpdateStaff(int id, [FromBody] UpdateStaffRequest request)
    {
        var staff = await _db.StaffUsers.FindAsync(id);
        if (staff == null) return NotFound();

        staff.FullName = request.FullName.Trim();
        staff.MobileNumber = request.MobileNumber?.Trim();
        staff.Designation = request.Designation?.Trim();
        staff.IsActive = request.IsActive;
        if (!string.IsNullOrWhiteSpace(request.NewPassword))
            staff.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

        await _db.SaveChangesAsync();
        await _logs.LogAsync("Update", "StaffUser", staff.Id.ToString(), $"Updated staff user {staff.FullName}");

        return Ok(new StaffUserDto
        {
            Id = staff.Id, FullName = staff.FullName, Email = staff.Email,
            MobileNumber = staff.MobileNumber, Designation = staff.Designation,
            Role = staff.Role, IsActive = staff.IsActive, CreatedAt = staff.CreatedAt
        });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet("admins")]
    public async Task<ActionResult<List<AdminUserDto>>> GetAdmins()
    {
        var list = await _db.AdminUsers
            .OrderBy(a => a.Username)
            .Select(a => new AdminUserDto
            {
                Id = a.Id,
                Username = a.Username,
                FullName = a.FullName,
                Email = a.Email,
                Role = a.Role,
                IsActive = a.IsActive,
                LastLoginAt = a.LastLoginAt
            }).ToListAsync();
        return Ok(list);
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpPost("admins")]
    public async Task<ActionResult<AdminUserDto>> CreateAdmin([FromBody] CreateAdminRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.AdminUsers.AnyAsync(a => a.Username.ToLower() == username || a.Email.ToLower() == email))
            return Conflict(new { message = "Username or Email already exists." });

        var role = request.Role == "SuperAdmin" ? "SuperAdmin" : "Admin";
        var admin = new AdminUser
        {
            Username = request.Username.Trim(),
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = role,
            IsActive = true
        };
        _db.AdminUsers.Add(admin);
        await _db.SaveChangesAsync();
        await _logs.LogAsync("Create", "AdminUser", admin.Id.ToString(), $"Created admin user {admin.Username}");

        return Ok(new AdminUserDto
        {
            Id = admin.Id, Username = admin.Username, FullName = admin.FullName,
            Email = admin.Email, Role = admin.Role, IsActive = admin.IsActive
        });
    }

    // Email / SMTP Settings
    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet("email-settings")]
    public async Task<ActionResult<EmailSettingDto>> GetEmailSettings()
    {
        var s = await _db.EmailSettings.FirstOrDefaultAsync();
        if (s == null) return Ok(new EmailSettingDto());

        return Ok(new EmailSettingDto
        {
            SmtpHost = s.SmtpHost,
            SmtpPort = s.SmtpPort,
            EnableSsl = s.EnableSsl,
            SenderName = s.SenderName,
            SenderEmail = s.SenderEmail,
            Username = s.Username,
            HasPassword = !string.IsNullOrEmpty(s.EncryptedPassword),
            AdminNotificationEmail = s.AdminNotificationEmail,
            SendCustomerAcknowledgement = s.SendCustomerAcknowledgement,
            UpdatedAt = s.UpdatedAt
        });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPut("email-settings")]
    public async Task<ActionResult<EmailSettingDto>> UpdateEmailSettings([FromBody] UpdateEmailSettingRequest request)
    {
        var s = await _db.EmailSettings.FirstOrDefaultAsync();
        if (s == null)
        {
            s = new EmailSetting();
            _db.EmailSettings.Add(s);
        }

        s.SmtpHost = request.SmtpHost.Trim();
        s.SmtpPort = request.SmtpPort;
        s.EnableSsl = request.EnableSsl;
        s.SenderName = request.SenderName.Trim();
        s.SenderEmail = request.SenderEmail.Trim();
        s.Username = request.Username.Trim();
        if (!string.IsNullOrWhiteSpace(request.Password))
            s.EncryptedPassword = _emailService.EncryptPassword(request.Password);
        s.AdminNotificationEmail = request.AdminNotificationEmail.Trim();
        s.SendCustomerAcknowledgement = request.SendCustomerAcknowledgement;
        s.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        await _logs.LogAsync("Update", "EmailSetting", s.Id.ToString(), $"Updated SMTP settings ({s.SmtpHost}:{s.SmtpPort})");

        return Ok(new EmailSettingDto
        {
            SmtpHost = s.SmtpHost,
            SmtpPort = s.SmtpPort,
            EnableSsl = s.EnableSsl,
            SenderName = s.SenderName,
            SenderEmail = s.SenderEmail,
            Username = s.Username,
            HasPassword = !string.IsNullOrEmpty(s.EncryptedPassword),
            AdminNotificationEmail = s.AdminNotificationEmail,
            SendCustomerAcknowledgement = s.SendCustomerAcknowledgement,
            UpdatedAt = s.UpdatedAt
        });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost("email-settings/test")]
    public async Task<IActionResult> TestEmail([FromBody] TestEmailRequest request)
    {
        var (success, message) = await _emailService.SendTestEmailAsync(request.RecipientEmail.Trim());
        if (!success) return BadRequest(new { message });
        await _logs.LogAsync("TestEmail", "EmailSetting", null, $"Sent test email to {request.RecipientEmail}");
        return Ok(new { message });
    }

    // Website Address & Contact Point Settings
    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet("site-settings")]
    public async Task<ActionResult<SiteSettingDto>> GetSiteSettings()
    {
        var s = await _db.SiteSettings.FirstOrDefaultAsync();
        if (s == null) return Ok(new SiteSettingDto());

        return Ok(new SiteSettingDto
        {
            CompanyName = s.CompanyName,
            OfficeTitle = s.OfficeTitle,
            AddressLine = s.AddressLine,
            ShortAddress = s.ShortAddress,
            Phone = s.Phone,
            AlternatePhone = s.AlternatePhone,
            ContactEmail = s.ContactEmail,
            ContactPointName = s.ContactPointName,
            BusinessHours = s.BusinessHours,
            UpdatedAt = s.UpdatedAt
        });
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPut("site-settings")]
    public async Task<ActionResult<SiteSettingDto>> UpdateSiteSettings([FromBody] UpdateSiteSettingRequest request)
    {
        var s = await _db.SiteSettings.FirstOrDefaultAsync();
        if (s == null)
        {
            s = new SiteSetting();
            _db.SiteSettings.Add(s);
        }

        s.CompanyName = request.CompanyName.Trim();
        s.OfficeTitle = request.OfficeTitle.Trim();
        s.AddressLine = request.AddressLine.Trim();
        s.ShortAddress = request.ShortAddress.Trim();
        s.Phone = request.Phone.Trim();
        s.AlternatePhone = request.AlternatePhone?.Trim();
        s.ContactEmail = request.ContactEmail.Trim();
        s.ContactPointName = request.ContactPointName?.Trim();
        s.BusinessHours = request.BusinessHours?.Trim();
        s.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        await _logs.LogAsync("Update", "SiteSetting", s.Id.ToString(), $"Updated website address & contact point ({s.Phone}, {s.ContactEmail})");

        return Ok(new SiteSettingDto
        {
            CompanyName = s.CompanyName,
            OfficeTitle = s.OfficeTitle,
            AddressLine = s.AddressLine,
            ShortAddress = s.ShortAddress,
            Phone = s.Phone,
            AlternatePhone = s.AlternatePhone,
            ContactEmail = s.ContactEmail,
            ContactPointName = s.ContactPointName,
            BusinessHours = s.BusinessHours,
            UpdatedAt = s.UpdatedAt
        });
    }

    // Activity Logs
    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet("activity-logs")]
    public async Task<ActionResult<PagedResult<ActivityLogDto>>> GetActivityLogs([FromQuery] int page = 1, [FromQuery] int pageSize = 30)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.AdminActivityLogs.OrderByDescending(l => l.CreatedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(l => new ActivityLogDto
            {
                Id = l.Id,
                ActorName = l.ActorName,
                ActorRole = l.ActorRole,
                Action = l.Action,
                EntityType = l.EntityType,
                EntityId = l.EntityId,
                Details = l.Details,
                IpAddress = l.IpAddress,
                CreatedAt = l.CreatedAt
            }).ToListAsync();

        return Ok(new PagedResult<ActivityLogDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        });
    }

    // Database Backup
    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost("system/backup")]
    public async Task<IActionResult> BackupDatabase()
    {
        if (_db.Database.IsNpgsql())
        {
            return BadRequest(new
            {
                message = "On PostgreSQL / Docker deployments, database backups are stored on the persistent PostgreSQL volume and can be exported via pg_dump on the host."
            });
        }

        var backupDir = Path.Combine(_env.ContentRootPath, "App_Data", "Backups");
        Directory.CreateDirectory(backupDir);

        var dbName = _db.Database.GetDbConnection().Database;
        var fileName = $"{dbName}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.bak";
        var fullPath = Path.Combine(backupDir, fileName);

        var sql = $"BACKUP DATABASE [{dbName}] TO DISK = @p0 WITH FORMAT, INIT, NAME = @p1";
        await _db.Database.ExecuteSqlRawAsync(sql, fullPath, $"{dbName}-FullBackup");

        await _logs.LogAsync("DatabaseBackup", "System", fileName, $"Created SQL Server backup at {fullPath}");

        return Ok(new
        {
            fileName,
            backupPath = fullPath,
            createdAt = DateTime.UtcNow,
            message = $"Database backup '{fileName}' created successfully."
        });
    }
}
