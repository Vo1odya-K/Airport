using Domain.FlightCategories;

namespace Application.FlightCategories.Exceptions;

public abstract class FlightCategoryException(
    FlightCategoryId categoryId,
    string message,
    Exception? innerException = null)
    : Exception(message, innerException)
{
    public FlightCategoryId CategoryId { get; } = categoryId;
}

public class FlightCategoryAlreadyExistsException(
    FlightCategoryId categoryId,
    string name)
    : FlightCategoryException(
        categoryId,
        $"Flight category with name '{name}' already exists.");

public class FlightCategoryNotFoundException(
    FlightCategoryId categoryId)
    : FlightCategoryException(
        categoryId,
        $"Flight category not found under id '{categoryId}'.");

public class FlightCategoryUnhandledException(
    FlightCategoryId categoryId,
    Exception? innerException = null)
    : FlightCategoryException(
        categoryId,
        $"Unhandled exception under id '{categoryId}'.",
        innerException);