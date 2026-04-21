using SkyRoute.Domain.Entities;

namespace SkyRoute.Infrastructure.SeedData;

public static class AirportSeed
{
    public static readonly IReadOnlyList<Airport> Airports =
    [
        new() { Code = "EZE", Name = "Ministro Pistarini International", City = "Buenos Aires", Country = "Argentina" },
        new() { Code = "AEP", Name = "Jorge Newbery Airfield",           City = "Buenos Aires", Country = "Argentina" },
        new() { Code = "COR", Name = "Ingeniero Aeronáutico Ambrosio",   City = "Córdoba",      Country = "Argentina" },
        new() { Code = "JFK", Name = "John F. Kennedy International",    City = "New York",     Country = "United States" },
        new() { Code = "LAX", Name = "Los Angeles International",        City = "Los Angeles",  Country = "United States" },
        new() { Code = "MIA", Name = "Miami International",              City = "Miami",        Country = "United States" },
    ];
}
