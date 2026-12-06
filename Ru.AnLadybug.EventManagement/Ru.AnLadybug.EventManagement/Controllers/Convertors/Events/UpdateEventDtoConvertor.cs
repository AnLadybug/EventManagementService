using Ru.AnLadybug.EventManagement.Models.Events.Update;
using Ru.AnLadybug.EventManagement.ModelsDto.Events;

namespace Ru.AnLadybug.EventManagement.Controllers.Convertors.Events;

public static class UpdateEventDtoConvertor
{
    public static UpdateEvent ToUpdateEvent(UpdateEventDto input)
    {
        return new UpdateEvent
        {
            Title = input.Title,
            Description = input.Description?.Trim() ?? string.Empty,
            StartAt = input.StartAt!.Value,
            EndAt = input.EndAt!.Value,
        };
    }
}
