using Ru.AnLadybug.EventManagement.Models.Booking;

namespace Ru.AnLadybug.EventManagement.Interfaces;

public interface IBookingService
{
    Task<Booking> CreateBookingAsync(Guid eventId);
    Task<Booking?> GetBookingByIdAsync(Guid bookingId);
}
