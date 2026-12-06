using Ru.AnLadybug.EventManagement.Models.Common;
using Ru.AnLadybug.EventManagement.Models.Events;
using Ru.AnLadybug.EventManagement.ModelsDto.Common;
using Ru.AnLadybug.EventManagement.ModelsDto.Events;

namespace Ru.AnLadybug.EventManagement.Controllers.Convertors.Events;

public static class PaginatedResultConvertor
{
    public static PaginatedResultDto<EventDto> ToDto(PaginatedResult<Event> input)
    {
        return new PaginatedResultDto<EventDto>
        {
            TotalCount = input.TotalCount,
            Items = [.. input.Items.Select(EventConvertor.ToDto)],
            PageNumber = input.PageNumber,
            PageSize = input.PageSize
        };
    }
}