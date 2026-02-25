namespace TechChallenge.Calculator.Domain.ValueObjects
{
    public record KgPerWattHour
    {
        public double Value { get; }

        public KgPerWattHour(double value)
        {
            if (value < 0)
                throw new ArgumentException("Emission factor cannot be negative", nameof(value));
            Value = value;
        }
    }
}
