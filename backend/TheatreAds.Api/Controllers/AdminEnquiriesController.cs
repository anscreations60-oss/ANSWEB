using System.Security.Claims;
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
public class AdminEnquiriesController : ControllerBase
{
    private static readonly string[] ValidStatuses =
    {
        "New", "Contacted", "Proposal Sent", "Negotiation in Process", "Confirmed", "Closed", "Not interested"
    };

    private readonly AppDbContext _db;
    private readonly EmailService _emailService;
    private readonly ExcelService _excelService;
    private readonly ActivityLogService _logs;
    private readonly IWebHostEnvironment _env;

    public AdminEnquiriesController(
        AppDbContext db,
        EmailService emailService,
        ExcelService excelService,
        ActivityLogService logs,
        IWebHostEnvironment env)
    {
        _db = db;
        _emailService = emailService;
        _excelService = excelService;
        _logs = logs;
        _env = env;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardSummaryDto>> GetDashboard()
    {
        var totalTheatres = await _db.Theatres.CountAsync();
        var activeTheatres = await _db.Theatres.CountAsync(t => t.IsActive);
        var totalStates = await _db.States.CountAsync();
        var totalCities = await _db.Cities.CountAsync();

        var enquiries = await _db.Enquiries.Select(e => e.Status).ToListAsync();
        int totalEnquiries = enquiries.Count;
        int newEnquiries = enquiries.Count(s => s == "New");
        int pendingEnquiries = enquiries.Count(s =>
            s == "Contacted" || s == "Proposal Sent" || s == "Negotiation in Process" ||
            s == "Quotation Sent" || s == "Negotiation");
        int completedEnquiries = enquiries.Count(s => s == "Confirmed" || s == "Closed");

        var byStatus = ValidStatuses.Select(st => new StatusCountDto
        {
            Status = st,
            Count = enquiries.Count(s => s == st)
        }).ToList();

        var recent = await ProjectEnquiryList(_db.Enquiries)
            .OrderByDescending(e => e.CreatedAt)
            .Take(8)
            .ToListAsync();

        return Ok(new DashboardSummaryDto
        {
            TotalTheatres = totalTheatres,
            ActiveTheatres = activeTheatres,
            TotalStates = totalStates,
            TotalCities = totalCities,
            TotalEnquiries = totalEnquiries,
            NewEnquiries = newEnquiries,
            PendingEnquiries = pendingEnquiries,
            CompletedEnquiries = completedEnquiries,
            RecentEnquiries = recent,
            EnquiriesByStatus = byStatus
        });
    }

    [HttpGet("enquiries")]
    public async Task<ActionResult<PagedResult<EnquiryListItemDto>>> GetEnquiries(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] int? stateId,
        [FromQuery] int? cityId,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = BuildEnquiryFilter(search, status, stateId, cityId, fromDate, toDate);
        var total = await query.CountAsync();
        var items = await ProjectEnquiryList(query)
            .OrderByDescending(e => e.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedResult<EnquiryListItemDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpGet("enquiries/export")]
    public async Task<IActionResult> ExportEnquiries(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] int? stateId,
        [FromQuery] int? cityId,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var query = BuildEnquiryFilter(search, status, stateId, cityId, fromDate, toDate);
        var list = await ProjectEnquiryList(query).OrderByDescending(e => e.CreatedAt).ToListAsync();
        var bytes = _excelService.ExportEnquiriesToExcel(list);
        await _logs.LogAsync("Export", "Enquiry", null, $"Exported {list.Count} enquiries to Excel.");
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Enquiries_{DateTime.UtcNow:yyyyMMdd}.xlsx");
    }

    [HttpGet("enquiries/{id:int}")]
    public async Task<ActionResult<EnquiryDetailDto>> GetEnquiryDetail(int id)
    {
        var e = await _db.Enquiries
            .Include(x => x.Customer)
            .Include(x => x.State)
            .Include(x => x.City)
            .Include(x => x.AdvertisingFormat)
            .Include(x => x.AssignedStaff)
            .Include(x => x.EnquiryTheatres).ThenInclude(et => et.Theatre).ThenInclude(t => t.City)
            .Include(x => x.EnquiryTheatres).ThenInclude(et => et.Theatre).ThenInclude(t => t.State)
            .Include(x => x.Remarks)
            .Include(x => x.Quotations)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (e == null) return NotFound();

        return Ok(new EnquiryDetailDto
        {
            Id = e.Id,
            EnquiryCode = e.EnquiryCode,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            CustomerName = e.Customer.CustomerName,
            MobileNumber = e.Customer.MobileNumber,
            Email = e.Customer.Email,
            StateId = e.StateId,
            StateName = e.State.Name,
            CityId = e.CityId,
            CityName = e.City.Name,
            AdvertisingFormatId = e.AdvertisingFormatId,
            AdvertisingFormatName = e.AdvertisingFormat.Name,
            CampaignFromDate = e.CampaignFromDate,
            CampaignToDate = e.CampaignToDate,
            DurationDays = e.DurationDays,
            AdDurationSeconds = e.AdDurationSeconds,
            Message = e.Message,
            InvoiceAddress = e.Customer.InvoiceAddress,
            GstNumber = e.Customer.GstNumber,
            GstCompanyName = e.Customer.GstCompanyName,
            Status = e.Status,
            AssignedStaffId = e.AssignedStaffId,
            AssignedStaffName = e.AssignedStaff?.FullName,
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
            Remarks = e.Remarks.OrderByDescending(r => r.CreatedAt).Select(r => new EnquiryRemarkDto
            {
                Id = r.Id,
                RemarkText = r.RemarkText,
                CreatedByName = r.CreatedByName,
                CreatedByRole = r.CreatedByRole,
                CreatedAt = r.CreatedAt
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
        });
    }

    [HttpPatch("enquiries/{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateEnquiryStatusRequest request)
    {
        if (!ValidStatuses.Contains(request.Status))
            return BadRequest(new { message = $"Invalid status. Allowed values: {string.Join(", ", ValidStatuses)}" });

        var enquiry = await _db.Enquiries.FindAsync(id);
        if (enquiry == null) return NotFound();

        var oldStatus = enquiry.Status;
        enquiry.Status = request.Status;
        enquiry.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _logs.LogAsync("UpdateStatus", "Enquiry", enquiry.EnquiryCode, $"Changed status from {oldStatus} to {request.Status}");
        return Ok(new { status = enquiry.Status });
    }

    [HttpPatch("enquiries/{id:int}/assign")]
    public async Task<IActionResult> AssignStaff(int id, [FromBody] AssignEnquiryRequest request)
    {
        var enquiry = await _db.Enquiries.FindAsync(id);
        if (enquiry == null) return NotFound();

        string assignedName = "Unassigned";
        if (request.StaffUserId.HasValue)
        {
            var staff = await _db.StaffUsers.FindAsync(request.StaffUserId.Value);
            if (staff == null) return BadRequest(new { message = "Staff user not found." });
            assignedName = staff.FullName;
        }

        enquiry.AssignedStaffId = request.StaffUserId;
        enquiry.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _logs.LogAsync("AssignStaff", "Enquiry", enquiry.EnquiryCode, $"Assigned to {assignedName}");
        return Ok(new { assignedStaffId = enquiry.AssignedStaffId, assignedStaffName = assignedName });
    }

    [HttpPost("enquiries/{id:int}/remarks")]
    public async Task<ActionResult<EnquiryRemarkDto>> AddRemark(int id, [FromBody] AddRemarkRequest request)
    {
        var enquiry = await _db.Enquiries.FindAsync(id);
        if (enquiry == null) return NotFound();

        var actorName = User.FindFirstValue(ClaimTypes.Name) ?? "Admin";
        var actorRole = User.FindFirstValue(ClaimTypes.Role) ?? "Admin";

        var remark = new EnquiryRemark
        {
            EnquiryId = id,
            RemarkText = request.RemarkText.Trim(),
            CreatedByName = actorName,
            CreatedByRole = actorRole,
            CreatedAt = DateTime.UtcNow
        };
        _db.EnquiryRemarks.Add(remark);
        enquiry.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _logs.LogAsync("AddRemark", "Enquiry", enquiry.EnquiryCode, "Added internal remark.");

        return Ok(new EnquiryRemarkDto
        {
            Id = remark.Id,
            RemarkText = remark.RemarkText,
            CreatedByName = remark.CreatedByName,
            CreatedByRole = remark.CreatedByRole,
            CreatedAt = remark.CreatedAt
        });
    }

    [HttpPost("enquiries/{id:int}/quotations")]
    public async Task<ActionResult<QuotationDto>> CreateQuotation(int id, [FromBody] CreateQuotationRequest request)
    {
        var enquiry = await _db.Enquiries.FindAsync(id);
        if (enquiry == null) return NotFound();

        var prefix = $"QT-{DateTime.UtcNow:yyyyMMdd}-";
        var count = await _db.Quotations.CountAsync(q => q.QuotationNumber.StartsWith(prefix));
        string qNumber;
        int seq = count + 1;
        do
        {
            qNumber = $"{prefix}{seq:D4}";
            seq++;
        } while (await _db.Quotations.AnyAsync(q => q.QuotationNumber == qNumber));

        var quotation = new Quotation
        {
            EnquiryId = id,
            QuotationNumber = qNumber,
            Amount = request.Amount,
            Currency = "INR",
            Notes = request.Notes?.Trim(),
            CreatedByName = User.FindFirstValue(ClaimTypes.Name) ?? "Admin",
            CreatedAt = DateTime.UtcNow
        };

        _db.Quotations.Add(quotation);
        enquiry.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _logs.LogAsync("CreateQuotation", "Enquiry", enquiry.EnquiryCode, $"Created quotation {qNumber} for INR {request.Amount:N2}");

        return Ok(new QuotationDto
        {
            Id = quotation.Id,
            QuotationNumber = quotation.QuotationNumber,
            Amount = quotation.Amount,
            Currency = quotation.Currency,
            Notes = quotation.Notes,
            CreatedByName = quotation.CreatedByName,
            CreatedAt = quotation.CreatedAt
        });
    }

    [HttpPost("quotations/{quotationId:int}/pdf")]
    public async Task<IActionResult> UploadQuotationPdf(int quotationId, IFormFile file)
    {
        var quotation = await _db.Quotations.Include(q => q.Enquiry).FirstOrDefaultAsync(q => q.Id == quotationId);
        if (quotation == null) return NotFound();

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "Please select a PDF file." });

        if (file.Length > 10 * 1024 * 1024)
            return BadRequest(new { message = "PDF size must not exceed 10 MB." });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext != ".pdf")
            return BadRequest(new { message = "Only .pdf files are allowed for quotations." });

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var folder = Path.Combine(webRoot, "uploads", "quotations");
        Directory.CreateDirectory(folder);

        var fileName = $"{quotation.QuotationNumber}_{Guid.NewGuid():N}.pdf";
        var fullPath = Path.Combine(folder, fileName);

        await using (var fs = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(fs);
        }

        quotation.PdfFilePath = $"/uploads/quotations/{fileName}";
        await _db.SaveChangesAsync();
        await _logs.LogAsync("UploadQuotationPdf", "Quotation", quotation.QuotationNumber, $"Uploaded PDF {fileName}");

        return Ok(new { pdfFilePath = quotation.PdfFilePath });
    }

    [HttpPost("quotations/{quotationId:int}/send")]
    public async Task<IActionResult> SendQuotation(int quotationId)
    {
        var quotation = await _db.Quotations
            .Include(q => q.Enquiry).ThenInclude(e => e.Customer)
            .Include(q => q.Enquiry).ThenInclude(e => e.State)
            .Include(q => q.Enquiry).ThenInclude(e => e.City)
            .Include(q => q.Enquiry).ThenInclude(e => e.AdvertisingFormat)
            .FirstOrDefaultAsync(q => q.Id == quotationId);

        if (quotation == null) return NotFound();

        var sent = await _emailService.SendQuotationEmailAsync(quotation.Enquiry, quotation);
        if (!sent)
            return BadRequest(new { message = "Failed to send quotation email. Please verify SMTP settings in Admin Settings." });

        quotation.IsSentToCustomer = true;
        quotation.SentAt = DateTime.UtcNow;
        if (quotation.Enquiry.Status == "New" || quotation.Enquiry.Status == "Contacted")
            quotation.Enquiry.Status = "Proposal Sent";
        quotation.Enquiry.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _logs.LogAsync("SendQuotation", "Quotation", quotation.QuotationNumber, $"Sent quotation to {quotation.Enquiry.Customer.Email}");
        return Ok(new { message = $"Quotation {quotation.QuotationNumber} sent to {quotation.Enquiry.Customer.Email}.", sentAt = quotation.SentAt });
    }

    private IQueryable<Enquiry> BuildEnquiryFilter(string? search, string? status, int? stateId, int? cityId, DateTime? fromDate, DateTime? toDate)
    {
        var query = _db.Enquiries
            .Include(e => e.Customer)
            .Include(e => e.State)
            .Include(e => e.City)
            .Include(e => e.AdvertisingFormat)
            .Include(e => e.AssignedStaff)
            .Include(e => e.EnquiryTheatres).ThenInclude(et => et.Theatre).ThenInclude(t => t.City)
            .Include(e => e.EnquiryTheatres).ThenInclude(et => et.Theatre).ThenInclude(t => t.State)
            .Include(e => e.Quotations)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(e => e.Status == status);
        if (stateId.HasValue)
            query = query.Where(e => e.StateId == stateId.Value);
        if (cityId.HasValue)
            query = query.Where(e => e.CityId == cityId.Value);
        if (fromDate.HasValue)
            query = query.Where(e => e.CreatedAt >= fromDate.Value.Date);
        if (toDate.HasValue)
            query = query.Where(e => e.CreatedAt < toDate.Value.Date.AddDays(1));
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(e =>
                e.EnquiryCode.ToLower().Contains(term) ||
                e.Customer.CustomerName.ToLower().Contains(term) ||
                e.Customer.Email.ToLower().Contains(term) ||
                e.Customer.MobileNumber.Contains(term));
        }

        return query;
    }

    private static IQueryable<EnquiryListItemDto> ProjectEnquiryList(IQueryable<Enquiry> query)
    {
        return query.Select(e => new EnquiryListItemDto
        {
            Id = e.Id,
            EnquiryCode = e.EnquiryCode,
            CreatedAt = e.CreatedAt,
            CustomerName = e.Customer.CustomerName,
            MobileNumber = e.Customer.MobileNumber,
            Email = e.Customer.Email,
            StateId = e.StateId,
            StateName = e.State.Name,
            CityId = e.CityId,
            CityName = e.City.Name,
            AdvertisingFormatId = e.AdvertisingFormatId,
            AdvertisingFormatName = e.AdvertisingFormat.Name,
            CampaignFromDate = e.CampaignFromDate,
            CampaignToDate = e.CampaignToDate,
            DurationDays = e.DurationDays,
            AdDurationSeconds = e.AdDurationSeconds,
            Status = e.Status,
            AssignedStaffId = e.AssignedStaffId,
            AssignedStaffName = e.AssignedStaff != null ? e.AssignedStaff.FullName : null,
            SelectedTheatresSummary = string.Join(", ", e.EnquiryTheatres.Select(et => et.Theatre.Name)),
            LatestQuotationAmount = e.Quotations.OrderByDescending(q => q.CreatedAt).Select(q => (decimal?)q.Amount).FirstOrDefault(),
            Theatres = e.EnquiryTheatres.Select(et => new TheatreMiniDto
            {
                Id = et.Theatre.Id,
                TheatreCode = et.Theatre.TheatreCode,
                Name = et.Theatre.Name,
                CinemaChain = et.Theatre.CinemaChain,
                CityName = et.Theatre.City.Name,
                StateName = et.Theatre.State.Name
            }).ToList()
        });
    }
}
