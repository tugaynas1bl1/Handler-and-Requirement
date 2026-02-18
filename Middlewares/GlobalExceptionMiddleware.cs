using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace Handler_and_Requirement_for_TaskStatus.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        _logger.LogError(ex, "Unhandled exception occured while prosessing request");
        context.Response.ContentType = "application/problem+json";

        ProblemDetails problem;
        int statusCode;

        switch (ex)
        {
            case ValidationException validationException:
                statusCode = (int) HttpStatusCode.BadRequest;
                problem = CreateValidationPromblemDetails(context, validationException, statusCode);
                break;
            case KeyNotFoundException:
                statusCode = (int)HttpStatusCode.NotFound;
                problem = CreatePromblemDetails(context, statusCode, "Resource not found", ex.Message);
                break;
            default:
                break;
        }
    }

    private ProblemDetails CreateValidationPromblemDetails(
        HttpContext context, 
        ValidationException validationException,
        int statusCode)
    {
        return new ProblemDetails
        {
            Type = $"https://httpstatuses.com/{statusCode}",
            Title = "One more validation error occured",
            Status = statusCode,
            Instance = context.Request.Path
        };
    }

    private ProblemDetails CreatePromblemDetails(
        HttpContext context, 
        int statusCode, 
        string title, 
        string? detail = null)
    {
        return new ProblemDetails
        {
            Type = $"https://httpstatuses.com/{statusCode}",
            Title = title,
            Status = statusCode,
            Instance = context.Request.Path
        };
    }
}
