
using EmployeeManagement.Business.Exceptions;
using FluentValidation;

public class ExceptionMiddleware:Exception
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next,
                               ILogger<ExceptionMiddleware> logger)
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
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex.Message);

            await HandleExceptionAsync(context, 404, ex.Message);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex.Message);

            await HandleExceptionAsync(context, 400, ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex.Message);

            await HandleExceptionAsync(context, 401, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Internal Server Error");

            await HandleExceptionAsync(context, 500, "Something went wrong");
        }
    }

    private static Task HandleExceptionAsync(HttpContext context,
                                             int statusCode,
                                             string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = new
        {
            StatusCode = statusCode,
            Message = message
        };

        return context.Response.WriteAsJsonAsync(response);
    }
}