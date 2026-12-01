using FluentValidation;

namespace Application.Flights.Commands;

public class UpdateFlightCommandValidator : AbstractValidator<UpdateFlightCommand>
{
    public UpdateFlightCommandValidator()
    {
        RuleFor(x => x.FlightId)
            .NotEmpty();

        RuleFor(x => x.FlightNumber)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(50);

        RuleFor(x => x.Destination)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.DepartureTime)
            .NotEmpty();

        RuleFor(x => x.SeatsCount)
            .InclusiveBetween(1, 1000);

        RuleFor(x => x.Status)
            .IsInEnum();
    }
}