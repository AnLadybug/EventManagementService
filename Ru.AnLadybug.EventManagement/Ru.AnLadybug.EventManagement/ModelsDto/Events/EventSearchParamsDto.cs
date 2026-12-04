using Ru.AnLadybug.EventManagement.Models.Search;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Ru.AnLadybug.EventManagement.ModelsDto.Events;

/// <summary>
/// Параметры запроса для фильтрации и пагинации списка событий.
/// </summary>
public class EventSearchParamsDto : IValidatableObject
{
    /// <summary>
    /// Название события (поиск по частичному совпадению).
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Начальная дата диапазона (включительно).
    /// </summary>
    public DateTime? From { get; set; }

    /// <summary>
    /// Конечная дата диапазона (включительно).
    /// </summary>
    public DateTime? To { get; set; }

    /// <summary>
    /// Номер страницы (начиная с 1).
    /// </summary>
    [DefaultValue(EventSearchParams.DefaultPage)]
    [Range(
        EventSearchParams.MinPage, 
        int.MaxValue, 
        ErrorMessage = "Номер страницы должен быть не меньше {1}.")]
    public int? Page { get; set; }

    /// <summary>
    /// Количество элементов на странице (от 1 до 100).
    /// </summary>
    [DefaultValue(EventSearchParams.DefaultPageSize)]
    [Range(
        EventSearchParams.MinPageSize, 
        EventSearchParams.MaxPageSize, 
        ErrorMessage = "Размер страницы должен быть от {1} до {2}.")]
    public int? PageSize { get; set; }

    /// <summary>
    /// Проверить временные рамки при пагинации списка событий.
    /// </summary>
    /// <param name="validationContext">Контекст выполнения валидации.</param>
    /// <returns>Результат проверки корректности дат.</returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (From.HasValue && To.HasValue && To <= From)
        {
            yield return new ValidationResult(
                "Дата и время окончания события должны быть строго позже начала события",
                [nameof(From), nameof(To)]
            );
        }
    }
}
