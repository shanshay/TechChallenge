namespace TechChallenge.Calculator.Domain.ValueObjects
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

        public KilowattHour ToKilowattHourFor15Minutes()
        {
            var kwh = (Value / 4) / 1000;
            return new KilowattHour(kwh);
        }
    }
}
