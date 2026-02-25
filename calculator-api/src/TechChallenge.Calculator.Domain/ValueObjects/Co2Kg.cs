namespace TechChallenge.Calculator.Domain.ValueObjects
{
    public record Co2Kg
    {
        public double Value { get; }

        public Co2Kg(double value)
        {
            if (value < 0)
                throw new ArgumentException("CO2 cannot be negative", nameof(value));
            Value = value;
        }

        public static Co2Kg operator +(Co2Kg left, Co2Kg right) => new(left.Value + right.Value);
        public static Co2Kg Zero => new(0);
        public double ToRoundedValue(int decimals = 6) => Math.Round(Value, decimals);

    }
}
