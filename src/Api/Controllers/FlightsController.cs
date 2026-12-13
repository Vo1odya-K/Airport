using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Flights.Commands;
using Domain.Flights;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("flights")]
[ApiController]
public class FlightsController(
    ISender sender,
    IFlightQueries flightQueries,
    IFlightCategoryQueries categoryQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FlightDto>>> GetFlights(
        CancellationToken cancellationToken)
    {
        var flights = await flightQueries.GetAll(cancellationToken);

        var categoryIds = flights
            .SelectMany(flight => flight.CategoryLinks)
            .Select(link => link.CategoryId)
            .Distinct()
            .ToList();

        var categories = await categoryQueries.GetByIds(
            categoryIds,
            cancellationToken);

        var categoryMap = categories.ToDictionary(x => x.Id);

        var result = flights.Select(flight =>
        {
            var flightCategories = flight.CategoryLinks
                .Select(link => categoryMap[link.CategoryId])
                .Select(FlightCategoryDto.FromDomainModel)
                .ToList();

            return FlightDto.FromDomainModel(
                flight,
                flightCategories);
        }).ToList();

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FlightDto>> GetFlight(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(
                nameof(id),
                "Flight id must not be empty.");

            return ValidationProblem(ModelState);
        }

        var flight = await flightQueries.GetById(
            new FlightId(id),
            cancellationToken);

        return await flight.Match<Task<ActionResult<FlightDto>>>(
            async entity => await MapFlight(
                entity,
                cancellationToken),
            () => Task.FromResult<ActionResult<FlightDto>>(
                NotFound()));
    }

    [HttpPost]
    public async Task<ActionResult<FlightDto>> CreateFlight(
        [FromBody] CreateFlightDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateFlightCommand
        {
            FlightNumber = request.FlightNumber,
            Title = request.Title,
            Description = request.Description,
            Destination = request.Destination,
            DepartureTime = request.DepartureTime,
            SeatsCount = request.SeatsCount,
            Status = request.Status,
            CategoryIds = request.CategoryIds,
            Attributes = request.Attributes?.ToDomainModel()
                ?? FlightAttributes.Empty()
        };

        var result = await sender.Send(
            command,
            cancellationToken);

        return await result.Match<Task<ActionResult<FlightDto>>>(
            async flight => CreatedAtAction(
                nameof(GetFlight),
                new { id = flight.Id.Value },
                await MapFlight(flight, cancellationToken)),
            error => Task.FromResult<ActionResult<FlightDto>>(
                error.ToObjectResult()));
    }

    [HttpPut]
    public Task<ActionResult<FlightDto>> UpdateFlight(
        [FromBody] UpdateFlightDto request,
        CancellationToken cancellationToken)
    {
        return ExecuteUpdate(
            request.Id,
            request,
            cancellationToken);
    }

    [HttpPut("{id:guid}")]
    public Task<ActionResult<FlightDto>> UpdateFlightById(
        Guid id,
        [FromBody] UpdateFlightDto request,
        CancellationToken cancellationToken)
    {
        if (request.Id != Guid.Empty && request.Id != id)
        {
            ModelState.AddModelError(
                nameof(request.Id),
                "Body id must match route id.");

            return Task.FromResult<ActionResult<FlightDto>>(
                ValidationProblem(ModelState));
        }

        return ExecuteUpdate(
            id,
            request,
            cancellationToken);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteFlight(
        Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteFlightCommand
        {
            FlightId = id
        };

        var result = await sender.Send(
            command,
            cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            error => error.ToObjectResult());
    }
    
    [HttpPost("{id:guid}/images")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<ActionResult<FlightImageDto>> UploadImage(
        Guid id,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null)
        {
            ModelState.AddModelError(
                nameof(file),
                "Image file is required.");

            return ValidationProblem(ModelState);
        }

        await using var stream = file.OpenReadStream();

        var command = new UploadFlightImageCommand
        {
            FlightId = id,
            OriginalName = Path.GetFileName(
                file.FileName.Replace('\\', '/')),
            Content = stream,
            Length = file.Length
        };

        var result = await sender.Send(
            command,
            cancellationToken);

        return result.Match<ActionResult<FlightImageDto>>(
            image => StatusCode(
                StatusCodes.Status201Created,
                FlightImageDto.FromDomainModel(image)),
            error => error.ToObjectResult());
    }

    private async Task<ActionResult<FlightDto>> ExecuteUpdate(
        Guid id,
        UpdateFlightDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateFlightCommand
        {
            FlightId = id,
            FlightNumber = request.FlightNumber,
            Title = request.Title,
            Description = request.Description,
            Destination = request.Destination,
            DepartureTime = request.DepartureTime,
            SeatsCount = request.SeatsCount,
            Status = request.Status,
            CategoryIds = request.CategoryIds,
            Attributes = request.Attributes?.ToDomainModel()
                ?? FlightAttributes.Empty()
        };

        var result = await sender.Send(
            command,
            cancellationToken);

        return await result.Match<Task<ActionResult<FlightDto>>>(
            async flight => await MapFlight(
                flight,
                cancellationToken),
            error => Task.FromResult<ActionResult<FlightDto>>(
                error.ToObjectResult()));
    }

    private async Task<FlightDto> MapFlight(
        Flight flight,
        CancellationToken cancellationToken)
    {
        var categoryIds = flight.CategoryLinks
            .Select(link => link.CategoryId)
            .ToList();

        var categories = await categoryQueries.GetByIds(
            categoryIds,
            cancellationToken);

        return FlightDto.FromDomainModel(
            flight,
            categories
                .Select(FlightCategoryDto.FromDomainModel)
                .ToList());
    }
}