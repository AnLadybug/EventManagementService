using Ru.AnLadybug.EventManagement.Models.Common;
using Ru.AnLadybug.EventManagement.Models.Events;
using Ru.AnLadybug.EventManagement.Models.Events.Create;
using Ru.AnLadybug.EventManagement.Models.Events.Search;
using Ru.AnLadybug.EventManagement.Models.Events.Update;

namespace Ru.AnLadybug.EventManagement.Interfaces;

public interface IEventService
{
    PaginatedResult<Event> GetAll(EventSearchParams filter);
    Event? Get(Guid id);
    Event Create(CreateEvent createEvent);
    Event? Update(Guid id, UpdateEvent updateEvent);
    bool Delete(Guid id);
}
