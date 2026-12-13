using Application.Flights.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class FlightErrorFactory
{
    public static ObjectResult ToObjectResult(
        this FlightException exception)
    {
        return exception switch
        {
            FlightAlreadyExistsException =>
                new ConflictObjectResult(exception.Message),

            FlightTitleAlreadyExistsException =>
                new ConflictObjectResult(exception.Message),

            FlightNotFoundException =>
                new NotFoundObjectResult(exception.Message),

            FlightCategoriesNotFoundException =>
                new NotFoundObjectResult(exception.Message),

            FlightUnhandledException =>
                new ObjectResult("An unexpected error occurred.")
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                },

            _ => new ObjectResult("An unexpected error occurred.")
            {
                StatusCode = StatusCodes.Status500InternalServerError
            }
        };
    }
}