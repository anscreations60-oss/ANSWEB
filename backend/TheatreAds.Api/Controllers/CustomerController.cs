using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheatreAds.Api.Data;
using TheatreAds.Api.DTOs;

namespace TheatreAds.Api.Controllers;

[ApiController]
[Route("api/customer")]
[Authorize(Roles = "Customer")]
public class CustomerController : ControllerBase
{
    private readonly AppDbContext _db;

    public CustomerController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("profile")]
    public async Task<ActionResult<CustomerProfileDto>> GetProfile()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idStr, out var customerId))
            return Unauthorized();

        var c = await _db.Customers
            .AsNoTracking()
            .Where(x => x.Id == customerId)
            .Select(x => new CustomerProfileDto
            {
                Id = x.Id,
                CustomerName = x.CustomerName,
                MobileNumber = x.MobileNumber,
                Email = x.Email,
                CompanyName = x.CompanyName,
                InvoiceAddress = x.InvoiceAddress,
                GstNumber = x.GstNumber,
                GstCompanyName = x.GstCompanyName,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
                TotalEnquiries = x.Enquiries.Count(),
                LastEnquiryAt = x.Enquiries.OrderByDescending(e => e.CreatedAt).Select(e => (DateTime?)e.CreatedAt).FirstOrDefault()
            })
            .FirstOrDefaultAsync();

        if (c == null) return NotFound();
        return Ok(c);
    }

    [HttpPut("profile")]
    public async Task<ActionResult<CustomerProfileDto>> UpdateProfile([FromBody] UpdateCustomerProfileRequest request)
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idStr, out var customerId))
            return Unauthorized();

        var c = await _db.Customers.FindAsync(customerId);
        if (c == null) return NotFound();

        c.CustomerName = request.CustomerName.Trim();
        c.Email = request.Email.Trim();
        c.CompanyName = string.IsNullOrWhiteSpace(request.CompanyName) ? c.CustomerName : request.CompanyName.Trim();
        c.InvoiceAddress = request.InvoiceAddress?.Trim();
        c.GstNumber = request.GstNumber?.Trim().ToUpperInvariant();
        c.GstCompanyName = request.GstCompanyName?.Trim();
        c.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return Ok(new CustomerProfileDto
        {
            Id = c.Id,
            CustomerName = c.CustomerName,
            MobileNumber = c.MobileNumber,
            Email = c.Email,
            CompanyName = c.CompanyName,
            InvoiceAddress = c.InvoiceAddress,
            GstNumber = c.GstNumber,
            GstCompanyName = c.GstCompanyName,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        });
    }

    [HttpGet("enquiries")]
    public async Task<ActionResult<List<CustomerEnquiryDto>>> GetMyEnquiries()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idStr, out var customerId))
            return Unauthorized();

        var enquiries = await _db.Enquiries
            .AsNoTracking()
            .Where(e => e.CustomerId == customerId)
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new CustomerEnquiryDto
            {
                Id = e.Id,
                EnquiryCode = e.EnquiryCode,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt,
                StateName = e.State.Name,
                CityName = e.City.Name,
                CampaignFromDate = e.CampaignFromDate,
                CampaignToDate = e.CampaignToDate,
                DurationDays = e.DurationDays,
                AdDurationSeconds = e.AdDurationSeconds,
                Message = e.Message,
                Status = e.Status,
                SelectedTheatresSummary = string.Join(", ", e.EnquiryTheatres.Select(et => et.Theatre.Name)),
                Theatres = e.EnquiryTheatres.Select(et => new TheatreMiniDto
                {
                    Id = et.Theatre.Id,
                    TheatreCode = et.Theatre.TheatreCode,
                    Name = et.Theatre.Name,
                    CinemaChain = et.Theatre.CinemaChain,
                    CityName = et.Theatre.City.Name,
                    StateName = et.Theatre.State.Name
                }).ToList(),
                Quotations = e.Quotations.OrderByDescending(q => q.CreatedAt).Select(q => new QuotationDto
                {
                    Id = q.Id,
                    QuotationNumber = q.QuotationNumber,
                    Amount = q.Amount,
                    Currency = q.Currency,
                    PdfFilePath = q.PdfFilePath,
                    Notes = q.Notes,
                    IsSentToCustomer = q.IsSentToCustomer,
                    SentAt = q.SentAt,
                    CreatedByName = q.CreatedByName,
                    CreatedAt = q.CreatedAt
                }).ToList()
            })
            .ToListAsync();

        return Ok(enquiries);
    }
}
