namespace AnimalHelp.API.DTOs {
  public class MapShelterDto {
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string Address { get; set; } = null!;
    public int FreePlaces { get; set; }
    public bool Verified { get; set; }
  }
}