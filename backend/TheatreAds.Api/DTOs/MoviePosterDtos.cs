using System.ComponentModel.DataAnnotations;

namespace TheatreAds.Api.DTOs;

public class MoviePosterDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; }
    public string? Language { get; set; }
    public string? Genre { get; set; }
    public string? Description { get; set; }
    public string? PosterUrl { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpsertMoviePosterRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public DateTime ReleaseDate { get; set; }

    [MaxLength(80)]
    public string? Language { get; set; }

    [MaxLength(100)]
    public string? Genre { get; set; }

    [MaxLength(600)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? PosterUrl { get; set; }

    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; } = 0;
}
