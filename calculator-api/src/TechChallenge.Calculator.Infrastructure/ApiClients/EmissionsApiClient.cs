using Microsoft.Extensions.Logging;
using Polly;
using Polly.Wrap;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using TechChallenge.Calculator.Domain.Interfaces;
using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Infrastructure.ApiClients
{
    public class EmissionsApiClient : IEmissionsApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<EmissionsApiClient> _logger;
        private readonly AsyncPolicyWrap<HttpResponseMessage> _resiliencePolicy;

        public EmissionsApiClient(
            HttpClient httpClient,
            ILogger<EmissionsApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            _resiliencePolicy = Policy<HttpResponseMessage>
                .Handle<HttpRequestException>()
                .Or<TaskCanceledException>()
                .OrResult(r => !r.IsSuccessStatusCode)
                .WaitAndRetryAsync(
                    3,
                    retryAttempt => TimeSpan.FromSeconds(5 * retryAttempt),
                    onRetry: (outcome, timespan, retryCount, context) =>
                    {
                        _logger.LogWarning("Retry {RetryCount} after {Timespan}s", retryCount, timespan.TotalSeconds);
                    })
                .WrapAsync(Policy.TimeoutAsync<HttpResponseMessage>(60));
        }

        public async IAsyncEnumerable<EmissionData> GetEmissionFactorsAsync(
            long from,
            long to,
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            var url = $"emissions?from={from}&to={to}";

            _logger.LogInformation("Calling Emissions API: {Url}", url);

            List<EmissionDto>? emissions = null;
            var attempt = 0;
            const int maxAttempts = 3;

            while (attempt < maxAttempts)
            {
                attempt++;

                try
                {
                    var response = await _resiliencePolicy.ExecuteAsync(
                        async ct => await _httpClient.GetAsync(url, ct),
                        cancellationToken);

                    response.EnsureSuccessStatusCode();

                    emissions = await response.Content.ReadFromJsonAsync<List<EmissionDto>>(
                        cancellationToken: cancellationToken);

                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Attempt {Attempt}/{MaxAttempts} failed", attempt, maxAttempts);

                    if (attempt >= maxAttempts)
                        throw;

                    await Task.Delay(1000 * attempt, cancellationToken);
                }
            }

            if (emissions == null) yield break;

            foreach (var e in emissions)
            {
                yield return new EmissionData(e.Timestamp, e.KgPerWattHr);
            }
        }

        private record EmissionDto(long Timestamp, double KgPerWattHr);
    }
}
