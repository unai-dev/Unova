using System.Net;
using System.Text.Json;
using Unova.Contracts.Responses;
using Unova.Domain.Exceptions;

namespace Unova.API.Middlewares;

public class UnovaCatchMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<UnovaCatchMiddleware> _logger;

    public UnovaCatchMiddleware(RequestDelegate next, ILogger<UnovaCatchMiddleware> logger)
    {
        _logger = logger;
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción capturada en el middleware global");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var statusCode = ex switch
        {
            NotFoundException => HttpStatusCode.NotFound,
            BadRequestException => HttpStatusCode.BadRequest,
            ForbiddenException => HttpStatusCode.Forbidden,
            UnauthorizedAccessException => HttpStatusCode.Unauthorized,
            _ => HttpStatusCode.InternalServerError,
        };

        var response = new MiddlewareExceptionResponse(
            statusCode,
            statusCode == HttpStatusCode.InternalServerError
            ? "Ha ocurrido un error inesperado en el servidor. Por favor, inténtelo de nuevo más tarde."
            : ex.Message
        );

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));


    }
}