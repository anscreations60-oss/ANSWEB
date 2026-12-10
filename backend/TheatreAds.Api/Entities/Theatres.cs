namespace TheatreAds.Api.Entities;

public class Theatre
{
    public int Id { get; set; }
    public string TheatreCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? CinemaChain { get; set; }
    public int StateId { get; set; }
    public int CityId { get; set; }
    public string Address { get; set; } = string.Empty;
    public string PinCode { get; set; } = string.Empty;
    public int NumberOfScreens { get; set; } = 1;
    public string? ContactPerson { get; set; }
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public State State { get; set; } = null!;
    public City City { get; set; } = null!;
    public ICollection<TheatreScreen> Screens { get; set; } = new List<TheatreScreen>();
    public ICollection<TheatreAdvertisingFormat> TheatreFormats { get; set; } = new List<TheatreAdvertisingFormat>();
    public ICollection<EnquiryTheatre> EnquiryTheatres { get; set; } = new List<EnquiryTheatre>();
}

public class TheatreScreen
{
    public int Id { get; set; }
    public int TheatreId { get; set; }
    public string ScreenName { get; set; } = string.Empty;
    public int SeatingCapacity { get; set; }
    public string? ScreenType { get; set; } // 2D, 3D, IMAX, 4DX, Dolby Atmos
    public bool IsActive { get; set; } = true;

    public Theatre Theatre { get; set; } = null!;
}

public class AdvertisingFormat
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconName { get; set; }
    public string? SampleImageUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<TheatreAdvertisingFormat> TheatreFormats { get; set; } = new List<TheatreAdvertisingFormat>();
    public ICollection<Enquiry> Enquiries { get; set; } = new List<Enquiry>();
}

public class TheatreAdvertisingFormat
{
    public int Id { get; set; }
    public int TheatreId { get; set; }
    public int AdvertisingFormatId { get; set; }

    public Theatre Theatre { get; set; } = null!;
    public AdvertisingFormat AdvertisingFormat { get; set; } = null!;
}
