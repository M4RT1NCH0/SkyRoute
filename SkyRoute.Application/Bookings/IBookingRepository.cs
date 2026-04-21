using SkyRoute.Domain.Entities;

namespace SkyRoute.Application.Bookings;

public interface IBookingRepository
{
    Task SaveAsync(Booking booking, CancellationToken ct = default);
    Task<Booking?> FindByReferenceAsync(string reference, CancellationToken ct = default);
}
