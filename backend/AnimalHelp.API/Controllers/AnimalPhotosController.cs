using AnimalHelp.API.Data;
using AnimalHelp.API.DTOs;
using AnimalHelp.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalHelp.API.Controllers {
  [ApiController]
  [Route("api/[controller]")]
  public class AnimalPhotosController : ControllerBase {
    private readonly AppDbContext _context;

    public AnimalPhotosController (AppDbContext context) {
      _context = context;
    }

    [HttpGet("{requestId}")]
    public async Task<ActionResult<IEnumerable<AnimalPhotoResponseDto>>> GetByRequestId (int requestId) {
      var photos = await _context.AnimalPhotos
          .Where(p => p.AnimalRequestId == requestId)
          .Select(p => new AnimalPhotoResponseDto {
            Id = p.Id,
            AnimalRequestId = p.AnimalRequestId,
            ImageUrl = p.ImageUrl,
            UploadedAt = p.UploadedAt
          })
          .ToListAsync();

      return Ok(photos);
    }

    [HttpPost]
    public async Task<ActionResult<AnimalPhotoResponseDto>> Create (CreateAnimalPhotoDto dto) {
      var requestExists = await _context.AnimalRequests.AnyAsync(r => r.Id == dto.AnimalRequestId);
      if (!requestExists)
        return BadRequest("Animal request not found.");

      var photo = new AnimalPhoto {
        AnimalRequestId = dto.AnimalRequestId,
        ImageUrl = dto.ImageUrl,
        UploadedAt = DateTime.UtcNow
      };

      _context.AnimalPhotos.Add(photo);
      await _context.SaveChangesAsync();

      var response = new AnimalPhotoResponseDto {
        Id = photo.Id,
        AnimalRequestId = photo.AnimalRequestId,
        ImageUrl = photo.ImageUrl,
        UploadedAt = photo.UploadedAt
      };

      return CreatedAtAction(nameof(GetByRequestId), new { requestId = photo.AnimalRequestId }, response);
    }
  }
}