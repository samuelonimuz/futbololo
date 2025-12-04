namespace Hattrick.Infrastructure.WebApi.Shared.Validators;

using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

public sealed class BodyValidatorFilter<TRequest>(
    ILogger<BodyValidatorFilter<TRequest>> logger
) : IEndpointFilter where TRequest : class
{
    private readonly ILogger<BodyValidatorFilter<TRequest>> _logger = logger;

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        _logger.LogInformation("Filtering request for {RequestType}.", typeof(TRequest).Name);

        var httpContext = context.HttpContext;
        if (httpContext.Request.Method == HttpMethods.Get || (httpContext.Request.ContentLength ?? 0) == 0)
            return await next(context);

        httpContext.Request.EnableBuffering();
        httpContext.Request.Body.Position = 0;

        var body = context.Arguments.OfType<TRequest>().FirstOrDefault()
            ?? throw new ArgumentException("Request body is null.");

        httpContext.Request.Body.Position = 0;

        var validationContext = new ValidationContext(body);
        var validationResults = new List<ValidationResult>();

        if (!Validator.TryValidateObject(body, validationContext, validationResults, validateAllProperties: true))
        {
            var errors = validationResults
                .SelectMany(result => result.MemberNames.Select(memberName => new { memberName, error = result.ErrorMessage }))
                .GroupBy(x => x.memberName)
                .ToDictionary(g => g.Key, g => g.Select(x => x.error!).ToArray());

            return Results.ValidationProblem(errors, "Request validation failed", statusCode: 400);
        }

        return await next(context);
    }
}