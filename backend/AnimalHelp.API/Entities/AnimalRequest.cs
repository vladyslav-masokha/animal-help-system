using AnimalHelp.API.Enums;

namespace AnimalHelp.API.Entities {
  public class AnimalRequest {
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public AnimalType AnimalType { get; set; }

    public AnimalCondition Condition { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.New;

    public UrgencyLevel UrgencyLevel { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public int CreatedByUserId { get; set; }

    public User CreatedByUser { get; set; } = null!;

    public int? AssignedVolunteerId { get; set; }

    public User? AssignedVolunteer { get; set; }

    public int? ShelterId { get; set; }

    public Shelter? Shelter { get; set; }

    public ICollection<AnimalPhoto> Photos { get; set; } = new List<AnimalPhoto>();

    public ICollection<RequestStatusHistory> StatusHistory { get; set; } = new List<RequestStatusHistory>();
    public string? PhotoUrl { get; set; }
  }
}
