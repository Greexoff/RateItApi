using FluentValidation;
using FluentValidation.Validators;
using RateIt.Models.DTO.FilmsDTO;

namespace RateIt.Validation.FilmValidation;

public class GetAllFilmsValidator : AbstractValidator<GetAllFilmsRequest>
{
    public GetAllFilmsValidator()
    {
        RuleFor(r => r.Page).GreaterThanOrEqualTo(1).WithMessage("Page number must be greater than or equal to 1");
        RuleFor(r => r.RecordsPerPage)
            .GreaterThanOrEqualTo(1)
            .LessThanOrEqualTo(20)
            .WithMessage("Records per page must be greater than or equal to 1 and less than 20");;
    }
}