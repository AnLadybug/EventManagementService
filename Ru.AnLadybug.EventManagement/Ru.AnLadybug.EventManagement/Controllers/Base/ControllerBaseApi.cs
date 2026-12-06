using Microsoft.AspNetCore.Mvc;

namespace Ru.AnLadybug.EventManagement.Controllers.Base;

[Route("api/[controller]")]
[ApiController]
public abstract class ControllerBaseApi : ControllerBase
{
    protected ObjectResult ResourceNotFound<TId>(string resourceName, TId id) where TId : notnull
    {
        return Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Ресурс не найден",
            detail: $"{resourceName} с идентификатором {id} не найдено");
    }
}
