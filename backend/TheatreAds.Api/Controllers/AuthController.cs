using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheatreAds.Api.Data;
using TheatreAds.Api.DTOs;
using TheatreAds.Api.Services;

namespace TheatreAds.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtTokenService _jwt;
    private readonly ActivityLogService _logs;

    public AuthController(AppDbContext db, JwtTokenService jwt, ActivityLogService logs)
    {
        _db = db;
        _jwt = jwt;
        _logs = logs;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var identifier = request.Identifier.Trim().ToLowerInvariant();

        var admin = await _db.AdminUsers
            .FirstOrDefaultAsync(a => a.Username.ToLower() == identifier || a.Email.ToLower() == identifier);

        if (admin != null)
        {
            if (!admin.IsActive || !BCrypt.Net.BCrypt.Verify(request.Password, admin.PasswordHash))
                return Unauthorized(new { message = "Invalid credentials or inactive account." });

            admin.LastLoginAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            var profile = new UserProfileDto
            {
                Id = admin.Id,
                FullName = admin.FullName,
                Email = admin.Email,
                Username = admin.Username,
                Role = admin.Role,
                UserType = "Admin"
            };
            var (token, expiresAt) = _jwt.GenerateToken(profile);
            await _logs.LogAsync("Login", "AdminUser", admin.Id.ToString(), "Admin logged in.", admin.FullName, admin.Role);

            return Ok(new LoginResponse { Token = token, ExpiresAt = expiresAt, User = profile });
        }

        var staff = await _db.StaffUsers
            .FirstOrDefaultAsync(s => s.Email.ToLower() == identifier);

        if (staff != null)
        {
            if (!staff.IsActive || !BCrypt.Net.BCrypt.Verify(request.Password, staff.PasswordHash))
                return Unauthorized(new { message = "Invalid credentials or inactive account." });

            staff.LastLoginAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            var profile = new UserProfileDto
            {
                Id = staff.Id,
                FullName = staff.FullName,
                Email = staff.Email,
                Role = staff.Role,
                UserType = "Staff"
            };
            var (token, expiresAt) = _jwt.GenerateToken(profile);
            await _logs.LogAsync("Login", "StaffUser", staff.Id.ToString(), "Staff logged in.", staff.FullName, staff.Role);

            return Ok(new LoginResponse { Token = token, ExpiresAt = expiresAt, User = profile });
        }

        // Check Customer login (User ID = MobileNumber or Email, default Password = MobileNumber)
        var cleanedMobile = System.Text.RegularExpressions.Regex.Replace(request.Identifier.Trim(), @"[\s\-\(\)]", "");
        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.MobileNumber == cleanedMobile || c.Email.ToLower() == identifier);

        if (customer != null)
        {
            bool passwordValid;
            if (!string.IsNullOrWhiteSpace(customer.PasswordHash))
            {
                passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, customer.PasswordHash);
            }
            else
            {
                passwordValid = request.Password.Trim() == customer.MobileNumber;
                if (passwordValid)
                {
                    customer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(customer.MobileNumber);
                    await _db.SaveChangesAsync();
                }
            }

            if (!passwordValid)
                return Unauthorized(new { message = "Invalid credentials." });

            var profile = new UserProfileDto
            {
                Id = customer.Id,
                FullName = customer.CustomerName,
                Email = customer.Email,
                Username = customer.MobileNumber,
                Role = "Customer",
                UserType = "Customer"
            };
            var (token, expiresAt) = _jwt.GenerateToken(profile);
            await _logs.LogAsync("Login", "Customer", customer.Id.ToString(), "Customer logged in.", customer.CustomerName, "Customer");

            return Ok(new LoginResponse { Token = token, ExpiresAt = expiresAt, User = profile });
        }

        return Unauthorized(new { message = "Invalid credentials." });
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<UserProfileDto> Me()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int.TryParse(idStr, out var id);

        return Ok(new UserProfileDto
        {
            Id = id,
            FullName = User.FindFirstValue(ClaimTypes.Name) ?? "",
            Email = User.FindFirstValue(ClaimTypes.Email) ?? "",
            Username = User.FindFirstValue("username"),
            Role = User.FindFirstValue(ClaimTypes.Role) ?? "",
            UserType = User.FindFirstValue("user_type") ?? ""
        });
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userType = User.FindFirstValue("user_type");
        if (!int.TryParse(idStr, out var userId))
            return Unauthorized();

        if (userType == "Admin")
        {
            var admin = await _db.AdminUsers.FindAsync(userId);
            if (admin == null || !BCrypt.Net.BCrypt.Verify(request.CurrentPassword, admin.PasswordHash))
                return BadRequest(new { message = "Current password is incorrect." });

            admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _db.SaveChangesAsync();
            await _logs.LogAsync("ChangePassword", "AdminUser", admin.Id.ToString(), "Password changed.");
            return Ok(new { message = "Password updated successfully." });
        }

        if (userType == "Customer")
        {
            var customer = await _db.Customers.FindAsync(userId);
            if (customer == null) return Unauthorized();

            bool currentValid = !string.IsNullOrWhiteSpace(customer.PasswordHash)
                ? BCrypt.Net.BCrypt.Verify(request.CurrentPassword, customer.PasswordHash)
                : request.CurrentPassword.Trim() == customer.MobileNumber;

            if (!currentValid)
                return BadRequest(new { message = "Current password is incorrect." });

            customer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            customer.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(new { message = "Password updated successfully." });
        }

        var staff = await _db.StaffUsers.FindAsync(userId);
        if (staff == null || !BCrypt.Net.BCrypt.Verify(request.CurrentPassword, staff.PasswordHash))
            return BadRequest(new { message = "Current password is incorrect." });

        staff.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        await _db.SaveChangesAsync();
        await _logs.LogAsync("ChangePassword", "StaffUser", staff.Id.ToString(), "Password changed.");
        return Ok(new { message = "Password updated successfully." });
    }
}
