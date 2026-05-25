using AnimalHelp.API.Enums;

namespace AnimalHelp.API.DTOs {
  public class MapRequestDto {
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public AnimalType AnimalType { get; set; }
    public RequestStatus Status { get; set; }
    public UrgencyLevel UrgencyLevel { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? Address { get; set; }
  }
}