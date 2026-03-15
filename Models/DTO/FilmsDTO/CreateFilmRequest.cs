using System.ComponentModel.DataAnnotations;

namespace RateIt.Models.DTO.FilmsDTO;

public class CreateFilmRequest
{
    [Required(AllowEmptyStrings = false)]
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Genre { get; set; }
}