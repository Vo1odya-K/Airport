using FluentValidation;

namespace Application.Flights.Commands;

public class UpdateFlightCommandValidator
    : AbstractValidator<UpdateFlightCommand>
{
    public UpdateFlightCommandValidator()
    {
        RuleFor(x => x.FlightId)
            .NotEmpty();

        RuleFor(x => x.FlightNumber)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(50);

        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(255);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(500);

        RuleFor(x => x.Destination)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.DepartureTime)
            .NotEmpty();

        RuleFor(x => x.SeatsCount)
            .InclusiveBetween(10, 1000);

        RuleFor(x => x.Status)
            .NotEmpty()
            .IsInEnum();

        RuleFor(x => x.CategoryIds)
            .NotEmpty();

        RuleForEach(x => x.CategoryIds)
            .NotEmpty();

        RuleFor(x => x.Attributes.Terminal)
            .MaximumLength(50);

        RuleFor(x => x.Attributes.Gate)
            .MaximumLength(50);

        RuleFor(x => x.Attributes.AircraftModel)
            .MaximumLength(100);
    }
}