namespace AnimalHelp.API.DTOs {
  public class AssignVolunteerDto {
    public int VolunteerId { get; set; }
    public int ChangedByUserId { get; set; }
    public string? Comment { get; set; }
  }
}