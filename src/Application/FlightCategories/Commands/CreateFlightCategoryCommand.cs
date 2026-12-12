using Application.Common.Interfaces.Repositories;
using Application.FlightCategories.Exceptions;
using Domain.FlightCategories;
using LanguageExt;
using MediatR;

namespace Application.FlightCategories.Commands;

public record CreateFlightCategoryCommand
    : IRequest<Either<FlightCategoryException, FlightCategory>>
{
    public required string Name { get; init; }
}

public class CreateFlightCategoryCommandHandler(
    IFlightCategoryRepository categoryRepository)
    : IRequestHandler<
        CreateFlightCategoryCommand,
        Either<FlightCategoryException, FlightCategory>>
{
    public async Task<Either<FlightCategoryException, FlightCategory>> Handle(
        CreateFlightCategoryCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var existingCategory = await categoryRepository.GetByName(
                request.Name,
                cancellationToken);

            return await existingCategory.MatchAsync(
                category => new FlightCategoryAlreadyExistsException(
                    category.Id,
                    request.Name),
                () => CreateEntity(request, cancellationToken));
        }
        catch (Exception exception)
            when (exception is not OperationCanceledException)
        {
            return new FlightCategoryUnhandledException(
                FlightCategoryId.Empty(),
                exception);
        }
    }

    private async Task<Either<FlightCategoryException, FlightCategory>>
        CreateEntity(
            CreateFlightCategoryCommand request,
            CancellationToken cancellationToken)
    {
        var category = FlightCategory.New(
            FlightCategoryId.New(),
            request.Name);

        return await categoryRepository.Add(
            category,
            cancellationToken);
    }
}