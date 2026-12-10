using Microsoft.EntityFrameworkCore;
using TheatreAds.Api.Data;
using TheatreAds.Api.DTOs;

namespace TheatreAds.Api.Services;

public class ReportService
{
    private readonly AppDbContext _db;

    public ReportService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ReportResultDto> GenerateReportAsync(string reportType, DateTime? fromDate = null, DateTime? toDate = null, int? stateId = null, int? cityId = null)
    {
        return reportType.ToLowerInvariant() switch
        {
            "state-theatres" => await GetStateWiseTheatresReportAsync(),
            "city-theatres" => await GetCityWiseTheatresReportAsync(stateId),
            "theatre-enquiries" => await GetTheatreWiseEnquiriesReportAsync(fromDate, toDate),
            "monthly-enquiries" => await GetMonthlyEnquiriesReportAsync(fromDate, toDate),
            "campaign-dates" => await GetCampaignDateReportAsync(fromDate, toDate),
            "enquiry-conversion" => await GetConversionReportAsync(fromDate, toDate),
            "customer-enquiries" => await GetCustomerWiseReportAsync(fromDate, toDate),
            _ => throw new ArgumentException($"Unknown report type: {reportType}")
        };
    }

    private async Task<ReportResultDto> GetStateWiseTheatresReportAsync()
    {
        var data = await _db.States
            .OrderBy(s => s.Name)
            .Select(s => new
            {
                s.Name,
                s.Code,
                ActiveCities = s.Cities.Count(c => c.IsActive),
                ActiveTheatres = s.Theatres.Count(t => t.IsActive),
                InactiveTheatres = s.Theatres.Count(t => !t.IsActive),
                TotalScreens = s.Theatres.Where(t => t.IsActive).Sum(t => (int?)t.NumberOfScreens) ?? 0
            })
            .ToListAsync();

        return new ReportResultDto
        {
            ReportTitle = "State-wise Theatre Availability Report",
            Headers = new() { "State", "Code", "Active Cities", "Active Theatres", "Inactive Theatres", "Total Screens" },
            Rows = data.Select(d => new List<string>
            {
                d.Name, d.Code ?? "-", d.ActiveCities.ToString(),
                d.ActiveTheatres.ToString(), d.InactiveTheatres.ToString(), d.TotalScreens.ToString()
            }).ToList()
        };
    }

    private async Task<ReportResultDto> GetCityWiseTheatresReportAsync(int? stateId)
    {
        var query = _db.Cities.Include(c => c.State).AsQueryable();
        if (stateId.HasValue) query = query.Where(c => c.StateId == stateId.Value);

        var data = await query
            .OrderBy(c => c.State.Name).ThenBy(c => c.Name)
            .Select(c => new
            {
                StateName = c.State.Name,
                CityName = c.Name,
                ActiveTheatres = c.Theatres.Count(t => t.IsActive),
                TotalTheatres = c.Theatres.Count(),
                TotalScreens = c.Theatres.Where(t => t.IsActive).Sum(t => (int?)t.NumberOfScreens) ?? 0
            })
            .ToListAsync();

        return new ReportResultDto
        {
            ReportTitle = "City-wise Theatre Availability Report",
            Headers = new() { "State", "City", "Active Theatres", "Total Theatres", "Total Screens" },
            Rows = data.Select(d => new List<string>
            {
                d.StateName, d.CityName, d.ActiveTheatres.ToString(), d.TotalTheatres.ToString(), d.TotalScreens.ToString()
            }).ToList()
        };
    }

    private async Task<ReportResultDto> GetTheatreWiseEnquiriesReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        var query = _db.EnquiryTheatres
            .Include(et => et.Theatre).ThenInclude(t => t.City)
            .Include(et => et.Theatre).ThenInclude(t => t.State)
            .Include(et => et.Enquiry)
            .AsQueryable();

        if (fromDate.HasValue) query = query.Where(et => et.Enquiry.CreatedAt >= fromDate.Value.Date);
        if (toDate.HasValue) query = query.Where(et => et.Enquiry.CreatedAt < toDate.Value.Date.AddDays(1));

        var raw = await query.ToListAsync();
        var grouped = raw
            .GroupBy(et => new { et.TheatreId, et.Theatre.TheatreCode, et.Theatre.Name, City = et.Theatre.City.Name, State = et.Theatre.State.Name })
            .Select(g => new
            {
                g.Key.TheatreCode,
                g.Key.Name,
                g.Key.City,
                g.Key.State,
                TotalEnquiries = g.Count(),
                Confirmed = g.Count(x => x.Enquiry.Status == "Confirmed" || x.Enquiry.Status == "Closed"),
                Pending = g.Count(x => x.Enquiry.Status == "New" || x.Enquiry.Status == "Contacted" || x.Enquiry.Status == "Proposal Sent" || x.Enquiry.Status == "Negotiation in Process")
            })
            .OrderByDescending(x => x.TotalEnquiries)
            .ToList();

        return new ReportResultDto
        {
            ReportTitle = "Theatre-wise Enquiry Report",
            Headers = new() { "Theatre Code", "Theatre Name", "City", "State", "Total Enquiries", "Confirmed/Closed", "Active/Pending" },
            Rows = grouped.Select(d => new List<string>
            {
                d.TheatreCode, d.Name, d.City, d.State,
                d.TotalEnquiries.ToString(), d.Confirmed.ToString(), d.Pending.ToString()
            }).ToList()
        };
    }

    private async Task<ReportResultDto> GetMonthlyEnquiriesReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        var query = _db.Enquiries.AsQueryable();
        if (fromDate.HasValue) query = query.Where(e => e.CreatedAt >= fromDate.Value.Date);
        if (toDate.HasValue) query = query.Where(e => e.CreatedAt < toDate.Value.Date.AddDays(1));

        var list = await query.ToListAsync();
        var grouped = list
            .GroupBy(e => new { e.CreatedAt.Year, e.CreatedAt.Month })
            .OrderByDescending(g => g.Key.Year).ThenByDescending(g => g.Key.Month)
            .Select(g => new
            {
                Period = $"{new DateTime(g.Key.Year, g.Key.Month, 1):MMM yyyy}",
                Total = g.Count(),
                NewCount = g.Count(x => x.Status == "New"),
                ProposalSent = g.Count(x => x.Status == "Proposal Sent" || x.Status == "Quotation Sent"),
                Confirmed = g.Count(x => x.Status == "Confirmed" || x.Status == "Closed"),
                NotInterested = g.Count(x => x.Status == "Not interested" || x.Status == "Rejected")
            })
            .ToList();

        return new ReportResultDto
        {
            ReportTitle = "Monthly Enquiry Summary Report",
            Headers = new() { "Month", "Total Enquiries", "New", "Proposal Sent", "Confirmed/Closed", "Not interested" },
            Rows = grouped.Select(d => new List<string>
            {
                d.Period, d.Total.ToString(), d.NewCount.ToString(),
                d.ProposalSent.ToString(), d.Confirmed.ToString(), d.NotInterested.ToString()
            }).ToList()
        };
    }

    private async Task<ReportResultDto> GetCampaignDateReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        var query = _db.Enquiries
            .Include(e => e.Customer)
            .Include(e => e.State)
            .Include(e => e.City)
            .Include(e => e.AdvertisingFormat)
            .Include(e => e.EnquiryTheatres).ThenInclude(et => et.Theatre)
            .AsQueryable();

        if (fromDate.HasValue) query = query.Where(e => e.CampaignToDate >= fromDate.Value.Date);
        if (toDate.HasValue) query = query.Where(e => e.CampaignFromDate <= toDate.Value.Date);

        var list = await query.OrderBy(e => e.CampaignFromDate).ToListAsync();

        return new ReportResultDto
        {
            ReportTitle = "Advertising Campaign Date Schedule Report",
            Headers = new() { "Enquiry ID", "Customer", "Location", "Format", "Theatres", "From Date", "To Date", "Days", "Status" },
            Rows = list.Select(e => new List<string>
            {
                e.EnquiryCode,
                e.Customer.CustomerName,
                $"{e.City.Name}, {e.State.Name}",
                e.AdvertisingFormat.Name,
                string.Join("; ", e.EnquiryTheatres.Select(et => et.Theatre.Name)),
                e.CampaignFromDate.ToString("dd MMM yyyy"),
                e.CampaignToDate.ToString("dd MMM yyyy"),
                e.DurationDays.ToString(),
                e.Status
            }).ToList()
        };
    }

    private async Task<ReportResultDto> GetConversionReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        var query = _db.Enquiries.Include(e => e.Quotations).AsQueryable();
        if (fromDate.HasValue) query = query.Where(e => e.CreatedAt >= fromDate.Value.Date);
        if (toDate.HasValue) query = query.Where(e => e.CreatedAt < toDate.Value.Date.AddDays(1));

        var list = await query.ToListAsync();
        int total = list.Count;

        var statuses = new[] { "New", "Contacted", "Proposal Sent", "Negotiation in Process", "Confirmed", "Closed", "Not interested" };
        var rows = statuses.Select(st =>
        {
            var matching = list.Where(e => e.Status == st).ToList();
            var pct = total > 0 ? Math.Round((double)matching.Count * 100 / total, 1) : 0;
            var totalQuoted = matching.SelectMany(e => e.Quotations).OrderByDescending(q => q.CreatedAt).FirstOrDefault()?.Amount ?? 0;
            return new List<string>
            {
                st,
                matching.Count.ToString(),
                $"{pct:0.0}%",
                matching.SelectMany(e => e.Quotations).Sum(q => q.Amount).ToString("N2")
            };
        }).ToList();

        return new ReportResultDto
        {
            ReportTitle = "Enquiry Conversion Funnel Report",
            Headers = new() { "Enquiry Status", "Count", "Share (%)", "Total Quoted Value (INR)" },
            Rows = rows
        };
    }

    private async Task<ReportResultDto> GetCustomerWiseReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        var query = _db.Customers
            .Include(c => c.Enquiries).ThenInclude(e => e.Quotations)
            .AsQueryable();

        var customers = await query.ToListAsync();
        var rows = customers
            .Select(c =>
            {
                var filtered = c.Enquiries.Where(e =>
                    (!fromDate.HasValue || e.CreatedAt >= fromDate.Value.Date) &&
                    (!toDate.HasValue || e.CreatedAt < toDate.Value.Date.AddDays(1))).ToList();

                return new
                {
                    c.CustomerName,
                    c.MobileNumber,
                    c.Email,
                    Total = filtered.Count,
                    Confirmed = filtered.Count(e => e.Status == "Confirmed" || e.Status == "Closed"),
                    LastEnquiry = filtered.OrderByDescending(e => e.CreatedAt).FirstOrDefault()?.CreatedAt
                };
            })
            .Where(x => x.Total > 0)
            .OrderByDescending(x => x.Total)
            .ToList();

        return new ReportResultDto
        {
            ReportTitle = "Customer-wise Enquiry Report",
            Headers = new() { "Customer / Company", "Mobile", "Email", "Total Enquiries", "Confirmed/Closed", "Latest Enquiry Date" },
            Rows = rows.Select(d => new List<string>
            {
                d.CustomerName, d.MobileNumber, d.Email,
                d.Total.ToString(), d.Confirmed.ToString(),
                d.LastEnquiry?.ToString("dd MMM yyyy") ?? "-"
            }).ToList()
        };
    }
}
