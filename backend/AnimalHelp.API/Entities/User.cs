using AnimalHelp.API.Enums;

namespace AnimalHelp.API.Entities {
  public class User {
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? Phone { get; set; }

    public UserRole Role { get; set; } = UserRole.User;

    public string? Region { get; set; }

    public byte[]? AvatarImage { get; set; }

    public string? AvatarContentType { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<AnimalRequest> CreatedRequests { get; set; } = new List<AnimalRequest>();

    public ICollection<AnimalRequest> AssignedRequests { get; set; } = new List<AnimalRequest>();

    public ICollection<RequestStatusHistory> StatusChanges { get; set; } = new List<RequestStatusHistory>();
  }
}
