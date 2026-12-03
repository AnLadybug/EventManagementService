using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Ru.AnLadybug.EventManagement.Middlewares;

public class GlobalExceptionHandlingMiddleware(
    RequestDelegate next, 
    ILogger<GlobalExceptionHandlingMiddleware> logger,
    IWebHostEnvironment webHostEnv,
    IProblemDetailsService problemDetailsService)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger = logger;
    private readonly IWebHostEnvironment _webHostEnv = webHostEnv;
    private readonly IProblemDetailsService _problemDetailsService = problemDetailsService;

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (OperationCanceledException) when (httpContext.RequestAborted.IsCancellationRequested)
        {
           if (_logger.IsEnabled(LogLevel.Debug))
           {
                _logger.LogDebug(
                "Запрос отменен клиентом: Method={Method}, Path={Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);
           }

            if (!httpContext.Response.HasStarted)
                httpContext.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                    ex,
                    "Необработанное исключение: Method={Method}, Path={Path}",
                    httpContext.Request.Method,
                    httpContext.Request.Path
            );

            if (httpContext.Response.HasStarted)
            {
                _logger.LogWarning("Ответ уже начал отправляться клиенту. Невозможно изменить заголовки для Problem Details.");
                return;
            }

            await WriteResponse(httpContext, ex);
        }
    }

    private async Task WriteResponse(HttpContext httpContext, Exception ex)
    {
        var statusCode = GetStatusCode(ex);
        httpContext.Response.StatusCode = statusCode;

        ProblemDetails problemDetails = new()
        {
            Title = GetTitleForStatus(ex),
            Status = statusCode,
            Detail = GetDetailForStatus(statusCode, ex.Message),
            Instance = httpContext.Request.Path
        };

        ProblemDetailsContext problemDetailsContext = new()
        {
            HttpContext = httpContext,
            Exception = ex,
            ProblemDetails = problemDetails
        };

        await _problemDetailsService.WriteAsync(problemDetailsContext);
    }

    private static int GetStatusCode(Exception ex) =>
        ex switch
        {
            ValidationException => StatusCodes.Status400BadRequest,
            BadHttpRequestException => StatusCodes.Status400BadRequest,
            KeyNotFoundException => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status500InternalServerError
        };

    private static string GetTitleForStatus(Exception ex) =>
        ex switch
        {
            ValidationException => "Ошибка валидации данных",
            BadHttpRequestException => "Некорректный формат запроса",
            KeyNotFoundException => "Ресурс не найден",
            _ => "Непредвиденная ошибка сервера"
        };

    private string GetDetailForStatus(int statusCode, string message) => 
        !_webHostEnv.IsDevelopment() && statusCode == StatusCodes.Status500InternalServerError 
            ? "Непредвиденная ошибка сервера. Попробуйте повторить запрос позже."
            : message;
    
}
