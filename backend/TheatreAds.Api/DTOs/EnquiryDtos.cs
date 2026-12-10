using System.ComponentModel.DataAnnotations;

namespace TheatreAds.Api.DTOs;

public class PublicStatsDto
{
    public int TotalTheatres { get; set; }
    public int TotalCities { get; set; }
    public int TotalStates { get; set; }
    public int TotalFormats { get; set; }
    public int TotalScreens { get; set; }
}

public class CreateEnquiryRequest
{
    [Required, MaxLength(200)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, MaxLength(25)]
    public string MobileNumber { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public DateTime CampaignFromDate { get; set; }

    [Required]
    public DateTime CampaignToDate { get; set; }

    [Required]
    public int StateId { get; set; }

    [Required]
    public int CityId { get; set; }

    [Required, MinLength(1, ErrorMessage = "Please select at least one theatre.")]
    public List<int> TheatreIds { get; set; } = new();

    public int? AdvertisingFormatId { get; set; }

    [Range(10, 300)]
    public int? AdDurationSeconds { get; set; }

    [MaxLength(2000)]
    public string? Message { get; set; }

    // Honeypot anti-spam field; must remain empty
    public string? Website { get; set; }
}

public class EnquiryCreatedResponse
{
    public string EnquiryCode { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public int? AdDurationSeconds { get; set; }
    public string LoginUserId { get; set; } = string.Empty;
    public string DefaultPassword { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool AdminEmailSent { get; set; }
    public bool CustomerEmailSent { get; set; }
}

public class EnquiryListItemDto
{
    public int Id { get; set; }
    public string EnquiryCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int StateId { get; set; }
    public string StateName { get; set; } = string.Empty;
    public int CityId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string SelectedTheatresSummary { get; set; } = string.Empty;
    public List<TheatreMiniDto> Theatres { get; set; } = new();
    public int AdvertisingFormatId { get; set; }
    public string AdvertisingFormatName { get; set; } = string.Empty;
    public DateTime CampaignFromDate { get; set; }
    public DateTime CampaignToDate { get; set; }
    public int DurationDays { get; set; }
    public int? AdDurationSeconds { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? AssignedStaffId { get; set; }
    public string? AssignedStaffName { get; set; }
    public decimal? LatestQuotationAmount { get; set; }
}

public class TheatreMiniDto
{
    public int Id { get; set; }
    public string TheatreCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? CinemaChain { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string StateName { get; set; } = string.Empty;
}

public class EnquiryDetailDto : EnquiryListItemDto
{
    public string? Message { get; set; }
    public string? InvoiceAddress { get; set; }
    public string? GstNumber { get; set; }
    public string? GstCompanyName { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<EnquiryRemarkDto> Remarks { get; set; } = new();
    public List<QuotationDto> Quotations { get; set; } = new();
}

public class CustomerProfileDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string? InvoiceAddress { get; set; }
    public string? GstNumber { get; set; }
    public string? GstCompanyName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int TotalEnquiries { get; set; }
    public DateTime? LastEnquiryAt { get; set; }
}

public class UpdateCustomerProfileRequest
{
    [Required, MaxLength(200)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? CompanyName { get; set; }

    [MaxLength(500)]
    public string? InvoiceAddress { get; set; }

    [MaxLength(30)]
    public string? GstNumber { get; set; }

    [MaxLength(200)]
    public string? GstCompanyName { get; set; }
}

public class CustomerEnquiryDto
{
    public int Id { get; set; }
    public string EnquiryCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string StateName { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string SelectedTheatresSummary { get; set; } = string.Empty;
    public List<TheatreMiniDto> Theatres { get; set; } = new();
    public DateTime CampaignFromDate { get; set; }
    public DateTime CampaignToDate { get; set; }
    public int DurationDays { get; set; }
    public int? AdDurationSeconds { get; set; }
    public string? Message { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<QuotationDto> Quotations { get; set; } = new();
}

public class EnquiryRemarkDto
{
    public int Id { get; set; }
    public string RemarkText { get; set; } = string.Empty;
    public string CreatedByName { get; set; } = string.Empty;
    public string CreatedByRole { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class QuotationDto
{
    public int Id { get; set; }
    public string QuotationNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "INR";
    public string? PdfFilePath { get; set; }
    public string? Notes { get; set; }
    public bool IsSentToCustomer { get; set; }
    public DateTime? SentAt { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class UpdateEnquiryStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}

public class AssignEnquiryRequest
{
    public int? StaffUserId { get; set; }
}

public class AddRemarkRequest
{
    [Required, MaxLength(2000)]
    public string RemarkText { get; set; } = string.Empty;
}

public class CreateQuotationRequest
{
    [Required, Range(1, 999999999)]
    public decimal Amount { get; set; }

    [MaxLength(1500)]
    public string? Notes { get; set; }
}
