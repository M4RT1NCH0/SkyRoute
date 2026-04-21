using SkyRoute.Domain.Entities;
using SkyRoute.Domain.Enums;

namespace SkyRoute.Application.Flights;

public interface IFlightProvider
{
    Provider Provider { get; }
    Task<IReadOnlyList<Flight>> SearchAsync(string origin, string destination, DateOnly departureDate, CabinClass cabinClass, CancellationToken ct = default);
}
