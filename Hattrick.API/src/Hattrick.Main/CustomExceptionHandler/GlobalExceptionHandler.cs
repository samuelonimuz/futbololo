using System;
using Hattrick.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Hattrick.Main.CustomExceptionHandler;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Exception occurred: {Message}", exception.Message);

        var (statusCode, title, detail) = GetExceptionDetails(exception);

        httpContext.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static (int statusCode, string title, string detail) GetExceptionDetails(Exception exception)
    {
        return exception switch
        {
            ValidationException => (400, "Validation Error", exception.Message),
            DomainException => (400, "Business Rule Violation", exception.Message),
            ResourceNotFoundException => (404, "Resource Not Found", exception.Message),
            ArgumentException => (400, "Invalid Argument", exception.Message),
            UnauthorizedAccessException => (401, "Unauthorized", exception.Message),
            InvalidOperationException => (400, "Invalid Operation", exception.Message),
            NotImplementedException => (501, "Not Implemented", exception.Message),
            TimeoutException => (408, "Request Timeout", exception.Message),
            DbUpdateException dbEx when dbEx.InnerException is PostgresException postgresEx && postgresEx.SqlState == "23505" => HandleDuplicateKeyException(postgresEx),
            PostgresException postgresEx when postgresEx.SqlState == "23505" => HandleDuplicateKeyException(postgresEx),
            _ => (500, "Internal Server Error", exception.Message)
        };
    }

    private static (int statusCode, string title, string detail) HandleDuplicateKeyException(PostgresException exception)
    {
        var constraintName = exception.ConstraintName ?? "unknown";
        var detail = constraintName switch
        {
            "IX_Users_Email" => "A user with this email address already exists.",
            "IX_Users_Username" => "This username is already taken.",
            _ => $"A duplicate key violation occurred: {exception.Message}"
        };

        return (409, "Conflict", detail);
    }
}