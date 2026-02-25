using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Domain.Interfaces
{
    public interface IEmissionsApiClient
    {
        IAsyncEnumerable<EmissionData> GetEmissionFactorsAsync(
        long from,
        long to,
        CancellationToken cancellationToken);
    }
}
