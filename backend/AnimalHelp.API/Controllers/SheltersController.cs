using AnimalHelp.API.Data;
using AnimalHelp.API.DTOs;
using AnimalHelp.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalHelp.API.Controllers {
  [ApiController]
  [Route("api/[controller]")]
  public class SheltersController : ControllerBase {
    private readonly AppDbContext _context;

    public SheltersController (AppDbContext context) {
      _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShelterResponseDto>>> GetAll () {
      var shelters = await _context.Shelters
          .Select(s => new ShelterResponseDto {
            Id = s.Id,
            Name = s.Name,
            Description = s.Description,
            Address = s.Address,
            Latitude = s.Latitude,
            Longitude = s.Longitude,
            Capacity = s.Capacity,
            FreePlaces = s.FreePlaces,
            ContactPhone = s.ContactPhone,
            Verified = s.Verified,
            CreatedAt = s.CreatedAt
          })
          .ToListAsync();

      return Ok(shelters);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ShelterResponseDto>> GetById (int id) {
      var shelter = await _context.Shelters.FindAsync(id);

      if (shelter == null)
        return NotFound();

      var response = new ShelterResponseDto {
        Id = shelter.Id,
        Name = shelter.Name,
        Description = shelter.Description,
        Address = shelter.Address,
        Latitude = shelter.Latitude,
        Longitude = shelter.Longitude,
        Capacity = shelter.Capacity,
        FreePlaces = shelter.FreePlaces,
        ContactPhone = shelter.ContactPhone,
        Verified = shelter.Verified,
        CreatedAt = shelter.CreatedAt
      };

      return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<ShelterResponseDto>> Create (CreateShelterDto dto) {
      var shelter = new Shelter {
        Name = dto.Name,
        Description = dto.Description,
        Address = dto.Address,
        Latitude = dto.Latitude,
        Longitude = dto.Longitude,
        Capacity = dto.Capacity,
        FreePlaces = dto.FreePlaces,
        ContactPhone = dto.ContactPhone,
        Verified = false,
        CreatedAt = DateTime.UtcNow
      };

      _context.Shelters.Add(shelter);
      await _context.SaveChangesAsync();

      var response = new ShelterResponseDto {
        Id = shelter.Id,
        Name = shelter.Name,
        Description = shelter.Description,
        Address = shelter.Address,
        Latitude = shelter.Latitude,
        Longitude = shelter.Longitude,
        Capacity = shelter.Capacity,
        FreePlaces = shelter.FreePlaces,
        ContactPhone = shelter.ContactPhone,
        Verified = shelter.Verified,
        CreatedAt = shelter.CreatedAt
      };

      return CreatedAtAction(nameof(GetById), new { id = shelter.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update (int id, UpdateShelterDto dto) {
      var shelter = await _context.Shelters.FindAsync(id);

      if (shelter == null)
        return NotFound();

      shelter.Name = dto.Name;
      shelter.Description = dto.Description;
      shelter.Address = dto.Address;
      shelter.Latitude = dto.Latitude;
      shelter.Longitude = dto.Longitude;
      shelter.Capacity = dto.Capacity;
      shelter.FreePlaces = dto.FreePlaces;
      shelter.ContactPhone = dto.ContactPhone;
      shelter.Verified = dto.Verified;

      await _context.SaveChangesAsync();

      return NoContent();
    }
  }
}