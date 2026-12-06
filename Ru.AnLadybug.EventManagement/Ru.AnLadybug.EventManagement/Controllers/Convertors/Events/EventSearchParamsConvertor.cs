using Ru.AnLadybug.EventManagement.Models.Events.Search;
using Ru.AnLadybug.EventManagement.ModelsDto.Events;

namespace Ru.AnLadybug.EventManagement.Controllers.Convertors.Events;

public static class EventSearchParamsConvertor
{
    public static EventSearchParams ToSearchParams(EventSearchParamsDto dto)
    {
        return EventSearchParams.CreatePage(
            dto.Title,
            dto.From,
            dto.To,
            dto.Page,
            dto.PageSize);   
    }
}
