namespace TheatreAds.Api.Entities;

public class State
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<City> Cities { get; set; } = new List<City>();
    public ICollection<Theatre> Theatres { get; set; } = new List<Theatre>();
    public ICollection<Enquiry> Enquiries { get; set; } = new List<Enquiry>();
}

public class City
{
    public int Id { get; set; }
    public int StateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public State State { get; set; } = null!;
    public ICollection<Theatre> Theatres { get; set; } = new List<Theatre>();
    public ICollection<Enquiry> Enquiries { get; set; } = new List<Enquiry>();
}
