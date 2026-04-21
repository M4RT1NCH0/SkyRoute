using Microsoft.AspNetCore.Mvc;
using SkyRoute.Api.DTOs;
using SkyRoute.Application.Flights;
using SkyRoute.Domain.Enums;
using SkyRoute.Infrastructure.SeedData;

namespace SkyRoute.Api.Controllers;

[ApiController]
[Route("api/flights")]
public class FlightsController(FlightSearchService searchService) : ControllerBase
{
    private static readonly Dictionary<string, string> _airportCountries =
        AirportSeed.Airports.ToDictionary(a => a.Code, a => a.Country);

    [HttpPost("search")]
    public async Task<IActionResult> Search([FromBody] FlightSearchRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        if (!_airportCountries.ContainsKey(request.Origin))
            return ValidationProblem(title: "Invalid origin airport code.");

        if (!_airportCountries.ContainsKey(request.Destination))
            return ValidationProblem(title: "Invalid destination airport code.");

        if (request.Origin.Equals(request.Destination, StringComparison.OrdinalIgnoreCase))
            return ValidationProblem(title: "Origin and destination must differ.");

        if (request.DepartureDate < DateOnly.FromDateTime(DateTime.UtcNow.Date))
            return ValidationProblem(title: "Departure date must be today or in the future.");

        if (!Enum.TryParse<CabinClass>(request.CabinClass, ignoreCase: true, out var cabinClass))
            return ValidationProblem(title: "Invalid cabin class. Valid values: Economy, Business, First.");

        var results = await searchService.SearchAsync(
            request.Origin, request.Destination, request.DepartureDate,
            request.Passengers, cabinClass, ct);

        var isInternational = _airportCountries[request.Origin] != _airportCountries[request.Destination];

        var dtos = results.Select(r => new FlightResultDto
        {
            Provider = r.Provider.ToString(),
            FlightNumber = r.FlightNumber,
            Origin = r.Origin,
            Destination = r.Destination,
            DepartureTime = r.DepartureTime,
            ArrivalTime = r.ArrivalTime,
            DurationMinutes = r.DurationMinutes,
            CabinClass = r.CabinClass.ToString(),
            PricePerPassenger = r.PricePerPassenger,
            TotalPrice = r.TotalPrice,
            Currency = r.Currency
        }).ToList();

        return Ok(new FlightSearchResponse
        {
            IsInternational = isInternational,
            Currency = "USD",
            Results = dtos
        });
    }
}
