using AnimalHelp.API.Enums;
using Microsoft.AspNetCore.Http;

namespace AnimalHelp.API.DTOs {
  public class CreateAnimalRequestDto {
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Location { get; set; }
    public AnimalType AnimalType { get; set; }
    public AnimalCondition Condition { get; set; }
    public UrgencyLevel UrgencyLevel { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? Address { get; set; }
    public string? Region { get; set; }
    public string? PhotoUrl { get; set; }
    public int CreatedByUserId { get; set; }
    public IFormFile? Photo { get; set; }
  }
}