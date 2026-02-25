namespace TechChallenge.Measurements.Domain.ValueObjects
{
    public record Watts
    {
        public double Value { get; }

        public Watts(double value)
        {
            if (value < 0)
                throw new ArgumentException("Watts cannot be negative", nameof(value));
            Value = value;
        }
    }
}
