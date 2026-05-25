using AnimalHelp.API.Enums;

namespace AnimalHelp.API.DTOs {
  public class UpdateRequestStatusDto {
    public RequestStatus NewStatus { get; set; }
    public int? ChangedByUserId { get; set; }
    public string? Comment { get; set; }
  }
}