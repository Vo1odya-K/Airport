using FluentValidation;

namespace Application.Flights.Commands;

public class CreateFlightCommandValidator : AbstractValidator<CreateFlightCommand>
{
    public CreateFlightCommandValidator()
    {
        RuleFor(x => x.FlightNumber)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(50);

        RuleFor(x => x.Destination)
            .NotEmpty()
            .MinimumLength(200);

        RuleFor(x => x.DepartureTime)
            .NotEmpty();
        
        RuleFor(x => x.SeatsCount)
            .InclusiveBetween(10, 1000);

        RuleFor(x => x.Status)
            .NotEmpty();
    }
        
}