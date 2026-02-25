using TechChallenge.Calculator.Domain.Entities;

namespace TechChallenge.Calculator.Domain.Interfaces
{
    public interface IMeasurementsApiClient
    {
        IAsyncEnumerable<MeasurementData> GetMeasurementsAsync(
        string userId,
        long from,
        long to,
        CancellationToken cancellationToken);
    }
}
