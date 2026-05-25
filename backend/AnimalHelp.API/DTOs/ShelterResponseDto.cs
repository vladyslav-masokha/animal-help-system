namespace AnimalHelp.API.DTOs {
  public class ShelterResponseDto {
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string Address { get; set; } = null!;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int Capacity { get; set; }
    public int FreePlaces { get; set; }
    public string? ContactPhone { get; set; }
    public bool Verified { get; set; }
    public DateTime CreatedAt { get; set; }
  }
}