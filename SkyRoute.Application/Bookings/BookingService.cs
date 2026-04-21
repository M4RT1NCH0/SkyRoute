using System.Security.Cryptography;
using System.Text;
using SkyRoute.Application.Flights.Pricing;
using SkyRoute.Domain.Entities;
using SkyRoute.Domain.Enums;

namespace SkyRoute.Application.Bookings;

public class BookingService(IBookingRepository repository)
{
    public async Task<Booking> CreateAsync(
        FlightResult flight,
        int passengerCount,
        IReadOnlyList<Passenger> passengers,
        CancellationToken ct = default)
    {
        var reference = GenerateReference();
        var totalPrice = Math.Round(flight.PricePerPassenger * passengerCount, 2, MidpointRounding.AwayFromZero);

        var booking = new Booking
        {
            BookingReference = reference,
            FlightSnapshot = flight,
            PassengerCount = passengerCount,
            Passengers = [.. passengers],
            TotalPrice = totalPrice,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await repository.SaveAsync(booking, ct);
        return booking;
    }

    public Task<Booking?> GetByReferenceAsync(string reference, CancellationToken ct = default) =>
        repository.FindByReferenceAsync(reference, ct);

    private static string GenerateReference()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var bytes = RandomNumberGenerator.GetBytes(8);
        var sb = new StringBuilder("SR-");
        foreach (var b in bytes)
            sb.Append(chars[b % chars.Length]);
        return sb.ToString();
    }
}
