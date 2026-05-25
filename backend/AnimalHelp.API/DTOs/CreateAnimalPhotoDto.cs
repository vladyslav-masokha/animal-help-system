namespace AnimalHelp.API.DTOs {
  public class CreateAnimalPhotoDto {
    public int AnimalRequestId { get; set; }
    public string ImageUrl { get; set; } = null!;
  }
}