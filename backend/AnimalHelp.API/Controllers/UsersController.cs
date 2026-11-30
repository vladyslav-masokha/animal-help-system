using System.Security.Claims;
using AnimalHelp.API.Data;
using AnimalHelp.API.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalHelp.API.Controllers {
  [ApiController]
  [Route("api/[controller]")]
  public class UsersController : ControllerBase {
    private readonly AppDbContext _context;

    public UsersController (AppDbContext context) {
      _context = context;
    }

    public class CreateUserDto {
      public string FullName { get; set; } = null!;
      public string Email { get; set; } = null!;
      public string Password { get; set; } = null!;
      public string? Phone { get; set; }
      public UserRole Role { get; set; } = UserRole.User;
      public string? Region { get; set; }
    }

    public class UserResponseDto {
      public int Id { get; set; }
      public string FullName { get; set; } = null!;
      public string Email { get; set; } = null!;
      public string? Phone { get; set; }
      public UserRole Role { get; set; }
      public string? Region { get; set; }
      public DateTime CreatedAt { get; set; }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAll () {
      var users = await _context.Users
          .Select(u => new UserResponseDto {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email,
            Phone = u.Phone,
            Role = u.Role,
            Region = u.Region,
            CreatedAt = u.CreatedAt
          })
          .ToListAsync();

      return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseDto>> GetById (int id) {
      var user = await _context.Users.FindAsync(id);

      if (user == null)
        return NotFound();

      var response = new UserResponseDto {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Phone = user.Phone,
        Role = user.Role,
        Region = user.Region,
        CreatedAt = user.CreatedAt
      };

      return Ok(response);
    }

    [Authorize]
    [HttpGet("me/avatar")]
    public async Task<IActionResult> GetMyAvatar () {
      var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
      if (!int.TryParse(userIdClaim, out var userId))
        return Unauthorized();

      var user = await _context.Users.FindAsync(userId);
      if (user?.AvatarImage == null)
        return NotFound();

      return File(user.AvatarImage, user.AvatarContentType ?? "application/octet-stream");
    }

    [Authorize]
    [HttpPut("me/avatar")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UpdateMyAvatar ([FromForm] IFormFile photo) {
      if (photo == null || photo.Length == 0)
        return BadRequest(new { message = "Оберіть зображення для аватара." });

      if (!photo.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        return BadRequest(new { message = "Можна завантажувати лише зображення." });

      const long maxPhotoSize = 5 * 1024 * 1024;
      if (photo.Length > maxPhotoSize)
        return BadRequest(new { message = "Розмір фото не повинен перевищувати 5 МБ." });

      var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
      if (!int.TryParse(userIdClaim, out var userId))
        return Unauthorized();

      var user = await _context.Users.FindAsync(userId);
      if (user == null)
        return NotFound();

      await using var stream = new MemoryStream();
      await photo.CopyToAsync(stream);

      user.AvatarImage = stream.ToArray();
      user.AvatarContentType = photo.ContentType;
      await _context.SaveChangesAsync();

      return NoContent();
    }

    [HttpPost]
    public async Task<ActionResult<UserResponseDto>> Create (CreateUserDto dto) {
      var emailExists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
      if (emailExists)
        return BadRequest("A user with this email already exists.");

      var user = new Entities.User {
        FullName = dto.FullName,
        Email = dto.Email,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
        Phone = dto.Phone,
        Role = dto.Role,
        Region = dto.Region,
        CreatedAt = DateTime.UtcNow
      };

      _context.Users.Add(user);
      await _context.SaveChangesAsync();

      var response = new UserResponseDto {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Phone = user.Phone,
        Role = user.Role,
        Region = user.Region,
        CreatedAt = user.CreatedAt
      };

      return CreatedAtAction(nameof(GetById), new { id = user.Id }, response);
    }
  }
}
