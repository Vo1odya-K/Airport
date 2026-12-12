using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.FlightCategories.Commands;
using Application.FlightCategories.Exceptions;
using Domain.FlightCategories;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("flight-categories")]
[ApiController]
public class FlightCategoriesController(
    ISender sender,
    IFlightCategoryQueries categoryQueries)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FlightCategoryDto>>> GetCategories(
        CancellationToken cancellationToken)
    {
        var categories = await categoryQueries.GetAll(
            cancellationToken);

        return Ok(categories
            .Select(FlightCategoryDto.FromDomainModel)
            .ToList());
    }
    
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FlightCategoryDto>> GetCategory(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(
                nameof(id),
                "Category id must not be empty.");

            return ValidationProblem(ModelState);
        }

        var category = await categoryQueries.GetById(
            new FlightCategoryId(id),
            cancellationToken);

        return category.Match<ActionResult<FlightCategoryDto>>(
            entity => FlightCategoryDto.FromDomainModel(entity),
            () => new FlightCategoryNotFoundException(
                new FlightCategoryId(id)).ToObjectResult());
    }

    [HttpPost]
    public async Task<ActionResult<FlightCategoryDto>> CreateCategory(
        [FromBody] CreateFlightCategoryDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateFlightCategoryCommand
        {
            Name = request.Name
        };

        var result = await sender.Send(
            command,
            cancellationToken);

        return result.Match<ActionResult<FlightCategoryDto>>(
            category => CreatedAtAction(
                nameof(GetCategory),
                new { id = category.Id.Value },
                FlightCategoryDto.FromDomainModel(category)),
            error => error.ToObjectResult());
    }
}