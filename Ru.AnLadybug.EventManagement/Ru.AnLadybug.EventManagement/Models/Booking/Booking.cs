using Ru.AnLadybug.EventManagement.Enums;

namespace Ru.AnLadybug.EventManagement.Models.Booking;

public class Booking
{
    public Guid Id { get; private set; }
    public Guid EventId { get; private set; }
    public BookingStatus Status { get; private set; }
    public DateTime? ProcessedAt { get; private set; }

    public Booking (Guid id, Guid eventId, BookingStatus status, DateTime? processedAt)
    {
        Id = id;
        EventId = eventId;
        Status = status;
        ProcessedAt = processedAt;
    }
}
