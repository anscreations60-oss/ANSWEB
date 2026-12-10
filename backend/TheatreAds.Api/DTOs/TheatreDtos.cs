using System.ComponentModel.DataAnnotations;

namespace TheatreAds.Api.DTOs;

public class AdvertisingFormatDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconName { get; set; }
    public string? SampleImageUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public int TheatreCount { get; set; }
}

public class CreateFormatRequest
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(600)]
    public string? Description { get; set; }

    [MaxLength(80)]
    public string? IconName { get; set; }

    [MaxLength(500)]
    public string? SampleImageUrl { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class TheatreScreenDto
{
    public int Id { get; set; }
    public int TheatreId { get; set; }
    public string ScreenName { get; set; } = string.Empty;
    public int SeatingCapacity { get; set; }
    public string? ScreenType { get; set; }
    public bool IsActive { get; set; }
}

public class UpsertScreenRequest
{
    [Required, MaxLength(100)]
    public string ScreenName { get; set; } = string.Empty;

    [Range(1, 5000)]
    public int SeatingCapacity { get; set; } = 200;

    [MaxLength(50)]
    public string? ScreenType { get; set; }

    public bool IsActive { get; set; } = true;
}

public class TheatreDto
{
    public int Id { get; set; }
    public string TheatreCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? CinemaChain { get; set; }
    public int StateId { get; set; }
    public string StateName { get; set; } = string.Empty;
    public int CityId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PinCode { get; set; } = string.Empty;
    public int NumberOfScreens { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<AdvertisingFormatDto> Formats { get; set; } = new();
    public List<TheatreScreenDto> Screens { get; set; } = new();
}

public class UpsertTheatreRequest
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? CinemaChain { get; set; }

    [Required]
    public int StateId { get; set; }

    [Required]
    public int CityId { get; set; }

    [Required, MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(15)]
    public string PinCode { get; set; } = string.Empty;

    [Range(1, 50)]
    public int NumberOfScreens { get; set; } = 1;

    [MaxLength(150)]
    public string? ContactPerson { get; set; }

    [MaxLength(25)]
    public string? ContactNumber { get; set; }

    [EmailAddress, MaxLength(200)]
    public string? Email { get; set; }

    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public List<int> FormatIds { get; set; } = new();
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / Math.Max(1, PageSize));
}

public class BulkUploadResultDto
{
    public int TotalRows { get; set; }
    public int ImportedCount { get; set; }
    public int SkippedCount { get; set; }
    public List<string> Errors { get; set; } = new();
}
