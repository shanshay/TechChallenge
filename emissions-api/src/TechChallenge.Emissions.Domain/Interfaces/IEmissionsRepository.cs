using TechChallenge.Emissions.Domain.Entities;

namespace TechChallenge.Emissions.Domain.Interfaces;

public interface IEmissionsRepository
{
    IAsyncEnumerable<Emission> GetAsync(
        long from,
        long to,
        CancellationToken cancellationToken);
}