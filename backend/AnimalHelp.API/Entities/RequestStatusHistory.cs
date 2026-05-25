using AnimalHelp.API.Enums;

namespace AnimalHelp.API.Entities {
  public class RequestStatusHistory {
    public int Id { get; set; }

    public int AnimalRequestId { get; set; }

    public AnimalRequest AnimalRequest { get; set; } = null!;

    public RequestStatus? OldStatus { get; set; }

    public RequestStatus NewStatus { get; set; }

    public int ChangedByUserId { get; set; }

    public User ChangedByUser { get; set; } = null!;

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    public string? Comment { get; set; }
  }
}
