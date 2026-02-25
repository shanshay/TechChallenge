namespace TechChallenge.Emissions.Domain.ValueObjects
{
    public record UnixTimestamp
    {
        public long Value { get; }

        public UnixTimestamp(long value)
        {
            if (value < 0)
                throw new ArgumentException("Timestamp cannot be negative", nameof(value));
            Value = value;
        }

        public DateTimeOffset ToDateTimeOffset() => DateTimeOffset.FromUnixTimeSeconds(Value);
    }
}
