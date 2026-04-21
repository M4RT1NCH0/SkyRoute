using System.Collections.Concurrent;
using SkyRoute.Application.Bookings;
using SkyRoute.Domain.Entities;

namespace SkyRoute.Infrastructure;

public class InMemoryBookingRepository : IBookingRepository
{
    private readonly ConcurrentDictionary<string, Booking> _store = new();

    public Task SaveAsync(Booking booking, CancellationToken ct = default)
    {
        _store[booking.BookingReference] = booking;
        return Task.CompletedTask;
    }

    public Task<Booking?> FindByReferenceAsync(string reference, CancellationToken ct = default) =>
        Task.FromResult(_store.TryGetValue(reference, out var booking) ? booking : null);
}
