using Application.Flights.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class FlightErrorFactory
{
    public static ObjectResult ToObjectResult(this FlightException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                FlightAlreadyExistsException => StatusCodes.Status409Conflict,
                FlightNotFoundException => StatusCodes.Status404NotFound,
                FlightUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Flight error handler is not implemented.")
            }
        };
    }
}