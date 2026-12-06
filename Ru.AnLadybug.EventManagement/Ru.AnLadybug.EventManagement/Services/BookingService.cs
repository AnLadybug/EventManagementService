using Ru.AnLadybug.EventManagement.Interfaces;
using Ru.AnLadybug.EventManagement.Models.Booking;
using System.Collections.Concurrent;

namespace Ru.AnLadybug.EventManagement.Services;

public class BookingService(IEventService eventService) : IBookingService
{
    private readonly ConcurrentDictionary<Guid, Booking> _bookings = [];

    public Task<Booking> CreateBookingAsync(Guid eventId)
    {
        var targetEvent = eventService.Get(eventId);
        if (targetEvent is null) throw new KeyNotFoundException($"Событие с ID {eventId} не найдено.");

        var booking = new Booking(eventId);
        _bookings.TryAdd(booking.Id, booking);

        return Task.FromResult(booking);
    }

    public Task<Booking?> GetBookingByIdAsync(Guid bookingId)
    {
        _bookings.TryGetValue(bookingId, out var findBooking);
        return Task.FromResult(findBooking);
    }
}
