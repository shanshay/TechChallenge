using Microsoft.AspNetCore.Mvc;
using SecurityDriven.Core;
using TechChallenge.ChaosMonkey;
using TechChallenge.Common.Exceptions;
using TechChallenge.DataSimulator;
using TechChallenge.Measurements.Application.DTOs;
using TechChallenge.Measurements.Domain.Interfaces;
using TechChallenge.Measurements.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton(TimeProvider.System);

// Data Simulator
var intervalFrom = (int)TimeSpan.FromSeconds(1).TotalSeconds;
var intervalTo = (int)TimeSpan.FromSeconds(10).TotalSeconds;
builder.Services
    .AddSingleton<IValueCalculator<SeededContext, double>, RandomBasedDeterministicValueCalculator>()
    .AddSingleton<IPointsProvider, PointsProvider>(
        sp => ActivatorUtilities.CreateInstance<PointsProvider>(sp, intervalFrom, intervalTo));

// Repository - »—œ–¿¬À≈ÕŒ: Ô‡‚ËÎ¸Ì˚Â namespace
builder.Services.AddScoped<IMeasurementsRepository, CalculationBasedUserHardcodedMeasurementsRepository>();

// Chaos Monkey
var chaosChance = ChausChance.FromPercentage(builder.Configuration.GetValue<int>("ChaosMonkey:Percentage"));
builder.Services.AddScoped<IChaosMonkey>(sp => new ErrorChaosMonkey(chaosChance, CryptoRandom.Shared));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet(
        "/measurements/{userId}",
        async (
            [FromRoute] string userId,
            [FromQuery] long from,
            [FromQuery] long to,
            IMeasurementsRepository repository,
            IChaosMonkey chaosMonkey,
            ILogger<Program> logger,
            CancellationToken cancellationToken) =>
        {
            using (logger.BeginScope(new Dictionary<string, object>
            {
                ["userId"] = userId,
                ["from"] = from,
                ["to"] = to,
            }))
            {
                try
                {
                    await chaosMonkey.UnleashChaos();

                    if (from >= to)
                        return Results.BadRequest("Invalid request time frame");

                    var measurements = repository
                        .GetMeasurementsAsync(userId, from, to, cancellationToken)
                        .SelectAwait(m => ValueTask.FromResult(new MeasurementResponse(m.Timestamp, m.Watts)));

                    return Results.Ok(measurements);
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
    .WithName("GetUserMeasurements")
    .Produces<IReadOnlyCollection<MeasurementResponse>>()
    .Produces(StatusCodes.Status400BadRequest)
    .Produces(StatusCodes.Status404NotFound)
    .Produces(StatusCodes.Status500InternalServerError)
    .WithOpenApi();

app.Run();