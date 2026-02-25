using TechChallenge.Calculator.Domain.ValueObjects;

namespace TechChallenge.Calculator.Application.Services
{
    public interface IEmissionCalculatorService
    {
        Task<Co2Kg> CalculateTotalEmissionsAsync(
        string userId,
        long from,
        long to,
        CancellationToken cancellationToken);
    }
}
