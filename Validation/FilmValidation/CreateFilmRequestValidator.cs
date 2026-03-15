using FluentValidation;
using RateIt.Models.DTO.FilmsDTO;

namespace RateIt.Validation.FilmValidation;

public class CreateFilmRequestValidator : AbstractValidator<CreateFilmRequest>
{
    public CreateFilmRequestValidator()
    {
        RuleFor(f => f.Title).NotEmpty();
    }
}