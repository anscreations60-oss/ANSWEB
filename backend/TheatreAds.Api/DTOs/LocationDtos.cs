using System.ComponentModel.DataAnnotations;

namespace TheatreAds.Api.DTOs;

public class StateDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public bool IsActive { get; set; }
    public int CityCount { get; set; }
    public int TheatreCount { get; set; }
}

public class CreateStateRequest
{
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(10)]
    public string? Code { get; set; }

    public bool IsActive { get; set; } = true;
}

public class CityDto
{
    public int Id { get; set; }
    public int StateId { get; set; }
    public string StateName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int TheatreCount { get; set; }
}

public class CreateCityRequest
{
    [Required]
    public int StateId { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
