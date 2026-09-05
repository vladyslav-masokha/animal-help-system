using System.Security.Claims;
using AnimalHelp.API.Data;
using AnimalHelp.API.DTOs;
using AnimalHelp.API.Entities;
using AnimalHelp.API.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalHelp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnimalRequestsController : ControllerBase {
  private readonly AppDbContext _context;
  private readonly IWebHostEnvironment _environment;

  public AnimalRequestsController (AppDbContext context, IWebHostEnvironment environment) {
    _context = context;
    _environment = environment;
  }

  [HttpGet]
  public async Task<IActionResult> GetAll () {
    var requests = await _context.AnimalRequests
        .Include(r => r.CreatedByUser)
        .Include(r => r.AssignedVolunteer)
        .OrderByDescending(r => r.CreatedAt)
        .Select(r => new {
          id = r.Id,
          title = r.Title,
          description = r.Description,
          location = r.Address ?? string.Empty,
          animalType = r.AnimalType.ToString(),
          status = MapStatusToFrontend(r.Status),
          createdAt = r.CreatedAt,
          latitude = r.Latitude,
          longitude = r.Longitude,
          photoUrl = r.PhotoUrl,
          userName = r.CreatedByUser != null ? r.CreatedByUser.FullName : null,
          volunteerName = r.AssignedVolunteer != null ? r.AssignedVolunteer.FullName : null,
          region = r.CreatedByUser != null ? r.CreatedByUser.Region : null,
          condition = (int)r.Condition,
          urgencyLevel = (int)r.UrgencyLevel,
          address = r.Address,
          createdByUserId = r.CreatedByUserId,
          assignedVolunteerId = r.AssignedVolunteerId,
          shelterId = r.ShelterId,
          authorName = r.CreatedByUser != null ? r.CreatedByUser.FullName : null
        })
        .ToListAsync();

    return Ok(requests);
  }

  [HttpGet("{id:int}")]
  public async Task<IActionResult> GetById (int id) {
    var request = await _context.AnimalRequests
        .Include(r => r.CreatedByUser)
        .Include(r => r.AssignedVolunteer)
        .Where(r => r.Id == id)
        .Select(r => new {
          id = r.Id,
          title = r.Title,
          description = r.Description,
          location = r.Address ?? string.Empty,
          animalType = r.AnimalType.ToString(),
          status = MapStatusToFrontend(r.Status),
          createdAt = r.CreatedAt,
          latitude = r.Latitude,
          longitude = r.Longitude,
          photoUrl = r.PhotoUrl,
          userName = r.CreatedByUser != null ? r.CreatedByUser.FullName : null,
          volunteerName = r.AssignedVolunteer != null ? r.AssignedVolunteer.FullName : null,
          region = r.CreatedByUser != null ? r.CreatedByUser.Region : null,
          condition = (int)r.Condition,
          urgencyLevel = (int)r.UrgencyLevel,
          address = r.Address,
          createdByUserId = r.CreatedByUserId,
          assignedVolunteerId = r.AssignedVolunteerId,
          shelterId = r.ShelterId,
          authorName = r.CreatedByUser != null ? r.CreatedByUser.FullName : null
        })
        .FirstOrDefaultAsync();

    if (request == null)
      return NotFound(new { message = "Заявку не знайдено." });

    return Ok(request);
  }

  [Authorize]
  [HttpPost]
  [Consumes("multipart/form-data")]
  public async Task<IActionResult> Create ([FromForm] CreateAnimalRequestDto dto) {
    if (string.IsNullOrWhiteSpace(dto.Title))
      return BadRequest(new { message = "Поле Title є обов’язковим." });

    if (string.IsNullOrWhiteSpace(dto.Description))
      return BadRequest(new { message = "Поле Description є обов’язковим." });

    var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (!int.TryParse(userIdClaim, out var userId))
      return Unauthorized(new { message = "Некоректний токен користувача." });

    var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
    if (user == null)
      return Unauthorized(new { message = "Користувача не знайдено." });

    string? photoUrl = null;
    if (dto.Photo is { Length: > 0 }) {
      if (!dto.Photo.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        return BadRequest(new { message = "Можна завантажувати лише зображення." });

      const long maxPhotoSize = 5 * 1024 * 1024;
      if (dto.Photo.Length > maxPhotoSize)
        return BadRequest(new { message = "Розмір фото не повинен перевищувати 5 МБ." });

      var uploadsDirectory = Path.Combine(_environment.WebRootPath, "uploads");
      Directory.CreateDirectory(uploadsDirectory);

      var extension = Path.GetExtension(dto.Photo.FileName);
      var fileName = $"{Guid.NewGuid()}{extension}";
      var filePath = Path.Combine(uploadsDirectory, fileName);

      await using var stream = System.IO.File.Create(filePath);
      await dto.Photo.CopyToAsync(stream);
      photoUrl = $"/uploads/{fileName}";
    }

    var entity = new AnimalRequest {
      Title = dto.Title.Trim(),
      Description = dto.Description.Trim(),
      AnimalType = dto.AnimalType,
      Condition = dto.Condition,
      Status = RequestStatus.New,
      UrgencyLevel = dto.UrgencyLevel,
      Latitude = dto.Latitude,
      Longitude = dto.Longitude,
      Address = !string.IsNullOrWhiteSpace(dto.Address) ? dto.Address.Trim() : dto.Location?.Trim(),
      PhotoUrl = photoUrl ?? (string.IsNullOrWhiteSpace(dto.PhotoUrl) ? null : dto.PhotoUrl.Trim()),
      CreatedAt = DateTime.UtcNow,
      UpdatedAt = DateTime.UtcNow,
      CreatedByUserId = userId
    };

    _context.AnimalRequests.Add(entity);
    await _context.SaveChangesAsync();

    return Ok(new {
      message = "Заявку створено успішно.",
      id = entity.Id
    });
  }

  [Authorize]
  [HttpPut("{id:int}/status")]
  public async Task<IActionResult> UpdateStatus (int id, [FromBody] UpdateStatusRequest dto) {
    var request = await _context.AnimalRequests.FirstOrDefaultAsync(r => r.Id == id);
    if (request == null)
      return NotFound(new { message = "Заявку не знайдено." });

    var role = User.FindFirstValue(ClaimTypes.Role);
    var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (!int.TryParse(userIdClaim, out var userId))
      return Unauthorized(new { message = "Некоректний токен користувача." });

    if (role != UserRole.Admin.ToString() && role != UserRole.Volunteer.ToString())
      return Forbid();

    if (!TryMapStatusFromFrontend(dto.Status, out var newStatus))
      return BadRequest(new { message = "Некоректний статус. Дозволено: Pending, In Progress, Completed." });

    var oldStatus = request.Status;

    request.Status = newStatus;
    request.UpdatedAt = DateTime.UtcNow;

    if (newStatus == RequestStatus.InProgress && request.AssignedVolunteerId == null)
      request.AssignedVolunteerId = userId;

    _context.RequestStatusHistories.Add(new RequestStatusHistory {
      AnimalRequestId = request.Id,
      OldStatus = oldStatus,
      NewStatus = newStatus,
      ChangedAt = DateTime.UtcNow,
      ChangedByUserId = userId,
      Comment = $"Status changed to {dto.Status}"
    });

    await _context.SaveChangesAsync();

    return Ok(new { message = "Статус оновлено." });
  }

  [Authorize]
  [HttpDelete("{id:int}")]
  public async Task<IActionResult> Delete (int id) {
    var request = await _context.AnimalRequests.FirstOrDefaultAsync(r => r.Id == id);
    if (request == null)
      return NotFound(new { message = "Заявку не знайдено." });

    var role = User.FindFirstValue(ClaimTypes.Role);
    var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (!int.TryParse(userIdClaim, out var userId))
      return Unauthorized(new { message = "Некоректний токен користувача." });

    var isAdmin = role == UserRole.Admin.ToString();
    var isOwner = request.CreatedByUserId == userId;

    if (!isAdmin && !isOwner)
      return Forbid();

    _context.AnimalRequests.Remove(request);
    await _context.SaveChangesAsync();

    return Ok(new { message = "Заявку видалено." });
  }

  private static string MapStatusToFrontend (RequestStatus status) {
    return status switch {
      RequestStatus.New => "Pending",
      RequestStatus.Assigned => "In Progress",
      RequestStatus.InProgress => "In Progress",
      RequestStatus.DeliveredToShelter => "In Progress",
      RequestStatus.Resolved => "Completed",
      RequestStatus.Rejected => "Completed",
      _ => "Pending"
    };
  }

  private static bool TryMapStatusFromFrontend (string? status, out RequestStatus mappedStatus) {
    mappedStatus = RequestStatus.New;

    if (string.IsNullOrWhiteSpace(status))
      return false;

    status = status.Trim();

    if (status.Equals("Pending", StringComparison.OrdinalIgnoreCase)) {
      mappedStatus = RequestStatus.New;
      return true;
    }

    if (status.Equals("In Progress", StringComparison.OrdinalIgnoreCase)) {
      mappedStatus = RequestStatus.InProgress;
      return true;
    }

    if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase)) {
      mappedStatus = RequestStatus.Resolved;
      return true;
    }

    return false;
  }

  public class UpdateStatusRequest {
    public string Status { get; set; } = string.Empty;
  }
}
