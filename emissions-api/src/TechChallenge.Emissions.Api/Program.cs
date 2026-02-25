using Microsoft.AspNetCore.Mvc;
using SecurityDriven.Core;
using TechChallenge.ChaosMonkey;
using TechChallenge.Common.Exceptions;
using TechChallenge.DataSimulator;
using TechChallenge.Emissions.Application.DTOs;
using TechChallenge.Emissions.Domain.Interfaces;
using TechChallenge.Emissions.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton(TimeProvider.System);

// Data Simulator
var interval = (int)TimeSpan.FromMinutes(15).TotalSeconds;
builder.Services
    .AddSingleton<IValueCalculator<SeededContext, double>, RandomBasedDeterministicValueCalculator>()
    .AddSingleton<IPointsProvider, PointsProvider>(
        sp => ActivatorUtilities.CreateInstance<PointsProvider>(sp, interval, interval));

// Repository
builder.Services.AddScoped<IEmissionsRepository, CalculationBasedEmissionsRepository>();

// Chaos Monkey
var chaosChance = ChausChance.FromPercentage(builder.Configuration.GetValue<int>("ChaosMonkey:Percentage"));
var delay = TimeSpan.FromSeconds(builder.Configuration.GetValue<int>("ChaosMonkey:DelayInSeconds"));
builder.Services.AddScoped<IChaosMonkey>(sp => new DelayChaosMonkey(delay, chaosChance, CryptoRandom.Shared));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet(
        "/emissions",
        async (
            [FromQuery] long from,
            [FromQuery] long to,
            IEmissionsRepository repository,
            IChaosMonkey chaosMonkey,
            ILogger<Program> logger,
            CancellationToken cancellationToken) =>
        {
            using (logger.BeginScope(new Dictionary<string, object>
            {
                ["from"] = from,
                ["to"] = to,
            }))
            {
                try
                {
                    await chaosMonkey.UnleashChaos();

                    if (from >= to)
                        return Results.BadRequest("Invalid request time frame");

                    var emissions = repository
                        .GetAsync(from, to, cancellationToken)
                        .SelectAwait(e => ValueTask.FromResult(new EmissionResponse(e.Timestamp, e.KgPerWattHr)));

                    return Results.Ok(emissions);
                }
                catch (NotFoundException e)
                {
                    return Results.NotFound(e.Message);
                }
                catch (Exception e)
                {
                    logger.LogError(e, "Unexpected error");
                    return Results.StatusCode(500);
                }
            }
        })
    .WithName("GetEmissions")
    .Produces<IReadOnlyCollection<EmissionResponse>>()
    .Produces(StatusCodes.Status400BadRequest)
    .Produces(StatusCodes.Status404NotFound)
    .Produces(StatusCodes.Status500InternalServerError)
    .WithOpenApi();

app.Run();