using AnimalHelp.API.Data;
using AnimalHelp.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalHelp.API.Controllers {
  [ApiController]
  [Route("api/[controller]")]
  public class MapController : ControllerBase {
    private readonly AppDbContext _context;

    public MapController (AppDbContext context) {
      _context = context;
    }

    [HttpGet("requests")]
    public async Task<ActionResult<IEnumerable<MapRequestDto>>> GetRequests () {
      var requests = await _context.AnimalRequests
          .Where(r => r.Latitude != null && r.Longitude != null)
          .Select(r => new MapRequestDto {
            Id = r.Id,
            Title = r.Title,
            AnimalType = r.AnimalType,
            Status = r.Status,
            UrgencyLevel = r.UrgencyLevel,
            Latitude = r.Latitude,
            Longitude = r.Longitude,
            Address = r.Address
          })
          .ToListAsync();

      return Ok(requests);
    }

    [HttpGet("shelters")]
    public async Task<ActionResult<IEnumerable<MapShelterDto>>> GetShelters () {
      var shelters = await _context.Shelters
          .Where(s => s.Latitude != null && s.Longitude != null)
          .Select(s => new MapShelterDto {
            Id = s.Id,
            Name = s.Name,
            Latitude = s.Latitude,
            Longitude = s.Longitude,
            Address = s.Address,
            FreePlaces = s.FreePlaces,
            Verified = s.Verified
          })
          .ToListAsync();

      return Ok(shelters);
    }
  }
}