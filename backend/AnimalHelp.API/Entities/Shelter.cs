namespace AnimalHelp.API.Entities {
  public class Shelter {
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string Address { get; set; } = null!;

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public int Capacity { get; set; }

    public int FreePlaces { get; set; }

    public string? ContactPhone { get; set; }

    public bool Verified { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<AnimalRequest> AnimalRequests { get; set; } = new List<AnimalRequest>();
  }
}
