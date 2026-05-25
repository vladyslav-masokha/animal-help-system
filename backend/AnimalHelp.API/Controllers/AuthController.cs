using AnimalHelp.API.Data;
using AnimalHelp.API.DTOs;
using AnimalHelp.API.Entities;
using AnimalHelp.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalHelp.API.Controllers {
  [ApiController]
  [Route("api/[controller]")]
  public class AuthController : ControllerBase {
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;

    public AuthController (AppDbContext context, JwtService jwtService) {
      _context = context;
      _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register (RegisterDto dto) {
      var emailExists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
      if (emailExists)
        return BadRequest("A user with this email already exists.");

      var user = new User {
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

      var (token, expiresAt) = _jwtService.GenerateToken(user);

      var response = new AuthResponseDto {
        Token = token,
        ExpiresAt = expiresAt,
        UserId = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role.ToString()
      };

      return Ok(response);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login (LoginDto dto) {
      var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

      if (user == null)
        return Unauthorized("Invalid email or password.");

      var passwordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

      if (!passwordValid)
        return Unauthorized("Invalid email or password.");

      var (token, expiresAt) = _jwtService.GenerateToken(user);

      var response = new AuthResponseDto {
        Token = token,
        ExpiresAt = expiresAt,
        UserId = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role.ToString()
      };

      return Ok(response);
    }
  }
}