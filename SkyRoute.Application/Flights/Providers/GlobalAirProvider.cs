using SkyRoute.Domain.Entities;
using SkyRoute.Domain.Enums;

namespace SkyRoute.Application.Flights.Providers;

public class GlobalAirProvider : IFlightProvider
{
    public Provider Provider => Provider.GlobalAir;

    public Task<IReadOnlyList<Flight>> SearchAsync(
        string origin, string destination, DateOnly departureDate, CabinClass cabinClass, CancellationToken ct = default)
    {
        // Deterministic seed based on route so results are stable across calls
        var seed = HashCode.Combine(origin, destination, cabinClass);
        var rng = new Random(seed);

        var flights = new List<Flight>();

        // GlobalAir returns 2-3 flights; some route combos return fewer (empty state testing)
        var count = (Math.Abs(seed) % 3) + 1;

        for (int i = 0; i < count; i++)
        {
            var departureHour = 6 + rng.Next(0, 16);
            var departureMinute = rng.Next(0, 4) * 15;
            var durationMinutes = 60 + rng.Next(0, 600);
            var departure = new DateTimeOffset(
                departureDate.Year, departureDate.Month, departureDate.Day,
                departureHour, departureMinute, 0, TimeSpan.FromHours(-3));
            var arrival = departure.AddMinutes(durationMinutes);

            var baseFare = cabinClass switch
            {
                CabinClass.Economy => 300m + rng.Next(0, 500),
                CabinClass.Business => 900m + rng.Next(0, 800),
                CabinClass.First => 2000m + rng.Next(0, 1500),
                _ => 300m
            };

            flights.Add(new Flight
            {
                FlightNumber = $"GA{100 + i + (Math.Abs(seed) % 900):D3}",
                Provider = Provider.GlobalAir,
                Origin = origin,
                Destination = destination,
                DepartureTime = departure,
                ArrivalTime = arrival,
                DurationMinutes = durationMinutes,
                CabinClass = cabinClass,
                BaseFare = baseFare,
                AvailableSeats = 5 + rng.Next(0, 50)
            });
        }

        return Task.FromResult<IReadOnlyList<Flight>>(flights);
    }
}
