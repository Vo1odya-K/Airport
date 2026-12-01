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
    IFlightQueries flightQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FlightDto>>> GetFlights(CancellationToken cancellationToken)
    {
        var flights = await flightQueries.GetAll(cancellationToken);
        return flights.Select(FlightDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FlightDto>> GetFlight(Guid id, CancellationToken cancellationToken)
    {
        var flight = await flightQueries.GetById(new FlightId(id), cancellationToken);

        return flight.Match<ActionResult<FlightDto>>(
            p => FlightDto.FromDomainModel(p),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<FlightDto>> CreateFlight(
        [FromBody] CreateFlightDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateFlightCommand
        {
            FlightNumber = request.FlightNumber,
            Destination = request.Destination,
            DepartureTime = request.DepartureTime,
            SeatsCount = request.SeatsCount,
            Status = request.Status
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<FlightDto>>(
            p => CreatedAtAction(nameof(GetFlight), new { id = p.Id.Value }, FlightDto.FromDomainModel(p)),
            e => e.ToObjectResult());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<FlightDto>> UpdateFlight(
        Guid id,
        [FromBody] UpdateFlightDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateFlightCommand
        {
            FlightId = id,
            FlightNumber = request.FlightNumber,
            Destination = request.Destination,
            DepartureTime = request.DepartureTime,
            SeatsCount = request.SeatsCount,
            Status = request.Status
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<FlightDto>>(
            p => FlightDto.FromDomainModel(p),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteFlight(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteFlightCommand { FlightId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
}