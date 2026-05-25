namespace AnimalHelp.API.DTOs {
  public class AnimalPhotoResponseDto {
    public int Id { get; set; }
    public int AnimalRequestId { get; set; }
    public string ImageUrl { get; set; } = null!;
    public DateTime UploadedAt { get; set; }
  }
}