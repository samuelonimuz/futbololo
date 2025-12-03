using System;
using System.Net.Mime;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

public static class Routes
{

    public static OpenApiInfo OpenApiInfo { get; } = new OpenApiInfo
    {
        Version = "v1",
        Title = "Football Manager API",
        Description = "Complex API for match simulation and squad management from managers point of view",
        Contact = new OpenApiContact
        {
            Name = "Robert Apostol",
            Email = "robert.apostol@student.howest.be"
        }
    };

    public static WebApplication MapRoutes(this WebApplication app)
    {
        MapHattrickRoutes(app);
        return app;
    }

    private static void MapHattrickRoutes(WebApplication app)
    {
    }
}
