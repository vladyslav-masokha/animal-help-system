using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AnimalHelp.API.Entities;
using Microsoft.IdentityModel.Tokens;

namespace AnimalHelp.API.Services {
  public class JwtService {
    private readonly IConfiguration _configuration;

    public JwtService (IConfiguration configuration) {
      _configuration = configuration;
    }

    public (string Token, DateTime ExpiresAt) GenerateToken (User user) {
      var jwtSettings = _configuration.GetSection("Jwt");

      var key = jwtSettings["Key"] ?? throw new InvalidOperationException("JWT Key is missing.");
      var issuer = jwtSettings["Issuer"] ?? throw new InvalidOperationException("JWT Issuer is missing.");
      var audience = jwtSettings["Audience"] ?? throw new InvalidOperationException("JWT Audience is missing.");
      var expiresInMinutes = int.Parse(jwtSettings["ExpiresInMinutes"] ?? "120");

      var claims = new List<Claim>
      {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

      var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
      var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

      var expiresAt = DateTime.UtcNow.AddMinutes(expiresInMinutes);

      var token = new JwtSecurityToken(
          issuer: issuer,
          audience: audience,
          claims: claims,
          expires: expiresAt,
          signingCredentials: credentials
      );

      var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

      return (tokenString, expiresAt);
    }
  }
}