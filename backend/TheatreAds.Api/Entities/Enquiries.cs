namespace TheatreAds.Api.Entities;

public class Customer
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string? InvoiceAddress { get; set; }
    public string? GstNumber { get; set; }
    public string? GstCompanyName { get; set; }
    public string? PasswordHash { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Enquiry> Enquiries { get; set; } = new List<Enquiry>();
}

public class Enquiry
{
    public int Id { get; set; }
    public string EnquiryCode { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public int StateId { get; set; }
    public int CityId { get; set; }
    public int AdvertisingFormatId { get; set; }
    public DateTime CampaignFromDate { get; set; }
    public DateTime CampaignToDate { get; set; }
    public int DurationDays { get; set; }
    public int? AdDurationSeconds { get; set; }
    public string? Message { get; set; }
    public string Status { get; set; } = "New";
    public int? AssignedStaffId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Customer Customer { get; set; } = null!;
    public State State { get; set; } = null!;
    public City City { get; set; } = null!;
    public AdvertisingFormat AdvertisingFormat { get; set; } = null!;
    public StaffUser? AssignedStaff { get; set; }
    public ICollection<EnquiryTheatre> EnquiryTheatres { get; set; } = new List<EnquiryTheatre>();
    public ICollection<EnquiryRemark> Remarks { get; set; } = new List<EnquiryRemark>();
    public ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();
}

public class EnquiryTheatre
{
    public int Id { get; set; }
    public int EnquiryId { get; set; }
    public int TheatreId { get; set; }

    public Enquiry Enquiry { get; set; } = null!;
    public Theatre Theatre { get; set; } = null!;
}

public class EnquiryRemark
{
    public int Id { get; set; }
    public int EnquiryId { get; set; }
    public string RemarkText { get; set; } = string.Empty;
    public string CreatedByName { get; set; } = string.Empty;
    public string CreatedByRole { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Enquiry Enquiry { get; set; } = null!;
}

public class Quotation
{
    public int Id { get; set; }
    public int EnquiryId { get; set; }
    public string QuotationNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "INR";
    public string? PdfFilePath { get; set; }
    public string? Notes { get; set; }
    public bool IsSentToCustomer { get; set; }
    public DateTime? SentAt { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Enquiry Enquiry { get; set; } = null!;
}
