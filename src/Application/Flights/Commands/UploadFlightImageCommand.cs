using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Flights.Exceptions;
using Domain.FlightImages;
using Domain.Flights;
using LanguageExt;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Flights.Commands;

public record UploadFlightImageCommand
    : IRequest<Either<FlightException, FlightImage>>
{
    public required Guid FlightId { get; init; }

    public required string OriginalName { get; init; }

    public required Stream Content { get; init; }

    public required long Length { get; init; }
}

public class UploadFlightImageCommandHandler(
    IFlightRepository flightRepository,
    IFileStorage fileStorage,
    ITransactionService transactionService,
    ILogger<UploadFlightImageCommandHandler> logger)
    : IRequestHandler<
        UploadFlightImageCommand,
        Either<FlightException, FlightImage>>
{
    public async Task<Either<FlightException, FlightImage>> Handle(
        UploadFlightImageCommand request,
        CancellationToken cancellationToken)
    {
        var flightId = new FlightId(request.FlightId);

        string? storagePath = null;

        try
        {
            return await transactionService
                .Execute<FlightException, FlightImage>(
                    async () =>
                    {
                        var existingFlight =
                            await flightRepository.GetById(
                                flightId,
                                cancellationToken);

                        return await existingFlight
                            .Match<Task<Either<FlightException, FlightImage>>>(
                                async flight =>
                                {
                                    var image = flight.AddImage(
                                        request.OriginalName);

                                    await flightRepository.Update(
                                        flight,
                                        cancellationToken);

                                    var extension = Path
                                        .GetExtension(request.OriginalName)
                                        .ToLowerInvariant();

                                    storagePath =
                                        $"{flight.Id.Value}/{image.Id.Value}{extension}";

                                    await fileStorage.Save(
                                        storagePath,
                                        request.Content,
                                        cancellationToken);

                                    return image;
                                },
                                () => Task.FromResult<
                                    Either<FlightException, FlightImage>>(
                                    new FlightNotFoundException(flightId)));
                    },
                    cancellationToken);
        }
        catch (Exception exception)
        {
            if (storagePath is not null)
            {
                await CleanupFile(storagePath);
            }

            if (exception is OperationCanceledException)
            {
                throw;
            }

            return new FlightUnhandledException(
                flightId,
                exception);
        }
    }

    private async Task CleanupFile(string path)
    {
        try
        {
            await fileStorage.Delete(
                path,
                CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogWarning(
                exception,
                "Failed to clean up uploaded file {Path}",
                path);
        }
    }
}