using System.Text.Json;
using System.Text.Json.Serialization;
using Hackathon.Api.Endpoints;
using Hackathon.Application;
using Hackathon.Infrastructure;
using Hackathon.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

const string FrontendCorsPolicy = "Frontend";

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCors(options => options.AddPolicy(FrontendCorsPolicy, policy =>
    policy.WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseCors(FrontendCorsPolicy);

app.MapHealthChecks("/health");

await app.Services.InitializeDatabaseAsync(app.Lifetime.ApplicationStopping);

var api = app.MapGroup("/api");
api.MapGet("/ping", () => Results.Ok(new { message = "pong" }));
api.MapCaseEndpoints();
api.MapKnowledgeBaseEndpoints();

app.Run();
