using Application.FlightCategories.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class FlightCategoryErrorFactory
{
    public static ObjectResult ToObjectResult(
        this FlightCategoryException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                FlightCategoryAlreadyExistsException
                    => StatusCodes.Status409Conflict,

                FlightCategoryNotFoundException
                    => StatusCodes.Status404NotFound,

                FlightCategoryUnhandledException
                    => StatusCodes.Status500InternalServerError,

                _ => StatusCodes.Status500InternalServerError
            }
        };
    }
}