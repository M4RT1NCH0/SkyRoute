using SkyRoute.Application.Flights.Pricing;
using SkyRoute.Domain.Entities;
using SkyRoute.Domain.Enums;

namespace SkyRoute.Application.Flights;

public class FlightSearchService(
    IEnumerable<IFlightProvider> providers,
    IEnumerable<IPricingStrategy> pricingStrategies)
{
    private readonly Dictionary<Provider, IPricingStrategy> _pricing =
        pricingStrategies.ToDictionary(s => GetProviderForStrategy(s));

    private static Provider GetProviderForStrategy(IPricingStrategy s) => s switch
    {
        GlobalAirPricingStrategy => Provider.GlobalAir,
        BudgetWingsPricingStrategy => Provider.BudgetWings,
        _ => throw new InvalidOperationException($"No provider mapping for strategy {s.GetType().Name}")
    };

    public async Task<IReadOnlyList<FlightResult>> SearchAsync(
        string origin,
        string destination,
        DateOnly departureDate,
        int passengers,
        CabinClass cabinClass,
        CancellationToken ct = default)
    {
        // Fan-out to all providers in parallel
        var tasks = providers.Select(p => p.SearchAsync(origin, destination, departureDate, cabinClass, ct));
        var providerResults = await Task.WhenAll(tasks);

        var results = new List<FlightResult>();
        foreach (var flights in providerResults)
        {
            foreach (var flight in flights)
            {
                var strategy = _pricing.TryGetValue(flight.Provider, out var s)
                    ? s
                    : throw new InvalidOperationException($"No pricing strategy registered for {flight.Provider}");

                var pricePerPassenger = strategy.Apply(flight.BaseFare);
                var totalPrice = Math.Round(pricePerPassenger * passengers, 2, MidpointRounding.AwayFromZero);

                results.Add(new FlightResult
                {
                    FlightNumber = flight.FlightNumber,
                    Provider = flight.Provider,
                    Origin = flight.Origin,
                    Destination = flight.Destination,
                    DepartureTime = flight.DepartureTime,
                    ArrivalTime = flight.ArrivalTime,
                    DurationMinutes = flight.DurationMinutes,
                    CabinClass = flight.CabinClass,
                    BaseFare = flight.BaseFare,
                    AvailableSeats = flight.AvailableSeats,
                    PricePerPassenger = pricePerPassenger,
                    TotalPrice = totalPrice,
                    Currency = "USD"
                });
            }
        }

        return results;
    }
}
