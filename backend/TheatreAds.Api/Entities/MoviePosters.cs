namespace TheatreAds.Api.Entities;

public class MoviePoster
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; }
    public string? Language { get; set; }
    public string? Genre { get; set; }
    public string? Description { get; set; }
    public string? PosterUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
