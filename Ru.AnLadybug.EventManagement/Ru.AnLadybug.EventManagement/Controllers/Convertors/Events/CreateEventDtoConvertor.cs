using Ru.AnLadybug.EventManagement.Models.Events.Create;
using Ru.AnLadybug.EventManagement.ModelsDto.Events;

namespace Ru.AnLadybug.EventManagement.Controllers.Convertors.Events;

public static class CreateEventDtoConvertor
{
    public static CreateEvent ToCreateEvent(CreateEventDto input)
    {
        return new CreateEvent
        {
            Title = input.Title.Trim(),
            Description = input.Description?.Trim() ?? string.Empty,
            StartAt = input.StartAt!.Value,
            EndAt = input.EndAt!.Value,
        };
    }
}