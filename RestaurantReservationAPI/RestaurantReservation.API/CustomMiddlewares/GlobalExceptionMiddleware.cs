using System.Net;
using System.Text.Json;
using RestaurantReservation.Domain.CustomExceptions;

namespace RestaurantReservation.API.CustomMiddlewares;

public class GlobalExceptionMiddleware
{
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(ILogger<GlobalExceptionMiddleware> logger, RequestDelegate next)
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
        catch(Exception ex)
        {
            await HandleExceptionAsync(context, ex);    
        }
    }
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        string message = exception switch
        {
            RemoteServiceException remote => remote.ErrorMessage ?? exception.Message,
            _ => exception.Message
        };

        HttpStatusCode statusCode = exception switch
        {
            NotFoundException => HttpStatusCode.NotFound,
            DomainException => HttpStatusCode.BadRequest,
            InvalidOperationException => HttpStatusCode.BadRequest,
            RemoteServiceException remote => (HttpStatusCode)remote.StatusCode,
            _ => HttpStatusCode.InternalServerError
        };
        
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            error = message,
            status = (int)statusCode,
        };
        
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}