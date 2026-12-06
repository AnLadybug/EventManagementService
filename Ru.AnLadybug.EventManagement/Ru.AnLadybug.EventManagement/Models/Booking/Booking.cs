using Ru.AnLadybug.EventManagement.Enums;

namespace Ru.AnLadybug.EventManagement.Models.Booking;

public class Booking
{
    public Guid Id { get; private set; }
    public Guid EventId { get; private set; }
    public BookingStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }

    public Booking (Guid eventId)
    {
        Id = Guid.NewGuid();
        EventId = eventId;
        Status = BookingStatus.Pending;
        CreatedAt = DateTime.Now;
    }

    public void SetConfirmStatus()
    {
        ProcessedAt = DateTime.Now;
        Status = BookingStatus.Confirmed;
    }

    public void SetRejectStatus()
    {
        ProcessedAt = DateTime.Now;
        Status = BookingStatus.Rejected;
    }
}
