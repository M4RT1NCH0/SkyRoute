using Microsoft.AspNetCore.Mvc;
using SkyRoute.Api.DTOs;
using SkyRoute.Application.Bookings;
using SkyRoute.Domain.Entities;
using SkyRoute.Domain.Enums;
using SkyRoute.Infrastructure.SeedData;

namespace SkyRoute.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsController(BookingService bookingService) : ControllerBase
{
    // International: alphanumeric 6-9 chars (passport)
    private static readonly System.Text.RegularExpressions.Regex PassportRegex =
        new(@"^[A-Z0-9]{6,9}$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    // Domestic: numeric 7-10 digits (national ID)
    private static readonly System.Text.RegularExpressions.Regex NationalIdRegex =
        new(@"^\d{7,10}$");

    private static readonly Dictionary<string, string> _airportCountries =
        AirportSeed.Airports.ToDictionary(a => a.Code, a => a.Country);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        if (!_airportCountries.TryGetValue(request.Flight.Origin, out var originCountry))
            return ValidationProblem(title: "Invalid origin airport.");

        if (!_airportCountries.TryGetValue(request.Flight.Destination, out var destCountry))
            return ValidationProblem(title: "Invalid destination airport.");

        if (!Enum.TryParse<Provider>(request.Flight.Provider, ignoreCase: true, out var provider))
            return ValidationProblem(title: "Invalid provider.");

        if (!Enum.TryParse<CabinClass>(request.Flight.CabinClass, ignoreCase: true, out var cabinClass))
            return ValidationProblem(title: "Invalid cabin class.");

        var isInternational = originCountry != destCountry;

        // Re-validate document type matches route (defense-in-depth)
        foreach (var p in request.Passengers)
        {
            if (!Enum.TryParse<DocumentType>(p.DocumentType, ignoreCase: true, out var docType))
                return ValidationProblem(title: $"Invalid document type '{p.DocumentType}'.");

            var expectedDocType = isInternational ? DocumentType.Passport : DocumentType.NationalId;
            if (docType != expectedDocType)
                return ValidationProblem(title: $"Document type must be {expectedDocType} for {(isInternational ? "international" : "domestic")} routes.");

            var isValid = isInternational
                ? PassportRegex.IsMatch(p.DocumentNumber)
                : NationalIdRegex.IsMatch(p.DocumentNumber);

            if (!isValid)
                return ValidationProblem(title: isInternational
                    ? "Passport number must be 6-9 alphanumeric characters."
                    : "National ID must be 7-10 digits.");
        }

        var durationMinutes = (int)(request.Flight.ArrivalTime - request.Flight.DepartureTime).TotalMinutes;

        var flightResult = new FlightResult
        {
            FlightNumber = request.Flight.FlightNumber,
            Provider = provider,
            Origin = request.Flight.Origin,
            Destination = request.Flight.Destination,
            DepartureTime = request.Flight.DepartureTime,
            ArrivalTime = request.Flight.ArrivalTime,
            DurationMinutes = durationMinutes,
            CabinClass = cabinClass,
            PricePerPassenger = request.Flight.PricePerPassenger,
            TotalPrice = Math.Round(request.Flight.PricePerPassenger * request.PassengerCount, 2, MidpointRounding.AwayFromZero),
            Currency = "USD"
        };

        var passengers = request.Passengers.Select(p =>
        {
            Enum.TryParse<DocumentType>(p.DocumentType, ignoreCase: true, out var docType);
            return new Passenger
            {
                FullName = p.FullName,
                Email = p.Email,
                DocumentNumber = p.DocumentNumber,
                DocumentType = docType
            };
        }).ToList();

        var booking = await bookingService.CreateAsync(flightResult, request.PassengerCount, passengers, ct);

        return CreatedAtAction(nameof(GetByReference), new { reference = booking.BookingReference }, new CreateBookingResponse
        {
            BookingReference = booking.BookingReference,
            TotalPrice = booking.TotalPrice,
            Currency = "USD",
            CreatedAt = booking.CreatedAt
        });
    }

    [HttpGet("{reference}")]
    public async Task<IActionResult> GetByReference(string reference, CancellationToken ct)
    {
        var booking = await bookingService.GetByReferenceAsync(reference, ct);
        if (booking is null) return NotFound();
        return Ok(booking);
    }
}
