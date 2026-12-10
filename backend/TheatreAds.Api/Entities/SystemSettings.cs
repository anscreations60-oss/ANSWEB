namespace TheatreAds.Api.Entities;

public class EmailSetting
{
    public int Id { get; set; }
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string SenderName { get; set; } = "CineReach Media";
    public string SenderEmail { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string EncryptedPassword { get; set; } = string.Empty;
    public string AdminNotificationEmail { get; set; } = string.Empty;
    public bool SendCustomerAcknowledgement { get; set; } = true;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class AdminActivityLog
{
    public int Id { get; set; }
    public string ActorName { get; set; } = string.Empty;
    public string ActorRole { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? Details { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class SiteSetting
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = "CineReach Media Pvt. Ltd.";
    public string OfficeTitle { get; set; } = "Head Office";
    public string AddressLine { get; set; } = "402, Pinnacle Business Park, Andheri West, Mumbai, Maharashtra 400053";
    public string ShortAddress { get; set; } = "Andheri West, Mumbai 400053, India";
    public string Phone { get; set; } = "+91 22 4090 8800";
    public string? AlternatePhone { get; set; } = "1800 102 4499";
    public string ContactEmail { get; set; } = "enquiries@cinereachmedia.in";
    public string? ContactPointName { get; set; } = "Sales & Agency Desk";
    public string? BusinessHours { get; set; } = "Mon – Sat, 9:30 AM – 7:00 PM IST";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
