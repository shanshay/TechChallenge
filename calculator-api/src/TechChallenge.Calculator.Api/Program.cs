using Microsoft.OpenApi.Models;
using TechChallenge.Calculator.Application.Services;
using TechChallenge.Calculator.Domain.Interfaces;
using TechChallenge.Calculator.Infrastructure.ApiClients;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CO2 Calculator API",
        Version = "v1",
        Description = "Calculates total CO2 emissions from measurements and emission factors"
    });
});

builder.Services.AddSingleton(TimeProvider.System);

// HTTP Clients
builder.Services.AddHttpClient<IMeasurementsApiClient, MeasurementsApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiUrls:Measurements"] ?? "http://localhost:5000");
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddHttpClient<IEmissionsApiClient, EmissionsApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiUrls:Emissions"] ?? "http://localhost:5001");
    client.Timeout = TimeSpan.FromSeconds(60);
});

// Application Services
builder.Services.AddScoped<IEmissionCalculatorService, EmissionCalculatorService>();

// Health checks
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
