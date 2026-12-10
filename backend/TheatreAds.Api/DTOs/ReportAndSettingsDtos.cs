using System.ComponentModel.DataAnnotations;

namespace TheatreAds.Api.DTOs;

public class DashboardSummaryDto
{
    public int TotalTheatres { get; set; }
    public int ActiveTheatres { get; set; }
    public int TotalStates { get; set; }
    public int TotalCities { get; set; }
    public int TotalEnquiries { get; set; }
    public int NewEnquiries { get; set; }
    public int PendingEnquiries { get; set; }
    public int CompletedEnquiries { get; set; }
    public List<EnquiryListItemDto> RecentEnquiries { get; set; } = new();
    public List<StatusCountDto> EnquiriesByStatus { get; set; } = new();
}

public class StatusCountDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class EmailSettingDto
{
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public bool EnableSsl { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string SenderEmail { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public bool HasPassword { get; set; }
    public string AdminNotificationEmail { get; set; } = string.Empty;
    public bool SendCustomerAcknowledgement { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UpdateEmailSettingRequest
{
    [Required, MaxLength(200)]
    public string SmtpHost { get; set; } = string.Empty;

    [Range(1, 65535)]
    public int SmtpPort { get; set; } = 587;

    public bool EnableSsl { get; set; } = true;

    [Required, MaxLength(150)]
    public string SenderName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string SenderEmail { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Username { get; set; } = string.Empty;

    public string? Password { get; set; }

    [Required, EmailAddress, MaxLength(200)]
    public string AdminNotificationEmail { get; set; } = string.Empty;

    public bool SendCustomerAcknowledgement { get; set; } = true;
}

public class TestEmailRequest
{
    [Required, EmailAddress]
    public string RecipientEmail { get; set; } = string.Empty;
}

public class ActivityLogDto
{
    public int Id { get; set; }
    public string ActorName { get; set; } = string.Empty;
    public string ActorRole { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? Details { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ReportRowDto
{
    public Dictionary<string, object?> Columns { get; set; } = new();
}

public class ReportResultDto
{
    public string ReportTitle { get; set; } = string.Empty;
    public List<string> Headers { get; set; } = new();
    public List<List<string>> Rows { get; set; } = new();
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}

public class SiteSettingDto
{
    public string CompanyName { get; set; } = string.Empty;
    public string OfficeTitle { get; set; } = string.Empty;
    public string AddressLine { get; set; } = string.Empty;
    public string ShortAddress { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? AlternatePhone { get; set; }
    public string ContactEmail { get; set; } = string.Empty;
    public string? ContactPointName { get; set; }
    public string? BusinessHours { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UpdateSiteSettingRequest
{
    [Required, MaxLength(150)]
    public string CompanyName { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string OfficeTitle { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string AddressLine { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    public string ShortAddress { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? AlternatePhone { get; set; }

    [Required, EmailAddress, MaxLength(200)]
    public string ContactEmail { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? ContactPointName { get; set; }

    [MaxLength(150)]
    public string? BusinessHours { get; set; }
}
