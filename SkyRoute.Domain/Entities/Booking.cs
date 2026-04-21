namespace SkyRoute.Domain.Entities;

public class Booking
{
    public string BookingReference { get; init; } = string.Empty;
    public FlightResult FlightSnapshot { get; init; } = null!;
    public int PassengerCount { get; init; }
    public List<Passenger> Passengers { get; init; } = [];
    public decimal TotalPrice { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
