using Ru.AnLadybug.EventManagement.Models.Events;
using Ru.AnLadybug.EventManagement.ModelsDto.Events;

namespace Ru.AnLadybug.EventManagement.Controllers.Convertors.Events;

public static class EventConvertor
{
    public static EventDto ToDto(Event input)
    {
        return new EventDto
        {
            Id = input.Id,
            Title = input.Title,
            Description = input.Description,
            StartAt = input.StartAt,
            EndAt = input.EndAt
        };
    }
}
