using FluentValidation;

namespace Application.FlightCategories.Commands;

public class CreateFlightCategoryCommandValidator
    : AbstractValidator<CreateFlightCategoryCommand>
{
    public CreateFlightCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(255);
    }
}