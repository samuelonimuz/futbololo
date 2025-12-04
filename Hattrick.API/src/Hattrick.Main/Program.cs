using Hattrick.Main.Modules;
using Hattrick.Main.Modules.Persistence;
using Hattrick.Infrastructure.WebApi.Controllers;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<IPasswordHasher<string>, PasswordHasher<string>>();

builder.Services.AddSwaggerGen();

builder.Services.AddUseCases();
builder.Services.AddWebApiModule(builder.Configuration);

builder.Services.AddPersistenceModule(builder.Configuration);


if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}


var app = builder.Build();
app.UseWebApiModule();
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

app.Run();