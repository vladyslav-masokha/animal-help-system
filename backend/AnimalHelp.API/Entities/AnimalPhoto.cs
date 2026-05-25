namespace AnimalHelp.API.Entities {
  public class AnimalPhoto {
    public int Id { get; set; }

    public int AnimalRequestId { get; set; }

    public AnimalRequest AnimalRequest { get; set; } = null!;

    public string ImageUrl { get; set; } = null!;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
  }
}
