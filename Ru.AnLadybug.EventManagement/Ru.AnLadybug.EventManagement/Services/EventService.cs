using Ru.AnLadybug.EventManagement.Interfaces;
using Ru.AnLadybug.EventManagement.Models.Common;
using Ru.AnLadybug.EventManagement.Models.Events;
using Ru.AnLadybug.EventManagement.Models.Events.Create;
using Ru.AnLadybug.EventManagement.Models.Events.Search;
using Ru.AnLadybug.EventManagement.Models.Events.Update;
using System.Collections.Concurrent;

namespace Ru.AnLadybug.EventManagement.Services;

public class EventService : IEventService
{
    private readonly ConcurrentDictionary<Guid, Event> _events = [];

    public PaginatedResult<Event> GetAll(EventSearchParams filter)
    {
        var valueEvents = _events.Values;
        List<Event> filtered = [.. Query(valueEvents, filter)
            .OrderBy(e => e.StartAt)
            .ThenBy(e => e.Id)];
  
        var page = filtered
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize);

        var result = new PaginatedResult<Event>
        {
            TotalCount = filtered.Count,
            Items = [.. page],
            PageNumber = filter.Page,
            PageSize = filter.PageSize
        };
        return result;
    }

    private static IEnumerable<Event> Query(IEnumerable<Event> query, EventSearchParams filter)
    {
        if (!string.IsNullOrEmpty(filter.Title))
            query = query.Where(e => e.Title.Contains(filter.Title, StringComparison.CurrentCultureIgnoreCase));
        if (filter.From.HasValue)
            query = query.Where(e => e.StartAt >= filter.From);
        if (filter.To.HasValue)
            query = query.Where(e => e.EndAt <= filter.To);

        return query;
    }

    public Event? Get(Guid id)
    {
        _events.TryGetValue(id, out var findEvent);
        return findEvent;
    }

    public Event Create(CreateEvent createEvent)
    {
        var ev = new Event(
            createEvent.Title,
            createEvent.StartAt,
            createEvent.EndAt,
            createEvent.Description);
        _events.TryAdd(ev.Id, ev);
        return ev;            
    }

    public Event? Update(Guid id, UpdateEvent updateEvent)
    {
        var findEvent = Get(id);
        if (findEvent == null) return null;

        findEvent.Update(
            updateEvent.Title,
            updateEvent.StartAt,
            updateEvent.EndAt,
            updateEvent.Description);
        return findEvent;
    }

    public bool Delete(Guid id)
    {
        return _events.TryRemove(id, out _);
    }
}
