using System.ComponentModel.DataAnnotations;

namespace Ru.AnLadybug.EventManagement.Models.Events.Search;

public class EventSearchParams
{
    public const int DefaultPage = MinPage;
    public const int DefaultPageSize = 10;
    public const int MinPage = 1;
    public const int MinPageSize = 1;
    public const int MaxPageSize = 100;

    public string? Title { get; }
    public DateTime? From { get; }
    public DateTime? To { get; }
    public int Page { get; }
    public int PageSize { get; }

    private EventSearchParams(
        string? title,
        DateTime? from,
        DateTime? to,
        int page,
        int pageSize)
    {
        Title = title;
        From = from; 
        To = to; 
        Page = page; 
        PageSize = pageSize;
    }

    public static EventSearchParams CreatePage(
        string? title,
        DateTime? from,
        DateTime? to,
        int? page,
        int? pageSize)
    {
        if (from.HasValue && to.HasValue && to <= from)
            throw new ValidationException("Дата и время окончания события должны быть строго позже начала события");

        if (page.HasValue && page < MinPage)
            throw new ValidationException($"Номер страницы должен быть не меньше {MinPage}.");

        if (pageSize.HasValue && (pageSize < MinPageSize || pageSize > MaxPageSize))
            throw new ValidationException($"Размер страницы должен быть в диапазоне от {MinPageSize} до {MaxPageSize}.");

        if (page.HasValue && pageSize.HasValue && (long)(page - 1) * pageSize > int.MaxValue)
            throw new ValidationException("Запрашиваемый номер страницы выходит за допустимые пределы.");

        var pageFinal = page ?? DefaultPage;
        var pageSizeFinal = pageSize ?? DefaultPageSize;

        var normalizedTitle = string.IsNullOrWhiteSpace(title) ? null : title.Trim();

        var result = new EventSearchParams(normalizedTitle, from, to, pageFinal, pageSizeFinal);
        return result;
    }
}
