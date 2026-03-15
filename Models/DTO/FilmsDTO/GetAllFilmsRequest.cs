namespace RateIt.Models.DTO.FilmsDTO;

public class GetAllFilmsRequest
{
    public int? Page { get; set; }
    public int? RecordsPerPage { get; set; }
    
    public string? TitleContains { get; set; }
}