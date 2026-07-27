using Domain.Models;
using FluentValidation;

namespace Application.Validators;

public class CsvModelValidator : AbstractValidator<ValueModel>
{
    public CsvModelValidator()
    {
        RuleFor(x => x.Date)
            .NotEmpty()
            .WithMessage("Дата обязательна")
            .InclusiveBetween(new DateTimeOffset(2000, 1, 1,0, 0, 0, TimeSpan.Zero), DateTimeOffset.Now)
            .WithMessage("Дата должна быть между 01.01.2000 и текущим моментом");

        RuleFor(x => x.ExecutionTime)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Время выполнения не может быть меньше 0");

        RuleFor(x => x.Value)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Значение показателя не может быть меньше 0");
    }
}
