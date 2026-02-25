namespace TechChallenge.Calculator.Domain.ValueObjects
{
    public record KilowattHour
    {
        public double Value { get; }

        public KilowattHour(double value)
        {
            if (value < 0)
                throw new ArgumentException("kWh cannot be negative", nameof(value));
            Value = value;
        }

        public Co2Kg MultiplyBy(KgPerWattHour factor) => new(Value * factor.Value);
    }
}
