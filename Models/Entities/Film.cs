namespace RateIt.Models.Entities;

public class Film
{
    public int FilmId { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public string? Genre { get; set; }

    public List<Review> Reviews { get; set; } = new List<Review>();

}