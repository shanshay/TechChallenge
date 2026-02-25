namespace TechChallenge.Calculator.Application.DTOs
{
    public record CalculationResponse(
        string UserId,
        long From,
        long To,
        double TotalEmissionsKg,
        int MeasurementCount,
        int EmissionFactorCount,
        long ProcessingTimeMs
    );
}
