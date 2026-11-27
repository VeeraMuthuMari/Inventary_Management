using System.Net;
using System.Text.Json;
using Inventory.Core.Exceptions;
using Inventory.Core.Responses;

namespace Inventory.API.Middleware;

public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = exception switch
        {
            FluentValidation.ValidationException fluentValidation => (
                HttpStatusCode.BadRequest,
                "One or more validation errors occurred.",
                fluentValidation.Errors.Select(error => error.ErrorMessage).ToArray()),
            Inventory.Core.Exceptions.ValidationException validation => (
                HttpStatusCode.BadRequest,
                validation.Message,
                validation.Errors.SelectMany(pair => pair.Value).ToArray()),
            NotFoundException notFound => (
                HttpStatusCode.NotFound,
                notFound.Message,
                Array.Empty<string>()),
            UnauthorizedException unauthorized => (
                HttpStatusCode.Unauthorized,
                unauthorized.Message,
                Array.Empty<string>()),
            BusinessException business => (
                HttpStatusCode.UnprocessableEntity,
                business.Message,
                Array.Empty<string>()),
            DatabaseException database => (
                HttpStatusCode.InternalServerError,
                "A database operation could not be completed.",
                Array.Empty<string>()),
            _ => (
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred.",
                Array.Empty<string>())
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
        else
            logger.LogWarning(exception, "Request failed with {StatusCode}: {Method} {Path}", (int)statusCode, context.Request.Method, context.Request.Path);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        var response = ApiResponse<object>.Failure(message, errors, (int)statusCode);
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }
}
