using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheatreAds.Api.Data;
using TheatreAds.Api.DTOs;
using TheatreAds.Api.Services;

namespace TheatreAds.Api.Controllers;

[ApiController]
[Route("api/admin/customers")]
[Authorize(Roles = "SuperAdmin,Admin,Staff")]
public class AdminCustomersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ExcelService _excelService;
    private readonly ActivityLogService _logs;

    public AdminCustomersController(AppDbContext db, ExcelService excelService, ActivityLogService logs)
    {
        _db = db;
        _excelService = excelService;
        _logs = logs;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CustomerProfileDto>>> GetCustomers(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = BuildFilter(search);
        var total = await query.CountAsync();
        var items = await ProjectCustomers(query)
            .OrderByDescending(c => c.UpdatedAt ?? c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedResult<CustomerProfileDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> GetCustomerDetail(int id)
    {
        var customer = await ProjectCustomers(_db.Customers.AsNoTracking().Where(c => c.Id == id))
            .FirstOrDefaultAsync();

        if (customer == null) return NotFound();

        var enquiries = await _db.Enquiries
            .AsNoTracking()
            .Where(e => e.CustomerId == id)
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new
            {
                e.Id,
                e.EnquiryCode,
                e.CreatedAt,
                StateName = e.State.Name,
                CityName = e.City.Name,
                e.CampaignFromDate,
                e.CampaignToDate,
                e.DurationDays,
                e.AdDurationSeconds,
                e.Status,
                SelectedTheatresSummary = string.Join(", ", e.EnquiryTheatres.Select(et => et.Theatre.Name))
            })
            .ToListAsync();

        return Ok(new { customer, enquiries });
    }

    [HttpGet("export")]
    public async Task<IActionResult> ExportCustomers([FromQuery] string? search)
    {
        var list = await ProjectCustomers(BuildFilter(search))
            .OrderByDescending(c => c.UpdatedAt ?? c.CreatedAt)
            .ToListAsync();

        var bytes = _excelService.ExportCustomersToExcel(list);
        await _logs.LogAsync("Export", "Customer", null, $"Exported {list.Count} customers to Excel.");
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Customers_{DateTime.UtcNow:yyyyMMdd}.xlsx");
    }

    private IQueryable<Entities.Customer> BuildFilter(string? search)
    {
        var query = _db.Customers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.CustomerName.ToLower().Contains(term) ||
                c.MobileNumber.Contains(term) ||
                c.Email.ToLower().Contains(term) ||
                (c.GstNumber != null && c.GstNumber.ToLower().Contains(term)) ||
                (c.GstCompanyName != null && c.GstCompanyName.ToLower().Contains(term)) ||
                (c.InvoiceAddress != null && c.InvoiceAddress.ToLower().Contains(term)));
        }
        return query;
    }

    private static IQueryable<CustomerProfileDto> ProjectCustomers(IQueryable<Entities.Customer> query)
    {
        return query.Select(c => new CustomerProfileDto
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
            UpdatedAt = c.UpdatedAt,
            TotalEnquiries = c.Enquiries.Count(),
            LastEnquiryAt = c.Enquiries.OrderByDescending(e => e.CreatedAt).Select(e => (DateTime?)e.CreatedAt).FirstOrDefault()
        });
    }
}
