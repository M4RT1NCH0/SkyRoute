using SkyRoute.Domain.Entities;
using SkyRoute.Domain.Enums;

namespace SkyRoute.Application.Flights.Providers;

public class BudgetWingsProvider : IFlightProvider
{
    public Provider Provider => Provider.BudgetWings;

    public Task<IReadOnlyList<Flight>> SearchAsync(
        string origin, string destination, DateOnly departureDate, CabinClass cabinClass, CancellationToken ct = default)
    {
        var seed = HashCode.Combine(destination, origin, cabinClass); // different seed order from GlobalAir
        var rng = new Random(seed);

        var flights = new List<Flight>();

        // BudgetWings returns 1-2 flights; uses different seed so results differ from GlobalAir
        var count = (Math.Abs(seed) % 2) + 1;

        // BudgetWings only flies Economy and Business
        if (cabinClass == CabinClass.First)
            return Task.FromResult<IReadOnlyList<Flight>>([]);

        for (int i = 0; i < count; i++)
        {
            var departureHour = 5 + rng.Next(0, 18);
            var departureMinute = rng.Next(0, 4) * 15;
            var durationMinutes = 90 + rng.Next(0, 480);
            var departure = new DateTimeOffset(
                departureDate.Year, departureDate.Month, departureDate.Day,
                departureHour, departureMinute, 0, TimeSpan.FromHours(-3));
            var arrival = departure.AddMinutes(durationMinutes);

            var baseFare = cabinClass switch
            {
                CabinClass.Economy => 20m + rng.Next(0, 200),
                CabinClass.Business => 250m + rng.Next(0, 400),
                _ => 20m
            };

            flights.Add(new Flight
            {
                FlightNumber = $"BW{200 + i + (Math.Abs(seed) % 800):D3}",
                Provider = Provider.BudgetWings,
                Origin = origin,
                Destination = destination,
                DepartureTime = departure,
                ArrivalTime = arrival,
                DurationMinutes = durationMinutes,
                CabinClass = cabinClass,
                BaseFare = baseFare,
                AvailableSeats = 2 + rng.Next(0, 30)
            });
        }

        return Task.FromResult<IReadOnlyList<Flight>>(flights);
    }
}
