using RateIt.Models.DTO.ReviewsDTO;

namespace RateIt.Models.DTO.FilmsDTO;

public class GetFilmResponse
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public string? Genre { get; set; }
    
    public List<GetReviewResponse> Reviews { get; set; }
}