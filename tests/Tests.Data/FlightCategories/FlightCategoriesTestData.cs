using Domain.FlightCategories;

namespace Tests.Data.FlightCategories;

public static class FlightCategoriesTestData
{
    public static FlightCategory International()
        => FlightCategory.New(
            FlightCategoryId.New(),
            "International");

    public static FlightCategory Domestic()
        => FlightCategory.New(
            FlightCategoryId.New(),
            "Domestic");

    public static FlightCategory Charter()
        => FlightCategory.New(
            FlightCategoryId.New(),
            "Charter");

    public static FlightCategory Create(string name)
        => FlightCategory.New(
            FlightCategoryId.New(),
            name);
}