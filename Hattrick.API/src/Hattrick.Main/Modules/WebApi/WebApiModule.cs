using Microsoft.OpenApi.Models;
using System;

public static class WebApiModule
{
    public static IServiceCollection AddWebApiModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddHealthChecks();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", BuildOpenApiInfo(configuration));
            // Optionally, set the server URL if needed:
            var serverUrl = configuration["WebApi:applicationUrl"];
            if (!string.IsNullOrEmpty(serverUrl))
            {
                options.AddServer(new OpenApiServer { Url = serverUrl });
            }
        });

        return services
            .AddProblemDetails()
            .AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                {
                    builder
                        .WithExposedHeaders("*")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowAnyOrigin();
                });
            })
            .AddUseCases();

    }

    public static WebApplication UseWebApiModule(this WebApplication app)
    {
        app.UseCors();
        if (!app.Environment.IsProduction())
            app.UseSwagger().UseSwaggerUI();

        app
            .UseCors()
            .UseHttpsRedirection();

        app.MapHealthChecks("/health");
        // later updaten naar return app.MapRoutes()
        return app;
    }

    private static OpenApiInfo BuildOpenApiInfo(
        this IConfiguration configuration
    )
    {
        return new OpenApiInfo
        {
            Version = configuration["WebApi:Version"],
            Title = configuration["WebApi:Title"],
            Description = configuration["WebApi:Description"],
            Contact = new OpenApiContact
            {
                Name = configuration["WebApi:Contact:Name"],
                Email = configuration["WebApi:Contact:Email"]
            },
        };
    }
}
