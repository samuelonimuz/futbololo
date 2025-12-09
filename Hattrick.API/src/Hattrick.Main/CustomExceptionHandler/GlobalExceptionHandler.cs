using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;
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

        if (exception is BadHttpRequestException badReqEx && 
            badReqEx.InnerException is JsonException jsonEx)
        {
            Console.WriteLine($"JSON Exception Message: {jsonEx.Message}");
            
            var missingFields = ExtractMissingFields(jsonEx);
            Console.WriteLine($"Extracted missing fields: [{string.Join(", ", missingFields)}]");
            
            if (missingFields.Count > 0)
            {
                var errors = new Dictionary<string, string[]>();
                foreach (var field in missingFields)
                {
                    errors[field] = new[] { $"The {field} field is required." };
                }
                problemDetails.Extensions["errors"] = errors;
                problemDetails.Detail = "Request body is missing required fields";
            }
        }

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
            BadHttpRequestException badReqEx when badReqEx.InnerException is JsonException => (400, "Bad Request", "Invalid request body"),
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

    private static List<string> ExtractMissingFields(JsonException jsonException)
    {
        var missingFields = new List<string>();
        
        var exceptionMessage = jsonException.Message;
        
        var pattern = @"including:\s*'([^']+)'(?:\s*;\s*'([^']+)')*";
        var match = Regex.Match(exceptionMessage, pattern);
        
        if (match.Success)
        {
            var fieldMatches = Regex.Matches(match.Value, @"'([^']+)'");
            foreach (Match fieldMatch in fieldMatches)
            {
                var fieldName = fieldMatch.Groups[1].Value;
                if (!string.IsNullOrEmpty(fieldName) && !missingFields.Contains(fieldName))
                {
                    missingFields.Add(fieldName);
                }
            }
        }
        else
        {
            var altPattern1 = @"missing\s+properties:\s*'([^']+)'(?:\s*;\s*'([^']+)')*";
            var altMatch1 = Regex.Match(exceptionMessage, altPattern1, RegexOptions.IgnoreCase);
            
            if (altMatch1.Success)
            {
                var fieldMatches = Regex.Matches(altMatch1.Value, @"'([^']+)'");
                foreach (Match fieldMatch in fieldMatches)
                {
                    var fieldName = fieldMatch.Groups[1].Value;
                    if (!string.IsNullOrEmpty(fieldName) && !missingFields.Contains(fieldName))
                    {
                        missingFields.Add(fieldName);
                    }
                }
            }
            else
            {
                var altPattern2 = @"required\s+properties:\s*'([^']+)'(?:\s*;\s*'([^']+)')*";
                var altMatch2 = Regex.Match(exceptionMessage, altPattern2, RegexOptions.IgnoreCase);
                
                if (altMatch2.Success)
                {
                    var fieldMatches = Regex.Matches(altMatch2.Value, @"'([^']+)'");
                    foreach (Match fieldMatch in fieldMatches)
                    {
                        var fieldName = fieldMatch.Groups[1].Value;
                        if (!string.IsNullOrEmpty(fieldName) && !missingFields.Contains(fieldName))
                        {
                            missingFields.Add(fieldName);
                        }
                    }
                }
                else
                {
                    var fallbackPattern = @"property\s*'([^']+)'";
                    var fallbackMatch = Regex.Match(exceptionMessage, fallbackPattern, RegexOptions.IgnoreCase);
                    if (fallbackMatch.Success)
                    {
                        var fieldName = fallbackMatch.Groups[1].Value;
                        if (!string.IsNullOrEmpty(fieldName))
                        {
                            missingFields.Add(fieldName);
                        }
                    }
                }
            }
        }
        return missingFields;
    }
}