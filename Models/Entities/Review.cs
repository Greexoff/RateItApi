namespace RateIt.Models.Entities;

public class Review
{
    public int ReviewId { get; set; }
    public required int Rating { get; set; }
    public string? Comment { get; set; }
    
    public int FilmId { get; set; }
    public Film Film { get; set; } = null!;
}