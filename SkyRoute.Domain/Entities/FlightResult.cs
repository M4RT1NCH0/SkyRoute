using SkyRoute.Domain.Enums;

namespace SkyRoute.Domain.Entities;

public class FlightResult
{
    public string FlightNumber { get; init; } = string.Empty;
    public Provider Provider { get; init; }
    public string Origin { get; init; } = string.Empty;
    public string Destination { get; init; } = string.Empty;
    public DateTimeOffset DepartureTime { get; init; }
    public DateTimeOffset ArrivalTime { get; init; }
    public int DurationMinutes { get; init; }
    public CabinClass CabinClass { get; init; }
    public decimal BaseFare { get; init; }
    public int AvailableSeats { get; init; }
    public decimal PricePerPassenger { get; init; }
    public decimal TotalPrice { get; init; }
    public string Currency { get; init; } = "USD";
}
