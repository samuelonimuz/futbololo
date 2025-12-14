using Hattrick.Application.MatchEngine;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.MatchEngine;
using Hattrick.Infrastructure.InfrastructureModule;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;
using Hattrick.Infrastructure.Security;
using Hattrick.Infrastructure.WebApi.Hubs;
using Hattrick.Main.Modules;
using Hattrick.Main.Modules.Persistence;
using Hattrick.Main.CustomExceptionHandler;
using Hattrick.Main.Modules.WebApi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddUseCases();
builder.Services.AddInfrastructure();
builder.Services.AddWebApiModule(builder.Configuration);

builder.Services.AddPersistenceModule(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);


if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddSignalR();

// Dependencies for SignalR
builder.Services.AddScoped<IMatchSimulationService, MatchSimulationService>();
builder.Services.AddScoped<IMatchEventPublisher, SignalRMatchEventPublisher>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyHeader().AllowAnyMethod().AllowCredentials().SetIsOriginAllowed(_ => true);
    });
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DomainContextBase>();
    await db.Database.MigrateAsync();   // schema
    await WorldSeeder.SeedAsync(db);    // data
}


app.UsePersistenceModule();
app.UseExceptionHandler();
app.UseWebApiModule();

// mag later verwijderd worden, geeft een overzicht van alle routes
app.MapGet("/debug/routes", (IEnumerable<EndpointDataSource> endpointSources) =>
{
    var routes = endpointSources
        .SelectMany(source => source.Endpoints)
        .OfType<RouteEndpoint>()
        .Select(e => new
        {
            Url = e.RoutePattern.RawText,
            Route = e.DisplayName,
            Verb = e.Metadata.OfType<HttpMethodMetadata>().FirstOrDefault()?.HttpMethods.FirstOrDefault() ?? "ANY",
        })
        .ToList();

    return routes;
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.UseCors();

app.MapHub<MatchHub>("/matchhub");

app.Run();