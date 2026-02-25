using Microsoft.Extensions.Logging;
using Polly;
using Polly.Wrap;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using TechChallenge.Calculator.Domain.Entities;
using TechChallenge.Calculator.Domain.Interfaces;

namespace TechChallenge.Calculator.Infrastructure.ApiClients
{
    public class MeasurementsApiClient : IMeasurementsApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<MeasurementsApiClient> _logger;
        private readonly AsyncPolicyWrap<HttpResponseMessage> _resiliencePolicy;

        public MeasurementsApiClient(
            HttpClient httpClient,
            ILogger<MeasurementsApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            _resiliencePolicy = Policy<HttpResponseMessage>
                .Handle<HttpRequestException>()
                .Or<TaskCanceledException>()
                .OrResult(r => !r.IsSuccessStatusCode)
                .WaitAndRetryAsync(
                    5,
                    retryAttempt => TimeSpan.FromMilliseconds(100 * Math.Pow(2, retryAttempt)),
                    onRetry: (outcome, timespan, retryCount, context) =>
                    {
                        _logger.LogWarning("Retry {RetryCount} after {Timespan}ms", retryCount, timespan.TotalMilliseconds);
                    })
                .WrapAsync(Policy.TimeoutAsync<HttpResponseMessage>(30));
        }

        public async IAsyncEnumerable<MeasurementData> GetMeasurementsAsync(
            string userId,
            long from,
            long to,
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            var url = $"measurements/{userId}?from={from}&to={to}";

            _logger.LogInformation("Calling Measurements API: {Url}", url);

            List<MeasurementDto>? measurements = null;
            var attempt = 0;
            const int maxAttempts = 5;

            while (attempt < maxAttempts)
            {
                attempt++;

                try
                {
                    var response = await _resiliencePolicy.ExecuteAsync(
                        async ct => await _httpClient.GetAsync(url, ct),
                        cancellationToken);

                    response.EnsureSuccessStatusCode();

                    measurements = await response.Content.ReadFromJsonAsync<List<MeasurementDto>>(
                        cancellationToken: cancellationToken);

                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Attempt {Attempt}/{MaxAttempts} failed", attempt, maxAttempts);

                    if (attempt >= maxAttempts)
                        throw;

                    await Task.Delay(100 * attempt, cancellationToken);
                }
            }

            if (measurements == null) yield break;

            foreach (var m in measurements)
            {
                yield return new MeasurementData(m.Timestamp, m.Watts);
            }
        }

        private record MeasurementDto(long Timestamp, double Watts);
    }
}
