using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheatreAds.Api.Data;
using TheatreAds.Api.DTOs;
using TheatreAds.Api.Entities;
using TheatreAds.Api.Services;

namespace TheatreAds.Api.Controllers;

[ApiController]
[Route("api/public")]
public class PublicController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly EmailService _emailService;

    public PublicController(AppDbContext db, EmailService emailService)
    {
        _db = db;
        _emailService = emailService;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<PublicStatsDto>> GetStats()
    {
        var activeTheatres = _db.Theatres.Where(t => t.IsActive);

        return Ok(new PublicStatsDto
        {
            TotalTheatres = await activeTheatres.CountAsync(),
            TotalCities = await _db.Cities.CountAsync(c => c.IsActive && c.Theatres.Any(t => t.IsActive)),
            TotalStates = await _db.States.CountAsync(s => s.IsActive && s.Theatres.Any(t => t.IsActive)),
            TotalFormats = await _db.AdvertisingFormats.CountAsync(f => f.IsActive),
            TotalScreens = await activeTheatres.SumAsync(t => (int?)t.NumberOfScreens) ?? 0
        });
    }

    [HttpGet("site-settings")]
    public async Task<ActionResult<SiteSettingDto>> GetSiteSettings()
    {
        var s = await _db.SiteSettings.AsNoTracking().FirstOrDefaultAsync();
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

    [HttpGet("movie-posters")]
    public async Task<ActionResult<List<MoviePosterDto>>> GetMoviePosters()
    {
        var posters = await _db.MoviePosters
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.ReleaseDate)
            .Select(p => new MoviePosterDto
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
            })
            .ToListAsync();

        return Ok(posters);
    }

    [HttpGet("states")]
    public async Task<ActionResult<List<StateDto>>> GetStates()
    {
        var states = await _db.States
            .AsNoTracking()
            .Where(s => s.IsActive && s.Theatres.Any(t => t.IsActive))
            .OrderBy(s => s.Name)
            .Select(s => new StateDto
            {
                Id = s.Id,
                Name = s.Name,
                Code = s.Code,
                IsActive = s.IsActive,
                CityCount = s.Cities.Count(c => c.IsActive && c.Theatres.Any(t => t.IsActive)),
                TheatreCount = s.Theatres.Count(t => t.IsActive)
            })
            .ToListAsync();

        return Ok(states);
    }

    [HttpGet("cities")]
    public async Task<ActionResult<List<CityDto>>> GetCities([FromQuery] int? stateId)
    {
        var query = _db.Cities
            .AsNoTracking()
            .Include(c => c.State)
            .Where(c => c.IsActive && c.State.IsActive && c.Theatres.Any(t => t.IsActive));

        if (stateId.HasValue)
            query = query.Where(c => c.StateId == stateId.Value);

        var cities = await query
            .OrderBy(c => c.Name)
            .Select(c => new CityDto
            {
                Id = c.Id,
                StateId = c.StateId,
                StateName = c.State.Name,
                Name = c.Name,
                IsActive = c.IsActive,
                TheatreCount = c.Theatres.Count(t => t.IsActive)
            })
            .ToListAsync();

        return Ok(cities);
    }

    [HttpGet("cinema-chains")]
    public async Task<ActionResult<List<string>>> GetCinemaChains([FromQuery] int? stateId, [FromQuery] int? cityId)
    {
        var query = _db.Theatres
            .Where(t => t.IsActive && !string.IsNullOrEmpty(t.CinemaChain));

        if (stateId.HasValue) query = query.Where(t => t.StateId == stateId.Value);
        if (cityId.HasValue) query = query.Where(t => t.CityId == cityId.Value);

        var chains = await query
            .Select(t => t.CinemaChain!)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        return Ok(chains);
    }

    [HttpGet("formats")]
    public async Task<ActionResult<List<AdvertisingFormatDto>>> GetFormats()
    {
        var formats = await _db.AdvertisingFormats
            .Where(f => f.IsActive)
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
                TheatreCount = f.TheatreFormats.Count(tf => tf.Theatre.IsActive)
            })
            .ToListAsync();

        return Ok(formats);
    }

    [HttpGet("theatres")]
    public async Task<ActionResult<PagedResult<TheatreDto>>> SearchTheatres(
        [FromQuery] int? stateId,
        [FromQuery] int? cityId,
        [FromQuery] string? search,
        [FromQuery] string? cinemaChain,
        [FromQuery] int? formatId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Theatres
            .AsNoTracking()
            .Where(t => t.IsActive && t.State.IsActive && t.City.IsActive)
            .AsQueryable();

        if (stateId.HasValue)
            query = query.Where(t => t.StateId == stateId.Value);

        if (cityId.HasValue)
            query = query.Where(t => t.CityId == cityId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(t =>
                t.Name.ToLower().Contains(term) ||
                (t.CinemaChain != null && t.CinemaChain.ToLower().Contains(term)) ||
                t.Address.ToLower().Contains(term) ||
                t.City.Name.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(cinemaChain))
        {
            var chain = cinemaChain.Trim().ToLower();
            query = query.Where(t => t.CinemaChain != null && t.CinemaChain.ToLower() == chain);
        }

        if (formatId.HasValue)
            query = query.Where(t => t.TheatreFormats.Any(tf => tf.AdvertisingFormatId == formatId.Value));

        var total = await query.CountAsync();
        var items = await query
            .AsSplitQuery()
            .OrderBy(t => t.State.Name).ThenBy(t => t.City.Name).ThenBy(t => t.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TheatreDto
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
                ImageUrl = t.ImageUrl,
                IsActive = t.IsActive,
                CreatedAt = t.CreatedAt,
                Formats = t.TheatreFormats
                    .Where(tf => tf.AdvertisingFormat.IsActive)
                    .OrderBy(tf => tf.AdvertisingFormat.DisplayOrder)
                    .Select(tf => new AdvertisingFormatDto
                    {
                        Id = tf.AdvertisingFormat.Id,
                        Name = tf.AdvertisingFormat.Name,
                        IconName = tf.AdvertisingFormat.IconName
                    }).ToList()
            })
            .ToListAsync();

        return Ok(new PagedResult<TheatreDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpPost("enquiries")]
    public async Task<ActionResult<EnquiryCreatedResponse>> SubmitEnquiry([FromBody] CreateEnquiryRequest request)
    {
        // Honeypot check to block automated bots
        if (!string.IsNullOrWhiteSpace(request.Website))
            return BadRequest(new { message = "Invalid submission detected." });

        // Validate mobile number (Indian 10-digit or international 10-15 digits)
        var cleanedMobile = Regex.Replace(request.MobileNumber.Trim(), @"[\s\-\(\)]", "");
        if (!Regex.IsMatch(cleanedMobile, @"^(\+?91)?[6-9]\d{9}$|^\+?\d{10,15}$"))
            return BadRequest(new { message = "Please enter a valid 10-digit mobile number." });

        var fromDate = request.CampaignFromDate.Date;
        var toDate = request.CampaignToDate.Date;
        if (toDate < fromDate)
            return BadRequest(new { message = "Campaign End Date (To) must be on or after Start Date (From)." });

        int durationDays = (toDate - fromDate).Days + 1;

        var stateExists = await _db.States.AnyAsync(s => s.Id == request.StateId && s.IsActive);
        var cityExists = await _db.Cities.AnyAsync(c => c.Id == request.CityId && c.StateId == request.StateId && c.IsActive);
        if (!stateExists || !cityExists)
            return BadRequest(new { message = "Invalid State or City selection." });

        int resolvedFormatId;
        if (request.AdvertisingFormatId.HasValue && request.AdvertisingFormatId.Value > 0)
        {
            var formatExists = await _db.AdvertisingFormats.AnyAsync(f => f.Id == request.AdvertisingFormatId.Value && f.IsActive);
            if (!formatExists)
                return BadRequest(new { message = "Invalid Advertising Format selection." });
            resolvedFormatId = request.AdvertisingFormatId.Value;
        }
        else
        {
            var defaultFormat = await _db.AdvertisingFormats
                .Where(f => f.IsActive)
                .OrderBy(f => f.DisplayOrder)
                .FirstOrDefaultAsync();
            if (defaultFormat == null)
                return BadRequest(new { message = "No active advertising format configured." });
            resolvedFormatId = defaultFormat.Id;
        }

        int adSeconds = request.AdDurationSeconds ?? 10;

        var distinctTheatreIds = request.TheatreIds.Distinct().ToList();
        var validTheatres = await _db.Theatres
            .Where(t => distinctTheatreIds.Contains(t.Id) && t.IsActive)
            .Select(t => t.Id)
            .ToListAsync();

        if (validTheatres.Count == 0)
            return BadRequest(new { message = "Please select at least one active theatre." });

        // Duplicate / spam enquiry check (same email or mobile + format + dates within last 5 minutes)
        var spamWindow = DateTime.UtcNow.AddMinutes(-5);
        var emailLower = request.Email.Trim().ToLowerInvariant();
        var recentDuplicate = await _db.Enquiries
            .Include(e => e.Customer)
            .AnyAsync(e =>
                e.CreatedAt >= spamWindow &&
                (e.Customer.Email.ToLower() == emailLower || e.Customer.MobileNumber == cleanedMobile) &&
                e.AdvertisingFormatId == resolvedFormatId &&
                e.AdDurationSeconds == adSeconds &&
                e.CampaignFromDate == fromDate &&
                e.CampaignToDate == toDate);

        if (recentDuplicate)
            return Conflict(new { message = "A matching enquiry was just submitted. Please wait a few minutes before submitting again." });

        // Find or create Customer (User ID = MobileNumber, default Password = MobileNumber)
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.MobileNumber == cleanedMobile)
            ?? await _db.Customers.FirstOrDefaultAsync(c => c.Email.ToLower() == emailLower);

        if (customer == null)
        {
            customer = new Customer
            {
                CustomerName = request.CustomerName.Trim(),
                MobileNumber = cleanedMobile,
                Email = request.Email.Trim(),
                CompanyName = request.CustomerName.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(cleanedMobile)
            };
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
        }
        else
        {
            customer.CustomerName = request.CustomerName.Trim();
            customer.Email = request.Email.Trim();
            if (string.IsNullOrWhiteSpace(customer.PasswordHash))
                customer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(cleanedMobile);
            customer.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        // Generate unique EnquiryCode: ENQ-YYYYMMDD-XXXX
        var datePrefix = $"ENQ-{DateTime.UtcNow:yyyyMMdd}-";
        var todayCount = await _db.Enquiries.CountAsync(e => e.EnquiryCode.StartsWith(datePrefix));
        string enquiryCode;
        int seq = todayCount + 1;
        do
        {
            enquiryCode = $"{datePrefix}{seq:D4}";
            seq++;
        } while (await _db.Enquiries.AnyAsync(e => e.EnquiryCode == enquiryCode));

        var enquiry = new Enquiry
        {
            EnquiryCode = enquiryCode,
            CustomerId = customer.Id,
            StateId = request.StateId,
            CityId = request.CityId,
            AdvertisingFormatId = resolvedFormatId,
            CampaignFromDate = fromDate,
            CampaignToDate = toDate,
            DurationDays = durationDays,
            AdDurationSeconds = adSeconds,
            Message = request.Message?.Trim(),
            Status = "New",
            CreatedAt = DateTime.UtcNow
        };

        _db.Enquiries.Add(enquiry);
        await _db.SaveChangesAsync();

        foreach (var tid in validTheatres)
        {
            _db.EnquiryTheatres.Add(new EnquiryTheatre
            {
                EnquiryId = enquiry.Id,
                TheatreId = tid
            });
        }
        await _db.SaveChangesAsync();

        // Reload navigation properties for email template
        var fullEnquiry = await _db.Enquiries
            .Include(e => e.Customer)
            .Include(e => e.State)
            .Include(e => e.City)
            .Include(e => e.AdvertisingFormat)
            .Include(e => e.EnquiryTheatres).ThenInclude(et => et.Theatre).ThenInclude(t => t.City)
            .Include(e => e.EnquiryTheatres).ThenInclude(et => et.Theatre).ThenInclude(t => t.State)
            .FirstAsync(e => e.Id == enquiry.Id);

        var (adminSent, customerSent) = await _emailService.SendNewEnquiryNotificationsAsync(fullEnquiry);

        return Ok(new EnquiryCreatedResponse
        {
            EnquiryCode = enquiry.EnquiryCode,
            DurationDays = durationDays,
            AdDurationSeconds = adSeconds,
            LoginUserId = customer.MobileNumber,
            DefaultPassword = customer.MobileNumber,
            AdminEmailSent = adminSent,
            CustomerEmailSent = customerSent,
            Message = $"Thank you! Your rate enquiry ({enquiry.EnquiryCode}) for {adSeconds} sec spot over {durationDays} day(s) has been submitted successfully. Our media team will contact you shortly."
        });
    }
}
