using Domain.FlightImages;

namespace Api.Dtos;

public record FlightImageDto(
    Guid Id,
    string OriginalName,
    Guid FlightId)
{
    public static FlightImageDto FromDomainModel(
        FlightImage image)
        => new(
            image.Id.Value,
            image.OriginalName,
            image.FlightId.Value);
}