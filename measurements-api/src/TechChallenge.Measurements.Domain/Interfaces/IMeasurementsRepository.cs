using TechChallenge.Measurements.Domain.Entities;

namespace TechChallenge.Measurements.Domain.Interfaces;

public interface IMeasurementsRepository
{
    IAsyncEnumerable<Measurement> GetMeasurementsAsync(
        string userId,
        long from,
        long to,
        CancellationToken cancellationToken);
}