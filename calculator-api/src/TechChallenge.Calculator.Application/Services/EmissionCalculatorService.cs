using Microsoft.Extensions.Logging;
using System.Diagnostics;
using TechChallenge.Calculator.Domain.Aggregates;
using TechChallenge.Calculator.Domain.Interfaces;
using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Application.Services
{
    public class EmissionCalculatorService : IEmissionCalculatorService
    {
        private readonly IMeasurementsApiClient _measurementsClient;
        private readonly IEmissionsApiClient _emissionsClient;
        private readonly ILogger<EmissionCalculatorService> _logger;
        private readonly TimeProvider _timeProvider;

        public EmissionCalculatorService(
            IMeasurementsApiClient measurementsClient,
            IEmissionsApiClient emissionsClient,
            ILogger<EmissionCalculatorService> logger,
            TimeProvider timeProvider)
        {
            _measurementsClient = measurementsClient;
            _emissionsClient = emissionsClient;
            _logger = logger;
            _timeProvider = timeProvider;
        }

        public async Task<Co2Kg> CalculateTotalEmissionsAsync(
            string userId,
            long from,
            long to,
            CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation("Calculating emissions for user {UserId} from {From} to {To}",
                userId, from, to);

            var now = _timeProvider.GetUtcNow().ToUnixTimeSeconds();
            var end = Math.Min(to, now);

            var calculation = new EmissionCalculation(userId, from, end);

            var measurementsTask = LoadMeasurementsAsync(userId, from, end, calculation, cancellationToken);
            var emissionsTask = LoadEmissionsAsync(from, end, calculation, cancellationToken);

            await Task.WhenAll(measurementsTask, emissionsTask);

            var result = calculation.CalculateTotalEmissions();

            stopwatch.Stop();

            _logger.LogInformation(
                "Calculation completed in {ElapsedMs}ms. Total CO2: {Total:F6} kg",
                stopwatch.ElapsedMilliseconds, result.Value);

            return result;
        }

        private async Task LoadMeasurementsAsync(
            string userId,
            long from,
            long to,
            EmissionCalculation calculation,
            CancellationToken cancellationToken)
        {
            await foreach (var m in _measurementsClient.GetMeasurementsAsync(userId, from, to, cancellationToken))
            {
                calculation.AddMeasurement(m);
            }
        }

        private async Task LoadEmissionsAsync(
            long from,
            long to,
            EmissionCalculation calculation,
            CancellationToken cancellationToken)
        {
            await foreach (var e in _emissionsClient.GetEmissionFactorsAsync(from, to, cancellationToken))
            {
                calculation.AddEmissionFactor(e);
            }
        }
    }
}
