using FluentValidation;

namespace Application.Flights.Commands;

public class UploadFlightImageCommandValidator
    : AbstractValidator<UploadFlightImageCommand>
{
    private static readonly string[] AllowedExtensions =
    [
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    ];

    private const long MaxFileSize = 5 * 1024 * 1024;

    public UploadFlightImageCommandValidator()
    {
        RuleFor(x => x.FlightId)
            .NotEmpty();

        RuleFor(x => x.OriginalName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(255)
            .Must(HaveAllowedExtension)
            .WithMessage(
                "Only JPG, JPEG, PNG and WEBP files are allowed.");

        RuleFor(x => x.Content)
            .NotNull();

        RuleFor(x => x.Length)
            .GreaterThan(0)
            .LessThanOrEqualTo(MaxFileSize)
            .WithMessage(
                "File size must not exceed 5 MB.");
    }

    private static bool HaveAllowedExtension(string fileName)
    {
        var extension = Path
            .GetExtension(fileName)
            .ToLowerInvariant();

        return AllowedExtensions.Contains(extension);
    }
}