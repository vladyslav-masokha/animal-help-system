using AnimalHelp.API.Enums;

namespace AnimalHelp.API.DTOs {
  public class RegisterDto {
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? Phone { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public string? Region { get; set; }
  }
}