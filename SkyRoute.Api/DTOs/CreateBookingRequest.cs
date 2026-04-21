using System.ComponentModel.DataAnnotations;

namespace SkyRoute.Api.DTOs;

public class CreateBookingRequest
{
    [Required] public BookingFlightDto Flight { get; set; } = null!;
    [Range(1, 9)] public int PassengerCount { get; set; }
    [Required, MinLength(1)] public List<PassengerDto> Passengers { get; set; } = [];
}

public class BookingFlightDto
{
    [Required] public string Provider { get; set; } = string.Empty;
    [Required] public string FlightNumber { get; set; } = string.Empty;
    [Required] public string Origin { get; set; } = string.Empty;
    [Required] public string Destination { get; set; } = string.Empty;
    public DateTimeOffset DepartureTime { get; set; }
    public DateTimeOffset ArrivalTime { get; set; }
    [Required] public string CabinClass { get; set; } = string.Empty;
    public decimal PricePerPassenger { get; set; }
}

public class PassengerDto
{
    [Required, MinLength(2)] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string DocumentNumber { get; set; } = string.Empty;
    [Required] public string DocumentType { get; set; } = string.Empty;
}
