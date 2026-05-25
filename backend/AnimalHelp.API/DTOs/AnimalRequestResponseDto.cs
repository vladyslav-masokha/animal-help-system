using AnimalHelp.API.Enums;

namespace AnimalHelp.API.DTOs {
  public class AnimalRequestResponseDto {
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public AnimalType AnimalType { get; set; }
    public AnimalCondition Condition { get; set; }
    public RequestStatus Status { get; set; }
    public UrgencyLevel UrgencyLevel { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? Address { get; set; }
    public string? PhotoUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssignedVolunteerId { get; set; }
    public int? ShelterId { get; set; }
  }
}