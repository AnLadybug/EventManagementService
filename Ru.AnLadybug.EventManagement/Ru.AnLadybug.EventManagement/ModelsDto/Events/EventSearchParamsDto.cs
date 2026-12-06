using Ru.AnLadybug.EventManagement.Models.Events.Search;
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
    /// Не может состоять только из пробелов, цифр и спецсимволов
    /// </summary>
    /// <example>2026</example>
    [RegularExpression(
        @"[\s\S]*[^\s\p{C}][\s\S]*", 
        ErrorMessage = "Название события не может состоять только из пробелов и управляющих символов.")]
    public string? Title { get; set; }

    /// <summary>
    /// Начальная дата диапазона (включительно).
    /// </summary>
    /// <example>2026-08-15T10:00:00Z</example>
    public DateTime? From { get; set; }

    /// <summary>
    /// Конечная дата диапазона (включительно).
    /// </summary>
    /// <example>2026-08-15T11:00:00Z</example>
    public DateTime? To { get; set; }

    /// <summary>
    /// Номер страницы (начиная с 1).
    /// </summary>
    /// <example>1</example>
    [DefaultValue(EventSearchParams.DefaultPage)]
    [Range(
        EventSearchParams.MinPage, 
        int.MaxValue, 
        ErrorMessage = "Номер страницы должен быть не меньше {1}.")]
    public int? Page { get; set; }

    /// <summary>
    /// Количество элементов на странице (от 1 до 100).
    /// </summary>
    /// <example>10</example>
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
