using AnimalHelp.API.Data;
using AnimalHelp.API.Enums;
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