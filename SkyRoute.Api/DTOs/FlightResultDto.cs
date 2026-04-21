namespace SkyRoute.Api.DTOs;

public class FlightResultDto
{
    public string Provider { get; set; } = string.Empty;
    public string FlightNumber { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateTimeOffset DepartureTime { get; set; }
    public DateTimeOffset ArrivalTime { get; set; }
    public int DurationMinutes { get; set; }
    public string CabinClass { get; set; } = string.Empty;
    public decimal PricePerPassenger { get; set; }
    public decimal TotalPrice { get; set; }
    public string Currency { get; set; } = "USD";
}
