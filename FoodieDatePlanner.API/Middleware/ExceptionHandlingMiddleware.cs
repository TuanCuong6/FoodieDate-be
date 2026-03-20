using System.Net;
using System.Text.Json;
using FoodieDatePlanner.Application.DTOs.Common;
using FoodieDatePlanner.Domain.Exceptions;

namespace FoodieDatePlanner.API.Middleware;

/// <summary>
/// Global exception handling middleware
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, 
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "An error occurred: {Message}", exception.Message);

        var response = context.Response;
        response.ContentType = "application/json";

        var errorResponse = exception switch
        {
            NotFoundException => (HttpStatusCode.NotFound, 
                ApiResponse<object>.ErrorResponse(exception.Message)),
            ValidationException validationEx => (HttpStatusCode.BadRequest, 
                ApiResponse<object>.ErrorResponse(validationEx.Message, validationEx.Errors)),
            DomainException => (HttpStatusCode.BadRequest, 
                ApiResponse<object>.ErrorResponse(exception.Message)),
            _ => (HttpStatusCode.InternalServerError, 
                ApiResponse<object>.ErrorResponse("Đã có lỗi xảy ra, vui lòng thử lại sau"))
        };

        response.StatusCode = (int)errorResponse.Item1;
        await response.WriteAsync(JsonSerializer.Serialize(errorResponse.Item2));
    }
}
