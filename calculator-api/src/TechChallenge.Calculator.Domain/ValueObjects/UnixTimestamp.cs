namespace TechChallenge.Calculator.Domain.ValueObjects
{
    public record UnixTimestamp : IComparable<UnixTimestamp>
    {
        public long Value { get; }

        public UnixTimestamp(long value)
        {
            if (value < 0)
                throw new ArgumentException("Timestamp cannot be negative", nameof(value));
            Value = value;
        }

        public DateTimeOffset ToDateTimeOffset() => DateTimeOffset.FromUnixTimeSeconds(Value);

        public static UnixTimestamp FromDateTimeOffset(DateTimeOffset dateTime)
            => new(dateTime.ToUnixTimeSeconds());

        public UnixTimestamp RoundToNearest15Minutes()
        {
            var dt = ToDateTimeOffset();
            var minutes = dt.Minute;
            var roundedMinutes = (minutes / 15) * 15;
            var rounded = new DateTimeOffset(dt.Year, dt.Month, dt.Day, dt.Hour, roundedMinutes, 0, dt.Offset);
            return new UnixTimestamp(rounded.ToUnixTimeSeconds());
        }

        public int CompareTo(UnixTimestamp? other)
        {
            if (other is null) return 1;
            return Value.CompareTo(other.Value);
        }

        // Операторы сравнения
        public static bool operator <(UnixTimestamp left, UnixTimestamp right) => left.CompareTo(right) < 0;
        public static bool operator >(UnixTimestamp left, UnixTimestamp right) => left.CompareTo(right) > 0;
        public static bool operator <=(UnixTimestamp left, UnixTimestamp right) => left.CompareTo(right) <= 0;
        public static bool operator >=(UnixTimestamp left, UnixTimestamp right) => left.CompareTo(right) >= 0;

        public override string ToString() => Value.ToString();
    }
}
