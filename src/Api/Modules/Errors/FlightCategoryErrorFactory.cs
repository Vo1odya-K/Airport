using Application.FlightCategories.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class FlightCategoryErrorFactory
{
    public static ObjectResult ToObjectResult(
        this FlightCategoryException exception)
    {
        return exception switch
        {
            FlightCategoryAlreadyExistsException =>
                new ConflictObjectResult(exception.Message),

            FlightCategoryNotFoundException =>
                new NotFoundObjectResult(exception.Message),

            FlightCategoryUnhandledException =>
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