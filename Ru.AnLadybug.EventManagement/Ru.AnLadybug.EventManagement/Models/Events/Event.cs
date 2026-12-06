namespace Ru.AnLadybug.EventManagement.Models.Events;

public class Event
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; } 
    public DateTime StartAt { get; private set; }
    public DateTime EndAt { get; private set; }

    public Event(string title, DateTime startAt, DateTime endAt, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Название события обязательно", nameof(title));
        if (endAt <= startAt)
            throw new ArgumentException("Дата и время окончания события должны быть строго позже начала события");

        Id = Guid.NewGuid();
        Title = title;
        StartAt = startAt;
        EndAt = endAt;
        Description = description ?? string.Empty;
    }

    public void Update(string title, DateTime startAt, DateTime endAt, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Название события обязательно", nameof(title));
        if (endAt <= startAt)
            throw new ArgumentException("Дата и время окончания события должны быть строго позже начала события");

        Title = title;
        StartAt = startAt;
        EndAt = endAt;
        Description = description ?? string.Empty;
    }

 
}
