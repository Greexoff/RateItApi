namespace RateIt.Models.DTO.ReviewsDTO;

public class GetReviewResponse
{
    public required int Rating { get; set; }
    public string? Comment {get; set;}
}